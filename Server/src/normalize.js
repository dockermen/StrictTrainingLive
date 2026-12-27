'use strict';
/**
 * Normalize DouyinBarrageGrab (ape-byte/DouyinBarrageGrab) messages into
 * StrictTraining live events consumed by the Unity client.
 *
 * Grabber pack format: { Type: number, ProcessName: string, Data: string(JSON) }
 *   Type 1=弹幕 2=点赞 3=进房 4=关注 5=礼物 6=统计 7=粉丝团 8=分享 9=下播
 * Data fields: MsgId, User{Nickname,DisplayId,SecUid,HeadImgUrl}, Content,
 *   LikeMsg{Count,Total}, GiftMsg{GiftId,GiftName,GiftCount,DiamondCount}
 *
 * Output event: { type:'join'|'like'|'comment'|'gift', user, text, count, gift }
 * gift kind: 'heart'|'beer'|'rose'|'rocket'|'lollipop'
 */

// Gift mapping by name first (stable across rooms), diamond value as fallback.
// Tune to the gifts actually configured in your live room.
const GIFT_BY_NAME = [
  [/爱心|小心心|heart/i, 'heart'],
  [/啤酒|beer/i, 'beer'],
  [/玫瑰|rose/i, 'rose'],
  [/火箭|跑车|飞机|rocket/i, 'rocket'],
  [/棒棒糖|lollipop/i, 'lollipop'],
];

function giftKind(giftName, diamondCount) {
  for (const [re, kind] of GIFT_BY_NAME) {
    if (giftName && re.test(giftName)) return kind;
  }
  const d = Number(diamondCount) || 0;
  if (d >= 1000) return 'rocket';    // high value: speed boost
  if (d >= 100) return 'rose';       // mid: whole team dance
  if (d >= 10) return 'lollipop';    // 棒棒糖 is typically 9-10 diamonds
  if (d >= 2) return 'beer';
  return 'heart';                    // 1-diamond gifts: change character
}

function parsePack(raw) {
  let pack = raw;
  if (typeof raw === 'string') {
    try { pack = JSON.parse(raw); } catch { return null; }
  }
  if (!pack || typeof pack !== 'object') return null;
  let data = pack.Data;
  if (typeof data === 'string') {
    try { data = JSON.parse(data); } catch { return null; }
  }
  if (!data || typeof data !== 'object') return null;
  return { type: Number(pack.Type), data };
}

/** Returns a normalized event or null when the message is not game-relevant. */
function normalize(raw) {
  const parsed = parsePack(raw);
  if (!parsed) return null;
  const { type, data } = parsed;
  const user = (data.User && (data.User.Nickname || data.User.DisplayId)) || '';
  const msgId = data.MsgId != null ? String(data.MsgId) : null;

  switch (type) {
    case 1: // 弹幕
      return { type: 'comment', user, text: data.Content || '', count: 1, gift: '', msgId };
    case 2: // 点赞 (Count = incremental likes in this pack)
      return { type: 'like', user, text: '', count: Math.max(1, Number(data.Count) || 1), gift: '', msgId };
    case 3: // 进直播间
    case 4: // 关注
    case 8: // 分享
      return { type: 'join', user, text: '', count: 1, gift: '', msgId };
    case 5: { // 礼物
      const count = Math.max(1, Number(data.GiftCount) || 1);
      return {
        type: 'gift', user, text: data.GiftName || '', count,
        gift: giftKind(data.GiftName, data.DiamondCount), msgId,
      };
    }
    default:
      return null;
  }
}

module.exports = { normalize, giftKind, parsePack };
