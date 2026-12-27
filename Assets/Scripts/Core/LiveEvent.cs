namespace StrictTraining
{
    public enum LiveEventType { Join, Like, Comment, Gift }
    public enum GiftKind { Heart, Beer, Rose, Rocket, Lollipop }

    /// <summary>
    /// Unified live event. Simulated panel, keyboard and the Douyin
    /// LiveOpenSDK adapter all produce this same struct, so the game
    /// logic never changes when real events are connected.
    /// </summary>
    public class LiveEvent
    {
        public LiveEventType Type;
        public GiftKind Gift;
        public string User = "";
        public string Text = "";
        public int Count = 1;
        public string MsgId = "";   // for SDK ack reporting
        public int MsgType = 0;     // for SDK ack reporting

        public static LiveEvent Join(string user, int count = 1)
            => new LiveEvent { Type = LiveEventType.Join, User = user, Count = count };
        public static LiveEvent Like(int count)
            => new LiveEvent { Type = LiveEventType.Like, Count = count };
        public static LiveEvent Comment(string user, string text)
            => new LiveEvent { Type = LiveEventType.Comment, User = user, Text = text };
        public static LiveEvent GiftOf(string user, GiftKind gift)
            => new LiveEvent { Type = LiveEventType.Gift, User = user, Gift = gift };
    }
}
