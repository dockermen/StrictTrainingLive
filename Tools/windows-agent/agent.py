#!/usr/bin/env python3
"""
StrictTraining Windows agent (connector).

Deploy on your Windows server, expose ONLY through Tailscale or a
Cloudflare Tunnel, and Muse can then trigger builds / runs / screenshots.

Security model:
- Bearer token required on every request (AGENT_TOKEN env var).
- Whitelisted actions only. No arbitrary shell / command execution.
- Binds 127.0.0.1 by default; tunnel is the only way in.

Env:
  AGENT_TOKEN   required, long random string
  UNITY_PATH    e.g. C:\\Program Files\\Unity\\Hub\\Editor\\2022.3.62f1\\Editor\\Unity.exe
  PROJECT_PATH  e.g. C:\\StrictTrainingLive
  PLAYER_PATH   default PROJECT_PATH\\build\\StandaloneWindows64\\StrictTrainingLive.exe
  AGENT_PORT    default 8765

Endpoints:
  GET  /health        -> {ok, unity_exists, project_exists, player_exists}
  POST /git-pull      -> git pull in PROJECT_PATH
  POST /build         -> Unity batchmode build (CiBuild.BuildWindows)
  POST /run-capture   -> run player, capture screenshot.png
  GET  /screenshot    -> PNG bytes
  GET  /log?name=build|player -> last 200 lines
"""
import json
import os
import subprocess
import threading
from http.server import BaseHTTPRequestHandler, ThreadingHTTPServer
from pathlib import Path

TOKEN = os.environ.get("AGENT_TOKEN", "")
UNITY = os.environ.get("UNITY_PATH", "")
PROJECT = Path(os.environ.get("PROJECT_PATH", r"C:\StrictTrainingLive"))
PLAYER = Path(os.environ.get(
    "PLAYER_PATH", str(PROJECT / "build" / "StandaloneWindows64" / "StrictTrainingLive.exe")))
PORT = int(os.environ.get("AGENT_PORT", "8765"))
LOCK = threading.Lock()


def run(cmd, cwd=None, timeout=1800):
    with LOCK:
        p = subprocess.run(cmd, cwd=cwd, capture_output=True, text=True,
                           timeout=timeout, shell=False)
    return {"exit_code": p.returncode,
            "stdout_tail": p.stdout[-4000:], "stderr_tail": p.stderr[-4000:]}


class Handler(BaseHTTPRequestHandler):
    def log_message(self, fmt, *args):
        print("%s - %s" % (self.address_string(), fmt % args))

    def _auth(self):
        return TOKEN and self.headers.get("Authorization") == f"Bearer {TOKEN}"

    def _json(self, code, obj):
        body = json.dumps(obj, ensure_ascii=False).encode()
        self.send_response(code)
        self.send_header("Content-Type", "application/json; charset=utf-8")
        self.send_header("Content-Length", str(len(body)))
        self.end_headers()
        self.wfile.write(body)

    def do_GET(self):
        if not self._auth():
            return self._json(401, {"error": "unauthorized"})
        if self.path == "/health":
            return self._json(200, {
                "ok": True,
                "unity_exists": bool(UNITY) and Path(UNITY).exists(),
                "project_exists": PROJECT.exists(),
                "player_exists": PLAYER.exists(),
            })
        if self.path == "/screenshot":
            shot = PROJECT / "screenshot.png"
            if not shot.exists():
                return self._json(404, {"error": "no screenshot yet"})
            data = shot.read_bytes()
            self.send_response(200)
            self.send_header("Content-Type", "image/png")
            self.send_header("Content-Length", str(len(data)))
            self.end_headers()
            self.wfile.write(data)
            return
        if self.path.startswith("/log"):
            name = "player" if "name=player" in self.path else "build"
            log = PROJECT / f"{name}.log"
            lines = log.read_text(errors="ignore").splitlines()[-200:] if log.exists() else []
            return self._json(200, {"name": name, "lines": lines})
        return self._json(404, {"error": "not found"})

    def do_POST(self):
        if not self._auth():
            return self._json(401, {"error": "unauthorized"})
        length = int(self.headers.get("Content-Length") or 0)
        if length:
            self.rfile.read(length)  # drain body; actions take no parameters
        try:
            if self.path == "/git-pull":
                return self._json(200, run(["git", "pull", "--ff-only"],
                                            cwd=str(PROJECT), timeout=300))
            if self.path == "/build":
                if not UNITY or not Path(UNITY).exists():
                    return self._json(400, {"error": "UNITY_PATH not set or missing"})
                return self._json(200, run([
                    UNITY, "-batchmode", "-nographics", "-quit",
                    "-projectPath", str(PROJECT),
                    "-executeMethod", "StrictTraining.Editor.CiBuild.BuildWindows",
                    "-logFile", str(PROJECT / "build.log"),
                ], timeout=3600))
            if self.path == "/run-capture":
                if not PLAYER.exists():
                    return self._json(400, {"error": "player exe missing; run /build first"})
                shot = PROJECT / "screenshot.png"
                result = run([
                    str(PLAYER), "-capture", "-capturePath", str(shot),
                    "-captureDelay", "6", "-screen-width", "540",
                    "-screen-height", "960", "-logFile", str(PROJECT / "player.log"),
                ], cwd=str(PLAYER.parent), timeout=180)
                result["screenshot_exists"] = shot.exists()
                return self._json(200, result)
        except subprocess.TimeoutExpired:
            return self._json(504, {"error": "timeout"})
        return self._json(404, {"error": "not found"})


if __name__ == "__main__":
    if not TOKEN:
        raise SystemExit("AGENT_TOKEN env var is required")
    print(f"StrictTraining agent on 127.0.0.1:{PORT}, project={PROJECT}")
    ThreadingHTTPServer(("127.0.0.1", PORT), Handler).serve_forever()
