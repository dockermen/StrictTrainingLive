# 编译运行：GitHub Actions 与 Windows 服务器连接器

## 路线 A：GitHub Actions（已配置）

工作流 `.github/workflows/unity-windows.yml`，push 到 main 自动触发：

1. **validate-windows**（windows-latest）：校验工程结构，立刻能跑。
2. **unity-build**（GameCI）：真 Unity 编译 Windows player。需要仓库 Secrets：
   - `UNITY_LICENSE`：本机 Unity Hub 激活后 `C:\ProgramData\Unity\Unity_lic.ulf` 的全文
   - `UNITY_EMAIL` / `UNITY_PASSWORD`：Unity 账号
   - 没加 Secrets 时这步自动跳过并给出警告，不会红。
3. **run-windows**（windows-latest）：下载构建产物，运行 exe 自动截图，
   截图和 player.log 作为 artifact `unity-screenshot` 上传。

加 Secrets 路径：仓库 Settings → Secrets and variables → Actions → New repository secret。

## 路线 B：Windows 服务器连接器（已写好）

`Tools/windows-agent/`：一个只允许白名单动作的 Python agent。

部署：
1. 服务器装 Unity 2022.3 LTS + Python 3.11+，工程放 `C:\StrictTrainingLive`。
2. 改 `install.ps1` 里的 token 和路径，运行它。
3. 用 Tailscale 或 Cloudflare Tunnel 把 `127.0.0.1:8765` 暴露给 Muse，
   把 tunnel 地址和 token 告诉 Muse（token 走安全方式，不要贴公开渠道）。

接口：`GET /health`、`POST /git-pull`、`POST /build`、`POST /run-capture`、
`GET /screenshot`、`GET /log?name=build|player`，全部要 `Authorization: Bearer <token>`。
不提供任意命令执行。

## 截图机制

Player 启动参数 `-capture -capturePath screenshot.png -captureDelay 6`：
自动触发一次啤酒礼物特写，等待后截图并退出。CI 和 agent 共用。
