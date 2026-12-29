# Agent Harness 形式化验证（vHarness）

- **规范名**：vHarness — 通过微内核架构形式化验证 AI Agent Harness
- **别名**：vHarness、veriDSH、veriPi、async safety（异步安全）、Agent 微内核
- **象限**：techniques
- **领域**：系统软件 / 形式化方法 / AI Agent 运行时
- **首次发现**：2026-12-29（2026-W53）
- **最近复核**：2026-12-29
- **技术成熟度**：研究原型——arXiv 预印本（2026-12-13 提交，16 页），未见同行评审
- **个人环（建议）**：Inbox（跟踪）
- **个人环（已确认）**：_（空白）_
- **掌握程度（已确认）**：_（空白）_

## 来源

- arXiv:2612.20556（Hengbin Zhang, Dong Du, Erhu Feng, Ming Fu, Yubin Xia, Haibo Chen；上海交大 IPADS + 华为；2026-12-13）— https://arxiv.org/abs/2612.20556
- 中文解读（机器之心，2026-12-24）— https://news.qq.com/rain/a/20261224A0I4L000

## 原理

- **问题**：Agent Harness 决定 LLM 看到什么、能在本机做什么。论文定义"异步安全"（async safety）：用户取消后未撤销的工具调用仍在改文件、工具结果错配导致重复劳动烧 token 等。Pi 和 DeepSeek Harness 都反复修过违反异步安全的 bug。
- **观察**：UI 与插件生态庞大且快速演化，而决定异步安全的状态核心很小且稳定 → 借鉴微内核，把控制逻辑隔离为每会话一个可验证的小内核，宿主服务异步做 I/O。
- **验证**：在 Verus 中用三层架构证明——每次 run-to-completion 内核调用的中断安全因果精化；对调用序列归纳证明跨异步中断的安全性；与异步宿主模型组合，把保证扩展到工具启动等外部效果。
- **数据**：veriPi / veriDSH 通过全部 17,719 个上游测试；63 个评估的故障场景全部拦截；规避 Pi 与 DSH 历史 846 个状态类 bug 中的 440 个（52.0%）；每轮增加约 1 ms 延迟（端到端开销 < 0.5%）。

## 局限与反证

- 预印本，未经同行评审；"846 个历史 bug 中 52% 属状态类"是作者归类口径。
- 只验证内核控制逻辑，UI 与第三方插件不在验证范围内；兼容层仍依赖原生测试集。
- 性能与故障拦截数据来自作者环境，尚无独立复现。

## 已有知识关联

- 与经典原则"机制精简"呼应：可验证的内核必须小（见 `techniques/least-privilege.md`）。
- 与 `techniques/agent-skill-supply-chain.md`、`techniques/agentic-security-evaluation.md` 构成 Agent 可靠性的三个层面：制品信任、行为评测、运行时正确性。

## 推荐理由

把操作系统领域几十年的"微内核 + 形式化验证"迁移到 Agent Harness，是本期最具迁移价值的研究思路：即使不写 Rust/Verus，"把状态核心缩到可审阅、把生态放到核外"的架构判断也可直接借用。

## 下次复核条件

- 出现同行评审版本或开源仓库（veriDSH / veriPi）被社区复现；
- 其他 Harness（如 Claude Code、Codex、Cline 等）采用类似微内核拆分或公开讨论异步安全。
