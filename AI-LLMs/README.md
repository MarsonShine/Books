记录平常接触到的AI领域相关概念与知识点，以及一些论文翻译

- 张奇著作的[《大规模语言模型：从理论到实践》](books/大规模语言模型：从理论到实践.pdf)

## 大模型与推理手册

Tech with Mak 的《读懂 AI》系列手册，每册 33 页。

- 第 01 册 [读懂注意力机制](understanding-attention-zh.md)　从 Q、K、V 和缩放点积讲起，介绍因果掩码、多头注意力、RoPE、KV 缓存、FlashAttention 及 PyTorch 实现。
    - 拓展阅读 01　[小林点了什么？从两张小票读懂注意力机制](attention-explained.md)
    - [英文原版 PDF](asserts/understanding-attention/understanding-attention.pdf)
- 第 02 册 [读懂 KV 缓存](understanding-kv-cache-zh.md)　从自回归解码中的重复计算讲起，推导缓存容量公式，比较 MHA、GQA、MQA 和 MLA 的内存用量，再看推理服务如何管理缓存。
    - 拓展阅读 02　[为什么要缓存 K 和 V？跟着模型生成一句话](kv-cache-explained.md)
    - [英文原版 PDF](asserts/understanding-kv-cache/understanding-kv-cache.pdf) · [X 原帖](https://x.com/techNmak/status/2134636638584406192)

## AI Agent 与 Harness

- [Agent 如何分配剩余时间](Agent-Time-Budget.md) 从交付前的 35 分钟理解时间预算、时间估计、Anytime Algorithm 和元推理。

- [OpenAI Persistent 模式原理与 C# 实践](Persistent-Reasoning-Explained.md) 用同一道排程题对照 Python 原生 API 与 .NET Harness，讲解时间预算、Anytime Algorithm 和元推理，演示如何根据历史耗时和任务进展调整策略。

- [第七章读书笔记：Agent 的评估](Agent-Evaluation-Explained.md)：成功与可靠性指标、评估环境、验证器、失败归因、统计判断和成本权衡。
- [第八章读书笔记：模型后训练](Model-Post-Training-Explained.md)：参数更新、预训练与中期训练、SFT、强化学习、奖励设计和蒸馏。
- [第九章读书笔记：Agent 的持续进化](Agent-Continual-Evolution-Explained.md)：从轨迹提炼经验，将经验写入知识、指令、程序或参数，并验证、发布和维护。
- [第十章读书笔记：多 Agent 协作](Multi-Agent-Collaboration-Explained.md)：上下文与拓扑、任务交接、通信控制、并发故障、独立审核和 Agent 社会。
- [ChatGPT 是怎么把 Computer Use 做“丝滑”的：从截屏循环到实时流](Skydive-Computer-Use-Explained.md)：以 Skydive 为例，拆解实时观察、流式指令、共享控制与实时安全，并区分官方信息、逆向发现和推断边界。
- [Agent 的上下文不是数据库：从 Context Window 到 Context Runtime](Context-Engineering-Agent-Harness.md)：从上下文工作集、长期记忆、执行账本、Skill / Tool 发现和 KV Cache 出发，梳理 Agent 的 Context Runtime 与 Harness 设计。
- [《深入理解 AI Agent：设计原理与工程实践》](https://github.com/bojieli/ai-agent-book)：围绕“Agent = LLM + 上下文 + 工具”展开，覆盖上下文工程、用户记忆与知识库、工具、评估、持续进化和多 Agent 协作，并提供配套实验。
- [Learn Harness Engineering](https://github.com/walkinglabs/learn-harness-engineering)：以项目实践学习如何构建可靠的 AI Coding Agent 环境，重点讨论 Instructions、State、Verification、Scope 和 Session Lifecycle。

## AI 语音终端与小智

- [正点原子“小智盒子”局域网部署与开发指南](xiaozhi_alientek_lan_full_guide_2026-09-08.md)：板型确认、xinnan 全模块部署、OTA 与设备绑定、模型接入、网络排障和备份恢复。
- [小智 WebSocket 协议与 .NET 调试服务器](xiaozhi_protocol_dotnet_reference.md)：限定协议 v1 的可编译接入探针，以及音频封包、ASR/TTS、回合状态和打断实现边界。
