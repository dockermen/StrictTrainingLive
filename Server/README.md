# 严苛训练弹幕中台（非官方协议路线）

```
抖音直播伴侣 / 浏览器直播间
  → DouyinBarrageGrab（Windows 系统代理抓包，ws://127.0.0.1:8888）
  → 本 Node 中台（归一化、去重、礼物映射，ws://127.0.0.1:8081）
  → Unity 客户端 BarrageClient → EventRouter
```

## 使用步骤（Windows 直播机）

1. 下载 DouyinBarrageGrab 发行版：
   "https://gitee.com/haodong108/dy-barrage-grab/releases"
   管理员身份运行，首次安装自签名证书。**必须先启动它，再打开直播伴侣/浏览器进直播间**，中途无法监听已建立的弹幕流。
2. 启动中台：
   ```powershell
   cd Server
   npm install
   npm start
   ```
   健康检查：`http://127.0.0.1:8081/health` 应显示 grabber: connected。
3. 启动 Unity player（默认连 ws://127.0.0.1:8081）：
   ```powershell
   StrictTrainingLive.exe
   # 中台在另一台机器时：
   StrictTrainingLive.exe -barrageServer ws://192.168.1.10:8081
   # 纯模拟器模式：
   StrictTrainingLive.exe -noBarrage
   ```

## 本地测试（无直播间）

```powershell
npm run simulate   # 每 2.5 秒发假事件：加入/点赞/666/礼物轮换
npm test           # 归一化单元测试
```

## 事件映射

| 抓取类型 | 游戏事件 |
|---|---|
| 弹幕 (1) | comment，含 666 掉奶蛋 |
| 点赞 (2) | like，Count 为增量点赞数 |
| 进房/关注/分享 (3/4/8) | join，加入跑步队列 |
| 礼物 (5) | gift，按礼物名映射：爱心→换角色、啤酒→绷不住、玫瑰→全队舞、火箭→加速、棒棒糖→开训练；未知礼物按抖币值兜底 |

礼物映射在 `src/normalize.js` 的 `GIFT_BY_NAME`，按你直播间实际礼物调整。

## 风险提示

非官方协议：抖音更新可能导致抓取失效（等抓取工具更新）；系统代理抓包需管理员权限和自签名证书；无人直播/挂机行为本身有平台处罚风险。此路线用于前期验证和自播测试，正式分发仍建议走开放平台官方能力（见 Docs/FAQ.md Q4/Q5）。
