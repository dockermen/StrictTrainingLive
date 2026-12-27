'use strict';
/**
 * StrictTraining barrage relay (unofficial protocol route).
 *
 *   DouyinBarrageGrab (Windows, system-proxy capture, ws://127.0.0.1:8888)
 *     -> this server: normalize + dedupe + like aggregation
 *     -> Unity client (ws://127.0.0.1:8081)
 *
 * Env:
 *   PORT          Unity-facing WS/HTTP port (default 8081)
 *   GRABBER_URL   DouyinBarrageGrab WS address (default ws://127.0.0.1:8888)
 *   SIMULATE=1    emit fake events (no grabber needed, for local testing)
 */
const http = require('http');
const WebSocket = require('ws');
const { normalize } = require('./normalize');

const PORT = Number(process.env.PORT || 8081);
const GRABBER_URL = process.env.GRABBER_URL || 'ws://127.0.0.1:8888';
const SIMULATE = process.env.SIMULATE === '1';

const clients = new Set();
const seenMsgIds = new Map(); // msgId -> timestamp, dedupe grabber repeats
let grabberState = 'disconnected';
let eventCount = 0;

function broadcast(ev) {
  const payload = JSON.stringify(ev);
  for (const ws of clients) {
    if (ws.readyState === WebSocket.OPEN) ws.send(payload);
  }
  eventCount++;
  console.log('[event]', payload);
}

function handleRaw(raw) {
  const ev = normalize(raw);
  if (!ev) return;
  if (ev.msgId) {
    if (seenMsgIds.has(ev.msgId)) return;
    seenMsgIds.set(ev.msgId, Date.now());
    if (seenMsgIds.size > 5000) { // prune oldest
      const cutoff = Date.now() - 10 * 60 * 1000;
      for (const [id, ts] of seenMsgIds) if (ts < cutoff) seenMsgIds.delete(id);
    }
  }
  delete ev.msgId;
  // Repeat gifts: one event per unit is wasteful; Unity handles count via
  // repeated dispatch for cheap gifts, single dispatch for expensive ones.
  broadcast(ev);
}

// ---- Unity-facing server ----
const server = http.createServer((req, res) => {
  if (req.url === '/health') {
    res.writeHead(200, { 'Content-Type': 'application/json' });
    res.end(JSON.stringify({
      ok: true, grabber: grabberState, simulate: SIMULATE,
      unityClients: clients.size, events: eventCount,
    }));
  } else {
    res.writeHead(404); res.end();
  }
});
const wss = new WebSocket.Server({ server });
wss.on('connection', (ws) => {
  clients.add(ws);
  console.log(`[unity] client connected (${clients.size})`);
  ws.on('close', () => { clients.delete(ws); console.log(`[unity] client left (${clients.size})`); });
  ws.on('error', () => clients.delete(ws));
});
server.listen(PORT, () => console.log(`[server] Unity WS + health on :${PORT}`));

// ---- Grabber client (reconnect forever) ----
function connectGrabber() {
  if (SIMULATE) return;
  grabberState = 'connecting';
  const ws = new WebSocket(GRABBER_URL);
  ws.on('open', () => { grabberState = 'connected'; console.log(`[grabber] connected ${GRABBER_URL}`); });
  ws.on('message', (data) => handleRaw(data.toString()));
  ws.on('error', (e) => { grabberState = 'error: ' + e.message; });
  ws.on('close', () => {
    grabberState = 'disconnected';
    console.log('[grabber] disconnected, retry in 3s (is DouyinBarrageGrab running?)');
    setTimeout(connectGrabber, 3000);
  });
}
connectGrabber();

// ---- Simulator ----
if (SIMULATE) {
  grabberState = 'simulate';
  const names = ['小满', '阿橘', '栗子', 'Una', '秋月枫', '透明'];
  const gifts = ['heart', 'beer', 'rose', 'rocket', 'lollipop'];
  let i = 0;
  setInterval(() => {
    i++;
    const user = names[i % names.length];
    const roll = i % 10;
    if (roll < 3) broadcast({ type: 'join', user, text: '', count: 1, gift: '' });
    else if (roll < 6) broadcast({ type: 'like', user, text: '', count: 120, gift: '' });
    else if (roll < 8) broadcast({ type: 'comment', user, text: '666', count: 1, gift: '' });
    else broadcast({ type: 'gift', user, text: '', count: 1, gift: gifts[i % gifts.length] });
  }, 2500);
  console.log('[server] SIMULATE mode: fake events every 2.5s');
}
