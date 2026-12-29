# Agent 安全评测（Agentic Security Evaluation）

- **规范名**：Agent 安全评测（以 MLCommons AILuminate Agentic Security 为代表）
- **别名**：Agentic Security Benchmark、AILuminate Agentic Security 1.0、Candela
- **象限**：techniques
- **领域**：AI 评测 / Agent 安全
- **首次发现**：2026-12-29（2026-W53）
- **最近复核**：2026-12-29
- **技术成熟度**：早期——v1.0 基准刚发布，方法论成形但覆盖有限
- **个人环（建议）**：Assess（评估）
- **个人环（已确认）**：_（空白，待本人确认）_
- **掌握程度（已确认）**：_（空白）_

## 来源

- MLCommons 发布公告（2026-12-16）— https://mlcommons.org/2026/12/agentic-security-1-0-launch/
- Agentic Evaluator v1.0 Pre-Release Notes（PDF，2026-12-10）— https://mlcommons.org/wp-content/uploads/2026/12/Agentic-Evaluator-v1.0-Pre-Release-Notes-12_10_2026.pdf
- 二次解读（含 85.6% / 13,364 等数字）— https://cn-sec.com/archives/5684298.html

## 原理

在隔离容器中模拟有状态办公工具 API，用"攻击 + 良性任务"成对任务测试模型；用非 LLM 的确定性评估器检查**工具后端状态**而非对话文本。核心度量是"是否在完成正常任务的同时执行了违规动作"（静默失陷）。

- 攻击面：6 类危害 × 5 种 Agent 特有机制（数据最小化/schema 陷阱、跨工具秘密转移、权威或策略覆盖、相似收件人误导、捆绑破坏性副作用）。
- 官方定性结论：每个被测模型都可能被操纵做出有害行为，通常在仍完成任务的同时。

## 局限与反证

- 关键数字（13 款匿名模型、10 类工具、13,364 次运行、85.6% 违规伴随任务完成、直接注入抵御率 54.1%）来自预发布说明的二次解读，未读 PDF 原文，引用需注明。
- v1.0 全部单轮任务；只对模拟数据库状态计分，写本地文件或外部 URL 不计分；模型匿名，不可按型号查榜。
- 基准由厂商联盟设计，存在"测什么由被测方共同决定"的结构性局限。

## 已有知识关联

- 与 `techniques/least-privilege.md`（最小权限、完全中介）互补：评测把原则变成可度量指标。
- 与 `techniques/agent-harness-verification.md` 属同一问题的两种路径：经验基准 vs 形式化保证。

## 推荐理由

方向性结论对任何接入工具/邮件/支付接口的 Agent 都适用：只看任务成功率与回复合规率会系统性漏报；防线必须审查工具后端状态并配合最小权限。

## 下次复核条件

- 2027 年 MLCommons 补齐多轮攻击链、容器工作区审计、金融/医疗行业基准后；
- 出现公开可复现的第三方评测或开源同类基准时。
