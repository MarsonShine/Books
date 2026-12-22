# AI 智能体设计模式（Design Patterns for AI Agents）

本专题收录 [aipatterns.io](https://www.aipatterns.io/design-patterns) 的 **Design Patterns for AI Agents** 系列文章。该系列由 [Miodrag Vilotijevic (@Mijuraaa)](https://x.com/Mijuraaa) 维护，目前共 5 篇，内容会持续增加。

每篇文章只保留中文译文，文件名为 `<slug>.zh.md`，配图放在 `images/<slug>/` 下；英文原文不随仓库保存，正文头部的“原文”链接直达 aipatterns.io。译文均经过至少两轮对照原文的校对与润色，校对记录保存在仓库的 `docs/reviews/design-patterns-for-ai-agents/` 目录。

## 文章列表

| 模式 | 标注 | 译文 | 简介 |
| --- | --- | --- | --- |
| **Backlog**（Loop 待办队列） | Original | [中文](backlog.zh.md) | 把智能体的指令放进待办队列，使循环在运行时可被观察和操控。 |
| **Behavior Policy**（行为策略） | Original | [中文](behavior-policy.zh.md) | 让 AI 智能体随上下文变化，在运行时切换行为。 |
| **Gearbox**（AI Harness 模式） | Original | [中文](gearbox.zh.md) | 在智能体循环运行期间改变其推进方式。 |
| **LLM Gateway**（大模型网关） | — | [中文](llm-gateway.zh.md) | 为调用不同提供商的语言模型提供统一接口。 |
| **Loop Checkpoints**（循环检查点） | Original | [中文](loop-checkpoints.zh.md) | 为 AI 智能体的执行过程提供版本控制。 |

## 阅读建议

- 先读 **Backlog**：它给出“循环即数据”的基础，后面的模式大多建立在 Loop 与 Backlog 之上。
- **Gearbox** 与 **Backlog** 成对使用：Backlog 保存待处理的指令，Gearbox 决定它何时运行。
- **Behavior Policy** 可以和 **Gearbox** 配合：Gearbox 提供的暂停点，正好可以用来评估行为策略。
- **Loop Checkpoints** 为执行过程增加类似版本控制的回退与重做能力，可与 Backlog、Gearbox 组合使用。
- **LLM Gateway** 是一个集成模式，关注如何以统一接口接入不同提供商的模型。

## 来源与说明

- 系列首页：<https://www.aipatterns.io/design-patterns>
- 文中代码、图表与英文原文均来自 aipatterns.io；中文译文由本仓库整理，供学习参考。英文原文按原站链接查阅，仓库内不再另存。
- “标注”列对应原站文章标签：标为 `Original` 的文章带有原站原创标识。
