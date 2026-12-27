using System;
using System.Collections.Concurrent;
using System.Net.WebSockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;

namespace StrictTraining
{
    /// <summary>
    /// Unofficial-protocol barrage client.
    /// Connects to the Node relay (Server/src/index.js), which normalizes
    /// DouyinBarrageGrab capture into {type,user,text,count,gift} events,
    /// and dispatches them through EventRouter (same path as SDK/simulator).
    ///
    /// Server address: -barrageServer ws://host:port  (default ws://127.0.0.1:8081)
    /// Disable with -noBarrage (pure simulator / SDK mode).
    /// </summary>
    public class BarrageClient : MonoBehaviour
    {
        public static BarrageClient Instance { get; private set; }
        public string serverUrl = "ws://127.0.0.1:8081";
        public bool IsConnected { get; private set; }

        readonly ConcurrentQueue<string> inbox = new ConcurrentQueue<string>();
        ClientWebSocket ws;
        CancellationTokenSource cts;
        bool quitting;

        [Serializable]
        class WireEvent
        {
            public string type;
            public string user;
            public string text;
            public int count;
            public string gift;
        }

        void Awake()
        {
            Instance = this;
            var args = Environment.GetCommandLineArgs();
            for (int i = 0; i < args.Length; i++)
            {
                if (args[i] == "-noBarrage") { enabled = false; return; }
                if (args[i] == "-barrageServer" && i + 1 < args.Length)
                    serverUrl = args[i + 1];
            }
        }

        void Start() => _ = ConnectLoop();

        async Task ConnectLoop()
        {
            while (!quitting)
            {
                try
                {
                    cts = new CancellationTokenSource();
                    ws = new ClientWebSocket();
                    await ws.ConnectAsync(new Uri(serverUrl), cts.Token);
                    IsConnected = true;
                    Debug.Log($"[Barrage] connected {serverUrl}");
                    GameManager.Instance?.Log("弹幕中台已连接");
                    await ReceiveLoop();
                }
                catch (Exception e)
                {
                    if (!quitting) Debug.LogWarning($"[Barrage] {e.Message}, retry in 3s");
                }
                IsConnected = false;
                if (!quitting) await Task.Delay(3000);
            }
        }

        async Task ReceiveLoop()
        {
            var buffer = new byte[16384];
            var sb = new StringBuilder();
            while (ws.State == WebSocketState.Open && !quitting)
            {
                var result = await ws.ReceiveAsync(
                    new ArraySegment<byte>(buffer), cts.Token);
                if (result.MessageType == WebSocketMessageType.Close) break;
                sb.Append(Encoding.UTF8.GetString(buffer, 0, result.Count));
                if (result.EndOfMessage)
                {
                    inbox.Enqueue(sb.ToString());
                    sb.Clear();
                }
            }
        }

        void Update()
        {
            while (inbox.TryDequeue(out var json))
            {
                WireEvent ev;
                try { ev = JsonUtility.FromJson<WireEvent>(json); }
                catch { continue; }
                if (ev == null || EventRouter.Instance == null) continue;
                switch (ev.type)
                {
                    case "join":
                        EventRouter.Instance.Dispatch(LiveEvent.Join(ev.user, Math.Max(1, ev.count)));
                        break;
                    case "like":
                        EventRouter.Instance.Dispatch(LiveEvent.Like(Math.Max(1, ev.count)));
                        break;
                    case "comment":
                        EventRouter.Instance.Dispatch(LiveEvent.Comment(ev.user, ev.text));
                        break;
                    case "gift":
                        if (Enum.TryParse(ev.gift, true, out GiftKind kind))
                            EventRouter.Instance.Dispatch(LiveEvent.GiftOf(ev.user, kind));
                        break;
                }
            }
        }

        void OnDestroy()
        {
            quitting = true;
            try { cts?.Cancel(); ws?.Dispose(); } catch { }
        }
    }
}
