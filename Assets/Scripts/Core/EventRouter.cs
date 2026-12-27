using UnityEngine;

namespace StrictTraining
{
    /// <summary>
    /// Single entry point for every live event (simulated or real SDK).
    /// This is the Unity equivalent of the web prototype's
    /// window.LiveGame.dispatch(event).
    /// </summary>
    public class EventRouter : MonoBehaviour
    {
        public static EventRouter Instance { get; private set; }
        void Awake() => Instance = this;

        public void Dispatch(LiveEvent ev)
        {
            var gm = GameManager.Instance;
            var fm = FormationManager.Instance;
            if (gm == null || fm == null) return;
            string user = string.IsNullOrEmpty(ev.User) ? NamePool.Random() : ev.User;

            switch (ev.Type)
            {
                case LiveEventType.Join:
                {
                    RunnerController last = null;
                    int n = Mathf.Clamp(ev.Count, 1, 30);
                    for (int i = 0; i < n; i++)
                        last = fm.AddRunner(n == 1 ? user : null);
                    if (n > 1) gm.Log($"{n} 位观众加入队伍，当前 {fm.Count} 人");
                    else if (last != null) fm.Feature(last, 2.2f);
                    break;
                }
                case LiveEventType.Like:
                    gm.AddLikes(Mathf.Max(1, ev.Count));
                    break;
                case LiveEventType.Comment:
                    if (!string.IsNullOrEmpty(ev.Text) && ev.Text.Contains("666"))
                    {
                        EggDropper.Instance?.Drop(8);
                        gm.Log($"{user} 评论 666，天上掉奶蛋");
                    }
                    else gm.Log($"{user}：{ev.Text}");
                    break;
                case LiveEventType.Gift:
                    HandleGift(user, ev.Gift);
                    break;
            }

            // Real SDK events must be acked after handling (see SDK adapter).
            LiveOpenSdkAdapter.Instance?.Ack(ev);
        }

        void HandleGift(string user, GiftKind gift)
        {
            var gm = GameManager.Instance;
            var fm = FormationManager.Instance;
            var r = fm.FindByName(user) ?? fm.RandomRunner();
            if (r == null) return;

            switch (gift)
            {
                case GiftKind.Heart:
                    r.ChangeType();
                    fm.Feature(r, 3f);
                    gm.Log($"{user} 送爱心：{r.DisplayName} 换角色");
                    break;
                case GiftKind.Beer:
                    fm.Feature(r, 6f);           // solo dance + camera close-up
                    gm.Log($"{user} 送啤酒：{r.DisplayName} 绷不住了，出列跳舞");
                    break;
                case GiftKind.Rose:
                    fm.AllDance(8f);
                    gm.Log($"{user} 送玫瑰：全队绷不住，一起跳舞");
                    break;
                case GiftKind.Rocket:
                    gm.BoostSpeed(10f);
                    gm.Log($"{user} 触发加速跑");
                    break;
                case GiftKind.Lollipop:
                    gm.Log($"{user} 送棒棒糖，跳过攒赞");
                    gm.StartTraining("棒棒糖");
                    break;
            }
        }
    }

    public static class NamePool
    {
        static readonly string[] Names =
        {
            "小满","阿橘","栗子","北辰","Una","Limbo","秋月枫","竹续","离希烟","透明",
            "高希烟","Mikiano","用户1118","山东大锅","糯米团","可乐加冰","晚风","青柠",
            "大壮","桃桃","阿澈","小鱼干","芒果","七七","老白","南风","一颗糖","阿宁","柚子","星野"
        };
        public static string Random()
        {
            string n = Names[UnityEngine.Random.Range(0, Names.Length)];
            if (UnityEngine.Random.value < 0.35f) n += UnityEngine.Random.Range(2, 99);
            return n;
        }
    }
}
