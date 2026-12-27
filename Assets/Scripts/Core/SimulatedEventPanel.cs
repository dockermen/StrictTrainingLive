using UnityEngine;
using UnityEngine.UI;

namespace StrictTraining
{
    /// <summary>
    /// Debug panel simulating Douyin events (same LiveEvent path as SDK).
    /// Toggle with H. Keyboard: J join, L like+500, 6 comment666,
    /// 1 heart, 2 beer, 3 rose, 4 rocket, 5 lollipop, A auto-demo.
    /// </summary>
    public class SimulatedEventPanel : MonoBehaviour
    {
        GameObject panel;
        Text logText;
        bool auto;
        float nextAuto;
        Font font;

        void Awake()
        {
            font = Font.CreateDynamicFontFromOSFont(
                new[] { "Microsoft YaHei", "PingFang SC", "Arial" }, 28);
            var canvasGo = new GameObject("SimCanvas");
            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 10;
            var scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(540f, 960f);
            canvasGo.AddComponent<GraphicRaycaster>();

            panel = new GameObject("Panel");
            panel.transform.SetParent(canvasGo.transform, false);
            var rt = panel.AddComponent<RectTransform>();
            rt.anchorMin = new Vector2(0f, 0f); rt.anchorMax = new Vector2(1f, 0f);
            rt.pivot = new Vector2(0.5f, 0f);
            rt.anchoredPosition = Vector2.zero;
            rt.sizeDelta = new Vector2(0f, 196f);
            panel.AddComponent<Image>().color = new Color(0.08f, 0.06f, 0.05f, 0.88f);

            var grid = panel.AddComponent<GridLayoutGroup>();
            grid.cellSize = new Vector2(124f, 44f);
            grid.spacing = new Vector2(8f, 8f);
            grid.padding = new RectOffset(10, 10, 10, 10);
            grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            grid.constraintCount = 4;

            Btn("加入跑步", () => Fire(LiveEvent.Join(null)));
            Btn("加入10人", () => Fire(LiveEvent.Join(null, 10)));
            Btn("点赞+500", () => Fire(LiveEvent.Like(500)));
            Btn("评论666", () => Fire(LiveEvent.Comment(null, "666")));
            Btn("💗换角色", () => Fire(LiveEvent.GiftOf(null, GiftKind.Heart)));
            Btn("🍺绷不住", () => Fire(LiveEvent.GiftOf(null, GiftKind.Beer)));
            Btn("🌹全队舞", () => Fire(LiveEvent.GiftOf(null, GiftKind.Rose)));
            Btn("🚀加速", () => Fire(LiveEvent.GiftOf(null, GiftKind.Rocket)));
            Btn("🍭开训练", () => Fire(LiveEvent.GiftOf(null, GiftKind.Lollipop)));
            Btn("自动演示", () => { auto = !auto; });
            Btn("镜头:自动", () => CameraDirector.Instance?.SetMode(CamMode.Auto));
            Btn("镜头:长龙", () => CameraDirector.Instance?.SetMode(CamMode.Wide));

            var logGo = new GameObject("Log");
            logGo.transform.SetParent(canvasGo.transform, false);
            var lrt = logGo.AddComponent<RectTransform>();
            lrt.anchorMin = new Vector2(0f, 0f); lrt.anchorMax = new Vector2(1f, 0f);
            lrt.pivot = new Vector2(0.5f, 0f);
            lrt.anchoredPosition = new Vector2(0f, 200f);
            lrt.sizeDelta = new Vector2(-20f, 54f);
            logText = logGo.AddComponent<Text>();
            logText.font = font;
            logText.fontSize = 17;
            logText.color = new Color(1f, 0.95f, 0.85f);
            logText.alignment = TextAnchor.LowerLeft;
            var shadow = logGo.AddComponent<Shadow>();
            shadow.effectColor = new Color(0f, 0f, 0f, 0.8f);
            shadow.effectDistance = new Vector2(1f, -1f);
        }

        void Start()
        {
            if (GameManager.Instance != null)
                GameManager.Instance.OnLog += msg => logText.text = msg;
        }

        void Btn(string label, UnityEngine.Events.UnityAction onClick)
        {
            var go = new GameObject(label);
            go.transform.SetParent(panel.transform, false);
            go.AddComponent<Image>().color = new Color(0.24f, 0.18f, 0.13f);
            var btn = go.AddComponent<Button>();
            btn.onClick.AddListener(onClick);
            var textGo = new GameObject("Text");
            textGo.transform.SetParent(go.transform, false);
            var rt = textGo.AddComponent<RectTransform>();
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
            var t = textGo.AddComponent<Text>();
            t.text = label;
            t.font = font;
            t.fontSize = 19;
            t.fontStyle = FontStyle.Bold;
            t.color = Color.white;
            t.alignment = TextAnchor.MiddleCenter;
        }

        void Fire(LiveEvent ev) => EventRouter.Instance?.Dispatch(ev);

        void Update()
        {
            if (Input.GetKeyDown(KeyCode.H)) panel.SetActive(!panel.activeSelf);
            if (Input.GetKeyDown(KeyCode.J)) Fire(LiveEvent.Join(null));
            if (Input.GetKeyDown(KeyCode.L)) Fire(LiveEvent.Like(500));
            if (Input.GetKeyDown(KeyCode.Alpha6)) Fire(LiveEvent.Comment(null, "666"));
            if (Input.GetKeyDown(KeyCode.Alpha1)) Fire(LiveEvent.GiftOf(null, GiftKind.Heart));
            if (Input.GetKeyDown(KeyCode.Alpha2)) Fire(LiveEvent.GiftOf(null, GiftKind.Beer));
            if (Input.GetKeyDown(KeyCode.Alpha3)) Fire(LiveEvent.GiftOf(null, GiftKind.Rose));
            if (Input.GetKeyDown(KeyCode.Alpha4)) Fire(LiveEvent.GiftOf(null, GiftKind.Rocket));
            if (Input.GetKeyDown(KeyCode.Alpha5)) Fire(LiveEvent.GiftOf(null, GiftKind.Lollipop));
            if (Input.GetKeyDown(KeyCode.A)) auto = !auto;

            if (auto && Time.time >= nextAuto)
            {
                nextAuto = Time.time + 2.2f;
                float roll = Random.value;
                if (roll < 0.30f) Fire(LiveEvent.Join(null));
                else if (roll < 0.55f) Fire(LiveEvent.Like(Random.Range(60, 260)));
                else if (roll < 0.65f) Fire(LiveEvent.Comment(null, "666"));
                else Fire(LiveEvent.GiftOf(null,
                    (GiftKind)Random.Range(0, 4))); // lollipop excluded from auto
            }
        }
    }
}
