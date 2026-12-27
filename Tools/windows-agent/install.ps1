# StrictTraining Windows agent - run in PowerShell on your Windows server.
# 1) Edit the three paths/token below. 2) Run:  powershell -ExecutionPolicy Bypass -File install.ps1
# 3) Expose via Tailscale or Cloudflare Tunnel (do NOT open the port publicly).

$env:AGENT_TOKEN  = "CHANGE-ME-long-random-token"
$env:UNITY_PATH   = "C:\Program Files\Unity\Hub\Editor\2022.3.62f1\Editor\Unity.exe"
$env:PROJECT_PATH = "C:\StrictTrainingLive"
$env:AGENT_PORT   = "8765"

if (-not (Get-Command python -ErrorAction SilentlyContinue)) {
  Write-Host "Python not found. Install Python 3.11+ from python.org first." -ForegroundColor Red
  exit 1
}
if (-not (Test-Path $env:UNITY_PATH)) {
  Write-Host "Unity not found at $env:UNITY_PATH - install Unity 2022.3 LTS via Unity Hub." -ForegroundColor Yellow
}
Write-Host "Starting agent on 127.0.0.1:$env:AGENT_PORT (Ctrl+C to stop)"
python "$PSScriptRoot\agent.py"
