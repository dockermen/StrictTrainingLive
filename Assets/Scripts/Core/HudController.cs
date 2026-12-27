using UnityEngine;
using UnityEngine.UI;

namespace StrictTraining
{
    /// <summary>
    /// Live overlay matching the reference stream layout:
    /// top-left gift rules, top-center title + like progress / countdown,
    /// comment-666 line in yellow-green.
    /// </summary>
    public class HudController : MonoBehaviour
    {
        Text titleText, progressText, subText;
        Image progressFill;
        Font font;

        void Awake()
        {
            font = Font.CreateDynamicFontFromOSFont(
                new[] { "Microsoft YaHei", "PingFang SC", "Arial" }, 32);

            var canvasGo = new GameObject("HudCanvas");
            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(540f, 960f);
            scaler.matchWidthOrHeight = 0.5f;
            canvasGo.AddComponent<GraphicRaycaster>();

            // Top-left rules card
            var rules = Panel(canvasGo.transform, new Vector2(14f, -86f),
                new Vector2(168f, 172f), new Color(0f, 0f, 0f, 0f),
                new Vector2(0f, 1f), new Vector2(0f, 1f));
            Label(rules, "💗 换角色\n🌹 全队绷不住\n🍺 绷不住\n🚀 加速跑",
                21, Color.white, new Vector2(12f, -8f), new Vector2(156f, 128f));
            Label(rules, "评论666 天上下奶蛋", 19,
                new Color(0.85f, 1f, 0.42f), new Vector2(10f, -140f), new Vector2(160f, 26f));

            // Top-center title + progress card
            var card = Panel(canvasGo.transform, new Vector2(-14f, -86f),
                new Vector2(332f, 118f), new Color(0f, 0f, 0f, 0f),
                new Vector2(1f, 1f), new Vector2(1f, 1f));
            titleText = Label(card, "<color=#C6F542>//</color>严苛训练 | <color=#C6F542>关注/分享</color> 加入跑步", 22, Color.white,
                new Vector2(14f, -10f), new Vector2(312f, 30f));
            progressText = Label(card, "", 23, Color.white,
                new Vector2(14f, -44f), new Vector2(312f, 30f));
            var barBg = Panel(card, new Vector2(14f, -80f), new Vector2(300f, 13f),
                new Color(1f, 1f, 1f, 0.25f), new Vector2(0f, 1f), new Vector2(0f, 1f));
            barBg.gameObject.SetActive(false);
            progressFill = Panel(barBg, Vector2.zero, new Vector2(0f, 13f),
                new Color(1f, 0.84f, 0.42f), new Vector2(0f, 1f), new Vector2(0f, 1f))
                .GetComponent<Image>();
            subText = Label(card, "🍭 或棒棒糖立即开启", 19, Color.white,
                new Vector2(14f, -96f), new Vector2(300f, 24f));
        }

        Transform Panel(Transform parent, Vector2 pos, Vector2 size, Color color,
            Vector2 anchorMin, Vector2 anchorMax)
        {
            var go = new GameObject("Panel");
            go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>();
            rt.anchorMin = anchorMin; rt.anchorMax = anchorMax;
            rt.pivot = new Vector2(anchorMin.x, 1f);
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            go.AddComponent<Image>().color = color;
            return go.transform;
        }

        Text Label(Transform parent, string text, int size, Color color,
            Vector2 pos, Vector2 sizeDelta)
        {
            var go = new GameObject("Label");
            go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>();
            rt.anchorMin = new Vector2(0f, 1f); rt.anchorMax = new Vector2(0f, 1f);
            rt.pivot = new Vector2(0f, 1f);
            rt.anchoredPosition = pos;
            rt.sizeDelta = sizeDelta;
            var t = go.AddComponent<Text>();
            t.text = text;
            t.font = font;
            t.fontSize = size;
            t.color = color;
            t.fontStyle = FontStyle.Bold;
            t.lineSpacing = 1.25f;
            var outline = go.AddComponent<Outline>();
            outline.effectColor = new Color(0.05f, 0.18f, 0.12f, 0.9f);
            outline.effectDistance = new Vector2(1.6f, -1.6f);
            return t;
        }

        void Update()
        {
            var gm = GameManager.Instance;
            if (gm == null) return;
            if (gm.Phase == Phase.Training)
            {
                int m = Mathf.FloorToInt(gm.TrainLeft / 60f);
                int s = Mathf.FloorToInt(gm.TrainLeft % 60f);
                progressText.text = $"❄ 严苛训练 {m}:{s:00}";
                progressFill.rectTransform.sizeDelta =
                    new Vector2(300f * Mathf.Clamp01(gm.TrainLeft / gm.trainSeconds), 13f);
                progressFill.color = new Color(0.43f, 0.76f, 1f);
                subText.text = "雪天训练中，坚持住！";
            }
            else
            {
                progressText.text =
                    $"👍 点赞 <color=#C6F542>{Mathf.Min(gm.Likes, gm.likeTarget):N0}</color> / {gm.likeTarget:N0}";
                progressFill.rectTransform.sizeDelta =
                    new Vector2(300f * Mathf.Clamp01((float)gm.Likes / gm.likeTarget), 13f);
                progressFill.color = new Color(1f, 0.84f, 0.42f);
                subText.text = "🍭 或棒棒糖立即开启";
            }
        }
    }
}
