# Fundamentals of Software Architecture（第 2 版）中文精译

Mark Richards 与 Neal Ford 所著《Fundamentals of Software Architecture, 2nd Edition: A Modern Engineering Approach》的中文分章精译。原书从架构思维、架构特征、模块化与组件入手，介绍主要架构风格与模式，再讨论架构决策、风险分析、架构图、团队协作、谈判与领导等软技能，最后回到软件架构的三条定律。

本仓库按原书章节顺序收录全书三部分共 27 章译文，保留原书插图 241 幅（放在各章对应的 `images/chNN/` 目录下，图号与原文一致）。每章均经过至少两遍校对，并完成一轮全书复校；译文按章提交，图注、表题与脚注体例与原书对应。

## 目录

### 第一部分 基础

- [第 1 章 引言](ch01-introduction.md)
- [第 2 章 架构思维](ch02-architectural-thinking.md)
- [第 3 章 模块化](ch03-modularity.md)
- [第 4 章 架构特征的定义](ch04-architectural-characteristics-defined.md)
- [第 5 章 识别架构特征](ch05-identifying-architectural-characteristics.md)
- [第 6 章 度量与治理架构特征](ch06-measuring-and-governing-architecture-characteristics.md)
- [第 7 章 架构特征的作用域](ch07-scope-of-architectural-characteristics.md)
- [第 8 章 基于组件的思维](ch08-component-based-thinking.md)
- [第 9 章 基础](ch09-foundations.md)

### 第二部分 架构风格

- [第 10 章 分层架构风格](ch10-layered-architecture-style.md)
- [第 11 章 模块化单体架构风格](ch11-modular-monolith-architecture-style.md)
- [第 12 章 管道架构风格](ch12-pipeline-architecture-style.md)
- [第 13 章 微内核架构风格](ch13-microkernel-architecture-style.md)
- [第 14 章 基于服务的架构风格](ch14-service-based-architecture-style.md)
- [第 15 章 事件驱动架构风格](ch15-event-driven-architecture-style.md)
- [第 16 章 基于空间的架构风格](ch16-space-based-architecture-style.md)
- [第 17 章 编排驱动的面向服务架构](ch17-orchestration-driven-service-oriented-architecture.md)
- [第 18 章 微服务架构](ch18-microservices-architecture.md)
- [第 19 章 选择合适的架构风格](ch19-choosing-the-appropriate-architecture-style.md)
- [第 20 章 架构模式](ch20-architectural-patterns.md)

### 第三部分 技巧与软技能

- [第 21 章 架构决策](ch21-architectural-decisions.md)
- [第 22 章 分析架构风险](ch22-analyzing-architecture-risk.md)
- [第 23 章 绘制架构图](ch23-diagramming-architecture.md)
- [第 24 章 打造高效团队](ch24-making-teams-effective.md)
- [第 25 章 谈判与领导技能](ch25-negotiation-and-leadership-skills.md)
- [第 26 章 架构的交叉点](ch26-architectural-intersections.md)
- [第 27 章 软件架构法则再探](ch27-the-laws-of-software-architecture-revisited.md)

## 几处阅读提示

- 译文沿用原书的图号与表号（如“图 15-11”“表 25-1”），正文中的英文服务名、组件名与代码保持原样，便于对照原书和配套代码。
- 原书中前后不一致或排印有误之处，以脚注标明并保留原文表述，例如第 21 章对 `Bidder Tracker` / `Bid Tracker` 的说明、第 27 章对表 27-2 两列错位的说明。
- 常见术语统一为：架构特征、架构量子、架构决策记录（ADR）、适应度函数、限界上下文、架构显著性、风险风暴等。
