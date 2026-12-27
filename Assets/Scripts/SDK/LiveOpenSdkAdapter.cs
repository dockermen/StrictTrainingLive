using UnityEngine;

namespace StrictTraining
{
    /// <summary>
    /// Douyin LiveOpenSDK adapter (stub).
    ///
    /// After your danmaku-game proposal is approved:
    /// 1. Install BGDT in Unity, then install LiveOpenSDK from
    ///    ByteGame > ByteGame Develop Tools (channel: cp).
    /// 2. Copy Packages/com.bytedance.liveopensdk/Samples into Assets
    ///    and check the exact callback signatures of your SDK version.
    /// 3. Add scripting define LIVEOPENSDK (Project Settings > Player),
    ///    fill appId below, and uncomment/adjust the integration block.
    /// 4. Map gift IDs configured in the open platform console
    ///    (营收 > 礼物评论配置) to GiftKind in MapGift().
    /// Game logic stays untouched: everything funnels into
    /// EventRouter.Dispatch(LiveEvent).
    /// </summary>
    public class LiveOpenSdkAdapter : MonoBehaviour
    {
        public static LiveOpenSdkAdapter Instance { get; private set; }

        [Header("Fill after proposal approval")]
        public string appId = "";

        void Awake()
        {
            Instance = this;
#if LIVEOPENSDK
            InitSdk();
#else
            Debug.Log("[StrictTraining] LiveOpenSDK not enabled; simulated events only.");
#endif
        }

#if LIVEOPENSDK
        async void InitSdk()
        {
            var sdk = ByteDance.LiveOpenSdk.LiveOpenSdk.Instance;
            sdk.Initialize(appId);
            await sdk.GetRoomInfoService().WaitForRoomInfoAsync();
            var push = sdk.GetMessagePushService();
            // NOTE: adjust event names/signatures to your SDK Samples.
            push.OnLikeMessage += msg => EventRouter.Instance.Dispatch(
                new LiveEvent { Type = LiveEventType.Like, Count = (int)msg.LikeCount,
                                MsgId = msg.MsgId, MsgType = msg.MsgType });
            push.OnCommentMessage += msg => EventRouter.Instance.Dispatch(
                new LiveEvent { Type = LiveEventType.Comment, User = msg.UserName,
                                Text = msg.Content, MsgId = msg.MsgId, MsgType = msg.MsgType });
            push.OnGiftMessage += msg => EventRouter.Instance.Dispatch(
                new LiveEvent { Type = LiveEventType.Gift, User = msg.UserName,
                                Gift = MapGift(msg.GiftId), Count = (int)msg.GiftCount,
                                MsgId = msg.MsgId, MsgType = msg.MsgType });
            push.OnFollowMessage += msg => EventRouter.Instance.Dispatch(
                new LiveEvent { Type = LiveEventType.Join, User = msg.UserName,
                                MsgId = msg.MsgId, MsgType = msg.MsgType });
        }

        GiftKind MapGift(string giftId)
        {
            // TODO: replace with IDs from the open platform console.
            switch (giftId)
            {
                case "heart": return GiftKind.Heart;
                case "beer": return GiftKind.Beer;
                case "rose": return GiftKind.Rose;
                case "rocket": return GiftKind.Rocket;
                case "lollipop": return GiftKind.Lollipop;
                default: return GiftKind.Heart;
            }
        }
#endif

        /// <summary>Report fulfillment ack for real SDK events.</summary>
        public void Ack(LiveEvent ev)
        {
#if LIVEOPENSDK
            if (!string.IsNullOrEmpty(ev.MsgId))
                ByteDance.LiveOpenSdk.LiveOpenSdk.Instance
                    .GetMessageAckService().ReportAck(ev.MsgId, ev.MsgType);
#endif
        }
    }
}
