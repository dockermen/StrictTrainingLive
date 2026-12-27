'use strict';
const { test } = require('node:test');
const assert = require('node:assert');
const { normalize, giftKind } = require('../src/normalize');

function pack(type, data) {
  return JSON.stringify({ Type: type, ProcessName: 'chrome', Data: JSON.stringify(data) });
}
const user = { Nickname: '小满', DisplayId: 'xiaoman' };

test('comment 666', () => {
  const ev = normalize(pack(1, { MsgId: 1, User: user, Content: '666' }));
  assert.deepStrictEqual(ev, { type: 'comment', user: '小满', text: '666', count: 1, gift: '', msgId: '1' });
});

test('like count', () => {
  const ev = normalize(pack(2, { MsgId: 2, User: user, Count: 37, Total: 1000 }));
  assert.strictEqual(ev.type, 'like');
  assert.strictEqual(ev.count, 37);
});

test('follow/share/enter -> join', () => {
  for (const t of [3, 4, 8]) {
    assert.strictEqual(normalize(pack(t, { MsgId: t, User: user })).type, 'join');
  }
});

test('gift by name', () => {
  const ev = normalize(pack(5, { MsgId: 5, User: user, GiftName: '棒棒糖', GiftCount: 1, DiamondCount: 9 }));
  assert.strictEqual(ev.gift, 'lollipop');
  assert.strictEqual(normalize(pack(5, { User: user, GiftName: '啤酒', GiftCount: 2, DiamondCount: 2 })).gift, 'beer');
});

test('gift fallback by diamond value', () => {
  assert.strictEqual(giftKind('未知礼物', 1), 'heart');
  assert.strictEqual(giftKind('未知礼物', 5000), 'rocket');
});

test('irrelevant types and garbage -> null', () => {
  assert.strictEqual(normalize(pack(6, { User: user })), null);
  assert.strictEqual(normalize('not json'), null);
  assert.strictEqual(normalize(null), null);
});
