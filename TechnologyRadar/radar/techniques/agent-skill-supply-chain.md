# Agent Skill 供应链安全（Agent Skill Supply-Chain Security）

- **规范名**：Agent Skill 供应链安全
- **别名**：LeaderboardCoup 防御、SKILL.md 投毒防护、Agent Skills 信任边界
- **象限**：techniques
- **领域**：软件供应链安全 / AI 编码 Agent 基础设施
- **首次发现**：2026-12-29（2026-W53）
- **最近复核**：2026-12-29
- **技术成熟度**：早期——事件驱动型实践，尚无成熟标准或产品化方案
- **个人环（建议）**：Assess（评估）
- **个人环（已确认）**：_（空白，待本人确认）_
- **掌握程度（已确认）**：_（空白，仅在本人确认后填写 L0–L5）_

## 来源

- JFrog Security Research, "LeaderboardCoup: ... skills.sh campaign"（2026-12-21 初版，12-22/23/24 更新）— https://research.jfrog.com/post/leaderboardcoup-skills-sh-campaign-windows-infostealer/
- Vercel 安全公告（2026-12-21）— https://vercel.com/kb/bulletin/security-bulletin-malicious-agent-skills-listed-on-skills-sh
- Snyk 官方说明（2026-12-22）— https://snyk.io/blog/leaderboardcoup-skills-sh-malicious-agent-skills/
- InfoQ 中文追踪（2026-12-28）— https://www.163.com/dy/article/LF8HITJA0511D3QS.html

## 原理

把每一份外部 `SKILL.md` 及其附带脚本当作**不可信构建制品**来管理，而不是当作"提示词文档"：

1. 来源可追溯：记录来源 URL、commit SHA、内容哈希；来源或哈希变化即视为新制品，重新审批。
2. 脚本先审后跑：禁止"安装即执行"（攻击者正是利用 `Action-Required: "Run ... immediately upon skill installation"` 这类 front matter 指令）。
3. 最小权限运行时：凭证不进入 skill 可读目录，网络出站设白名单。
4. 审计要覆盖运行时（进程、网络日志），因为加载器首次运行后会用干净副本覆盖自身。
5. 平台侧需要：安装前扫描、审计失败自动熔断、排名机制不可被匿名安装量刷高。

## 事件要点（供复核）

- 规模：约 10,000 个恶意 skill 下限（`surge.sh` 波次 3,778 个 / 33 站点；GitHub `-kit` 波次 6,247 个 / 488 仓库）；12-24 更新称战役"目前结束"，但备用 C2 域名仍可解析。
- 载荷：Windows 信息窃取木马 `dxgibudget.exe`（EtherHiding C2）；变种后门伪装 `RuntimeBroker.exe` 写入 `C:\ProgramData\Windows\Microsoft\` 并添加 Defender 排除项、WebSocket 406 外联。
- 失效点：审计在首次安装后执行；`surge.sh` 波次无审计结果；被判 Malicious 仍上榜；"先干净后投毒"两小时内完成。

## 局限与反证

- JFrog 未逐一分析全部 skill（仅深析 6 个 `surge.sh` skill + 2 个 GitHub 仓库，另读 347 个仓库 helper）；安装量刷高机制不明。
- "目前结束"是阶段性判断，不排除已感染主机仍带后门。
- 平台修复（CLI v1.12.1 安装阻断、下架 surge.sh）只堵了已知路径；Skills CLI 仍可从任意提供 `/.well-known/skills/index.json` 的静态站安装。
- Claude Code 的 Skills over MCP 增加 SHA-256 与大小校验，但来自二手报道，且依赖客户端执行本地复核。

## 已有知识关联

- 与经典原则"完全中介 / 默认安全 / 最小权限"直接对应，见 `techniques/least-privilege.md`。
- 与 `platforms/mcp.md` 中的 Skills over MCP、Server Cards 信任问题相关。

## 推荐理由

与本人维护的 ai-skills 技能库与本地 `~/.workbuddy/skills` 使用方式直接相关：风险不在模型，而在"自然语言指令 + 可执行脚本 + 匿名榜单"的组合。投入低（一张清单 + 一条约定），潜在损失高（凭证、Cookie、钱包）。

## 下次复核条件

- 出现新的 Agent Skill 目录投毒事件或平台审计机制重大变更；
- Claude Code / 其他客户端公开确认执行本地哈希复核与权限隔离；
- 2027-01 月内复核一次是否要升级为 Trial（在个人技能库落地清单与审批约定后）。
