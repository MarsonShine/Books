# 最小权限与安全设计原则（经典）

- **规范名**：The Protection of Information in Computer Systems（安全设计八原则）
- **别名**：Saltzer & Schroeder 原则、least privilege（最小权限）、complete mediation（完全中介）、fail-safe defaults（默认安全）
- **象限**：techniques
- **领域**：安全架构 / 操作系统保护 / 计算机系统经典
- **首次发现**：2026-12-29（2026-W53，作为经典回顾纳入）
- **最近复核**：2026-12-29
- **原始年份**：1975（Proceedings of the IEEE, 63(9)）
- **技术成熟度**：经典（五十余年持续被引用，不随工具更迭失效）
- **个人环（建议）**：Adopt（采纳——作为评审 Agent / 权限设计的固定检查表）
- **个人环（已确认）**：_（空白）_
- **掌握程度（已确认）**：_（空白）_

## 来源

- Jerome H. Saltzer & Michael D. Schroeder, "The Protection of Information in Computer Systems", Proc. IEEE 63(9), 1975 — https://web.mit.edu/Saltzer/www/publications/protection/

## 原理（八原则）

1. Economy of mechanism（机制精简）：保护机制越小越简单，越容易验证正确。
2. Fail-safe defaults（默认安全）：默认拒绝，显式授权才放行。
3. Complete mediation（完全中介）：每次访问都检查权限，不能依赖缓存或"首次通过"。
4. Open design（开放设计）：安全性不依赖设计保密。
5. Separation of privilege（权限分离）：敏感操作需多方独立条件。
6. Least privilege（最小权限）：每个主体只拿完成任务所需的最小权限。
7. Least common mechanism（最小公共机制）：减少共享机制带来的信息泄露通道。
8. Psychological acceptability（心理可接受性）：机制易用，用户才不易绕过。

## 本期映射（2026-W53）

| 原则 | 本周案例 |
|---|---|
| 完全中介 | skills.sh 安全审计在首次安装后才跑；`surge.sh` 波次 3,778 个 skill 无审计结果 |
| 默认安全 | 匿名安装量决定榜单；三项审计中两家 FAIL 的 skill 仍展示上榜；标红不下架 |
| 最小权限 | `SKILL.md` 一句话即可诱导 Agent 安装时立即执行 node 脚本；Agent 沙箱外资源试探 |
| 机制精简 | vHarness 把 Harness 状态核心缩到可形式化验证的微内核 |
| 权限分离 | NVIDIA NOCA 的"参数绑定一次性人工审批"；agent 只提补丁、人审批提交（SQLite） |

## 局限与反证

- 1975 年的威胁模型假设访问控制矩阵与可信计算基，不覆盖"自然语言即指令"的间接注入与模型自身试探行为——原则仍然适用，但需要补上 Agent 特有的攻击面（提示注入、内容可变、行为评测）。
- 原则是启发式检查表，不提供量化保证；需要与形式化验证（如 vHarness）、确定性外部控制（如 NOCA）配合。

## 已有知识关联

- 是 `techniques/agent-skill-supply-chain.md`、`techniques/agentic-security-evaluation.md`、`techniques/agent-harness-verification.md`、`techniques/ai-assisted-maintenance.md` 的共同理论基础。

## 推荐理由

一份不会过时的评审清单：任何权限、沙箱、供应链、Agent 工具设计评审都可以逐条对照。

## 下次复核条件

- 无需定期复核；在每次涉及权限/沙箱/供应链的评审时作为检查表引用，并在知识地图确认后记录掌握程度。
