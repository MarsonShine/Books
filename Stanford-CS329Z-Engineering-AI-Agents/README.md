# Stanford CS329Z：AI 智能体工程（Engineering AI Agents）

斯坦福大学 2026 年秋季课程 **CS329Z: Engineering AI Agents** 的 16 讲正课学习材料。每讲提供三份独立文档：英文转写原文、中文译文和中文精华版。

- **课程主页**：[cs329z.stanford.edu](https://cs329z.stanford.edu/)
- **视频播放列表**：[Stanford CS329Z: Engineering AI Agents](https://www.youtube.com/playlist?list=PLPRcF5HR02_U)
- **开课团队**：Diyi Yang、Michael Ryan、John Yang

## 范围说明：从 18 个视频到 16 讲

播放列表共有 18 个视频。本专题只收录编号 L01–L16 的 16 讲正课，不收录以下两场：

- Terminal-Bench 客座讲（Alex Shaw 与 Ryan Marten）
- Andrew Ng 与 Diyi Yang 的炉边对话

原因是这两场不属于正课编号体系；课程主线中的设计模式、记忆、数据、评估、安全与编码智能体内容均保留在 L01–L16 中。

## 文件组织与阅读顺序

每讲有三个文件，命名规则为 `Lnn-主题.en.md`、`Lnn-主题.zh.md`、`Lnn-主题.essence.md`：

| 文件 | 内容 |
| --- | --- |
| `.essence.md` | 精华版：一句话主旨、分节要点、对比表/流程、关键数字速查、「只带走五句话」。约 4–6 千字，适合先读或复习。 |
| `.zh.md` | 中文译文：与英文原文逐段同序、同时间戳，按小节对应。 |
| `.en.md` | 英文原文：由 YouTube `en-orig` 自动字幕整理，按句合并成段，段首标注视频时间戳。 |

建议阅读顺序：先读精华版建立框架，再读中文译文核对论证与例子，需要引用原话或核对术语时回看英文原文。三份文件在文首互相链接。

## 字幕与翻译口径

- 英文原文取自 YouTube 自动英文字幕的 `en-orig` 原始英文轨道；只做最小修订：清理无意义语气标签、按句合并、修正少量明显的 ASR 错词（如 OpenClaw、GOMS、LongNAP）。
- 中文译文按段对应英文原文，保留时间戳、专名、数字和公式符号；专名首次出现时可保留英文并补中文说明。
- 听不清处英文记作 `[INAUDIBLE]`，中文对应记作 `（听不清）`；当前转写中没有需要标记的段落，两边计数均为 0。
- 精华版是解读性重写，只依据本讲转写与译文；标为「解读」的内容属于整理者归纳，不是讲者原话。

## 课程进度

| 讲次 | 主题 | 主讲 | 时长 | 文档 | 状态 |
| --- | --- | --- | --- | --- | --- |
| L01 | What Are AI Agents? | Diyi Yang | 1:09:36 | [英](L01-What-Are-AI-Agents.en.md) · [中](L01-What-Are-AI-Agents.zh.md) · [精华](L01-What-Are-AI-Agents.essence.md) | 已完成 |
| L02 | LLMs for Agent Builders: Context Engineering | Michael Ryan | 1:17:53 | [英](L02-LLMs-for-Agent-Builders-Context-Engineering.en.md) · [中](L02-LLMs-for-Agent-Builders-Context-Engineering.zh.md) · [精华](L02-LLMs-for-Agent-Builders-Context-Engineering.essence.md) | 已完成 |
| L03 | RAG Explained: From BM25 to Agentic RAG | Diyi Yang | 1:16:31 | [英](L03-RAG-Explained.en.md) · [中](L03-RAG-Explained.zh.md) · [精华](L03-RAG-Explained.essence.md) | 已完成 |
| L04 | How AI Agents Use Tools: Function Calling & MCP | Diyi Yang | 1:19:16 | [英](L04-How-AI-Agents-Use-Tools.en.md) · [中](L04-How-AI-Agents-Use-Tools.zh.md) · [精华](L04-How-AI-Agents-Use-Tools.essence.md) | 已完成 |
| L05 | DSPy vs. LangGraph: AI Agent Frameworks Explained | Michael Ryan | 1:17:14 | [英](L05-DSPy-vs-LangGraph.en.md) · [中](L05-DSPy-vs-LangGraph.zh.md) · [精华](L05-DSPy-vs-LangGraph.essence.md) | 已完成 |
| L06 | AI Agent Design Patterns: ReAct, CodeAct & More | Michael Ryan | 1:16:51 | [英](L06-AI-Agent-Design-Patterns.en.md) · [中](L06-AI-Agent-Design-Patterns.zh.md) · [精华](L06-AI-Agent-Design-Patterns.essence.md) | 已完成 |
| L07 | How AI Agent Memory Works: MemGPT & Memory Types | Michael Ryan | 1:18:55 | [英](L07-How-AI-Agent-Memory-Works.en.md) · [中](L07-How-AI-Agent-Memory-Works.zh.md) · [精华](L07-How-AI-Agent-Memory-Works.essence.md) | 已完成 |
| L08 | Multi-Agent Systems: When More Agents Help or Hurt | Michael Ryan | 1:18:56 | [英](L08-Multi-Agent-Systems.en.md) · [中](L08-Multi-Agent-Systems.zh.md) · [精华](L08-Multi-Agent-Systems.essence.md) | 待完成 |
| L09 | Optimizing AI Agents: Prompts vs. Weights (GEPA, GRPO) | Michael Ryan | 1:20:34 | [英](L09-Optimizing-AI-Agents-Prompts-vs-Weights.en.md) · [中](L09-Optimizing-AI-Agents-Prompts-vs-Weights.zh.md) · [精华](L09-Optimizing-AI-Agents-Prompts-vs-Weights.essence.md) | 待完成 |
| L10 | What Data Do AI Agents Need? | John Yang | 1:24:38 | [英](L10-What-Data-Do-AI-Agents-Need.en.md) · [中](L10-What-Data-Do-AI-Agents-Need.zh.md) · [精华](L10-What-Data-Do-AI-Agents-Need.essence.md) | 待完成 |
| L11 | Better Data for AI Agents: Data Selection & Quality | John Yang | 1:14:58 | [英](L11-Better-Data-for-AI-Agents.en.md) · [中](L11-Better-Data-for-AI-Agents.zh.md) · [精华](L11-Better-Data-for-AI-Agents.essence.md) | 待完成 |
| L12 | How to Evaluate AI Agents: Benchmark Design | John Yang | 1:21:11 | [英](L12-How-to-Evaluate-AI-Agents.en.md) · [中](L12-How-to-Evaluate-AI-Agents.zh.md) · [精华](L12-How-to-Evaluate-AI-Agents.essence.md) | 待完成 |
| L13 | LLM-as-a-Judge: How to Grade AI Agents | John Yang | 1:20:02 | [英](L13-LLM-as-a-Judge.en.md) · [中](L13-LLM-as-a-Judge.zh.md) · [精华](L13-LLM-as-a-Judge.essence.md) | 待完成 |
| L14 | AI Agent Safety: Prompt Injection & Guardrails | Diyi Yang | 1:17:10 | [英](L14-AI-Agent-Safety.en.md) · [中](L14-AI-Agent-Safety.zh.md) · [精华](L14-AI-Agent-Safety.essence.md) | 待完成 |
| L15 | How Coding Agents Work: SWE-agent & Claude Code | John Yang | 1:22:31 | [英](L15-How-Coding-Agents-Work.en.md) · [中](L15-How-Coding-Agents-Work.zh.md) · [精华](L15-How-Coding-Agents-Work.essence.md) | 待完成 |
| L16 | Proactive AI Agents: When Should AI Act on Its Own? | Diyi Yang | 1:02:10 | [英](L16-Proactive-AI-Agents.en.md) · [中](L16-Proactive-AI-Agents.zh.md) · [精华](L16-Proactive-AI-Agents.essence.md) | 已完成 |

## 课程主线

| 模块 | 讲次 | 核心问题 |
| --- | --- | --- |
| 基础与上下文 | L01–L02 | 什么是智能体；模型如何采样、训练，以及上下文如何组织 |
| 检索与工具 | L03–L05 | RAG、工具调用与 MCP、DSPy 与 LangGraph 的编排差异 |
| 智能体设计 | L06–L08 | 设计模式、记忆架构与多智能体协作的收益和代价 |
| 优化与数据 | L09–L11 | 提示词优化与权重优化；智能体需要什么数据、如何筛选 |
| 评估与安全 | L12–L14 | 基准设计、LLM-as-a-Judge、提示注入与防护 |
| 前沿形态 | L15–L16 | 编码智能体如何工作；主动式智能体何时该行动 |

## 返回

[返回 Books 首页](../README.md)
