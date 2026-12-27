# 严苛训练 · Unity 弹幕互动直播游戏

按参考直播画面 1:1 对齐样式的 Unity 工程骨架：秋天操场红跑道、五种角色戴圣诞帽排队跑、左上规则卡、顶部点赞进度、雪天严苛训练、自动导播三机位。

## 打开运行（3 步）

1. 用 **Unity 2022.3 LTS**（Unity Hub 添加项目）打开本文件夹，等 Package Manager 拉完 URP 等包。
2. 菜单 **StrictTraining → Build Scene**，自动生成 `Assets/Scenes/Main.unity`。
3. 按 **Play**。Game 视图建议设为竖屏 540×960（或 9:16）。

> 也可以不建场景：新建空场景，放一个空物体挂 `GameBootstrap` 脚本，Play 时会自动生成全部环境和系统。

## 操作（模拟抖音事件）

底部面板按钮，或键盘：

| 按键 | 事件 |
|---|---|
| J | 关注/分享，加入跑步 |
| L | 点赞 +500（攒满 3000 开训练） |
| 6 | 评论 666，天上下奶蛋 |
| 1 | 💗 爱心：换角色 |
| 2 | 🍺 啤酒：单人出列跳舞特写 |
| 3 | 🌹 玫瑰：全队跳舞 |
| 4 | 🚀 加速跑 |
| 5 | 🍭 棒棒糖：立即开严苛训练 |
| A | 自动演示开关 |
| H | 隐藏/显示模拟面板（推流时隐藏） |

## 工程结构

```
Assets/
  Scripts/Core/
    GameBootstrap.cs        入口：生成环境/系统/相机/HUD
    GameManager.cs          回合状态机：招募攒赞→训练120秒→重置
    EventRouter.cs          事件分发（等价网页版 LiveGame.dispatch）
    LiveEvent.cs            统一事件结构
    FormationManager.cs     5车道队形、加入/特写/全队跳舞
    RunnerController.cs     单角色跑/舞动画、昵称牌
    PlaceholderFactory.cs   五种角色占位模型（图元拼搭，待换FBX）
    CameraDirector.cs       自动导播：长龙/侧面/特写
    EnvironmentBuilder.cs   操场/跑道/教学楼/秋树/路灯
    SeasonController.cs     秋天↔雪天切换
    EggDropper.cs           666 下奶蛋
    HudController.cs        直播 overlay（规则卡/点赞条/倒计时）
    SimulatedEventPanel.cs  模拟事件面板+快捷键+自动演示
  Scripts/SDK/
    LiveOpenSdkAdapter.cs   抖音 LiveOpenSDK 适配层（桩，含接入说明）
  Editor/SceneBuilder.cs    菜单一键建场景
  Models/                   放正式角色 FBX（见 Docs/奶龙模型方案）
Docs/
  参考样式规格.md            与参考直播逐项对照表
```

## 换正式奶龙模型

1. FBX 放 `Assets/Models/`，做成 Prefab，部件命名保留 Body/ArmL/ArmR/LegL/LegR/Tail，或改 `RunnerController` 走 Animator 状态机（Run/Dance/Laugh）。
2. 在 `PlaceholderFactory.Build()` 里按 type 返回对应 Prefab 实例即可，其余逻辑不动。

## 接抖音真事件

1. 开放平台创建弹幕玩法、提案过审、申请礼物/点赞/评论能力。
2. Unity 装 BGDT → 安装 LiveOpenSDK，复制官方 Samples 核对回调签名。
3. Player Settings 加脚本宏 `LIVEOPENSDK`，在 `LiveOpenSdkAdapter` 填 AppID，把后台配置的礼物 ID 映射到 GiftKind。
4. Build Windows exe 上传提审，通过后直播伴侣启动推流。

## 打包

File → Build Settings → Windows x86_64 → Build。分辨率默认竖屏 540×960，正式推流改 1080×1920（GameBootstrap 里 Screen.SetResolution）。
