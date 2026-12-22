# 博客与译文

[用 C# 编写 .NET 垃圾回收器](dotnet-gc-in-csharp.md)按第 1–10 部分串起 2025 和 2026 年的连载。

## 2026

### 解读与阅读笔记

- [读懂 .NET 11 性能改进：从 JIT 到异步、集合与网络](2026/performance-improvements-in-net-11.md)
- [C# 字符串插值中的 `InvariantCulture` 与自定义处理器](2026/invariant-culture-string-interpolation-notes.md)
    - [Andrew Lock 原文中译：用 `[InterpolatedStringHandler]` 实现固定区域性的字符串插值](2026/invariant-culture-string-interpolation-notes-zh.md)
- [C# `Lazy<T>` 的三种线程安全模式与异常缓存](2026/lazy-thread-safety-modes-notes.md)
    - [Andrew Lock 原文中译：理解 `Lazy<T>` 的线程安全模式](2026/lazy-thread-safety-modes-notes-zh.md)

### 中文译文

- [如何用斯坦福的方法构建 AI 智能体（Avid 图卡，薛猫汉化）](2026/how-to-build-ai-agents-stanford-zh.md)
- [系统设计模式：事务性发件箱（Anurag 原文中译）](2026/transactional-outbox-zh.md)
    - [英文原文](https://x.com/i/article/2131720490444349440)
- [拿不准的时候，怎么把决定做得更好（charu 图卡，中文译文）](2026/better-decisions-when-unsure-zh.md)
    - [英文图卡原帖](https://x.com/charureadss/status/2133196962732351905)
- [如何用 AI 把任何技能学快 10 倍：一份基于研究的实操指南（Hasan Toor 图卡，中文译文）](2026/ai-learn-any-skill-10x-zh.md)
    - [英文图卡原帖](https://x.com/hasantoxr/status/2133157908733125089)
- [如何用第一性原理思维解决任何问题（BookNote 图卡，Tz 中文版）](2026/first-principles-thinking-zh.md)
- [解锁 GPT-6.3 Astra：如何让每一条提示词都获得专家级输出（完整教程）（Ricker）](2026/gpt-63-astra-unlocked-zh.md)
- [为什么你的多智能体系统会输给单个智能体？（Erwin）](2026/why-your-multi-agent-system-loses-to-a-single-agent-zh.md)
- [Harness、循环、图：每一层修复了什么，又破坏了什么（m4lka）](2026/harness-loops-graphs-what-each-layer-fixes-zh.md)
- [Harness、循环与图：如何构建真正能完成任务的 AI 智能体（Mori）](2026/harness-loop-and-graph-zh.md)
- [给智能体 harness 松绑（Lance Martin，Anthropic）](2026/unhobbling-agent-harnesses-zh.md)
- [Runtime Async：编译器不再生成状态机（Stephen Cleary 原文中译）](2026/runtime-async.md)
- [C# 固定缓冲区的隐藏陷阱（Kevin Gosse 原文中译）](2026/the-hidden-trap-of-fixed-buffers-in-csharp-zh.md)
- [好的写作，跟有没有 agent 无关（Addy Osmani）](2026/good-writing-with-or-without-an-agent-zh.md)
- [用反射和动态方法消除 `IEnumerable` 上 `foreach` 的分配](2026/making-foreach-on-an-ienumerable-allocation-free-using-reflection-and-dynamic-methods.md)（Andrew Lock）
- [在 .NET Framework 中用 `ReadOnlySpan<T>` 消除 `byte[]` 分配](2026/removingbyte-array-allocations-in-dotnet-framework-using-readonlyspan-t.md)（Andrew Lock）
- 用 C# 编写 .NET 垃圾回收器（Kevin Gosse）
    - [第 7 部分：标记句柄](2026/Writing%20a%20.NET%20Garbage%20Collector%20in%20C%23%E2%80%8A%20-%20Part%207%20Marking%20handles.md)
    - [第 8 部分：内部指针](2026/Writing%20a%20.NET%20Garbage%20Collector%20in%20C%23%E2%80%8A%20-%20Part%208%20Interior%20pointers.md)
    - [第 9 部分：冻结段与新的分配策略](2026/Writing%20a%20.NET%20Garbage%20Collector%20in%20C%23%E2%80%8A%20-%20Part%209%20Frozen%20segments%20and%20new%20allocation%20strategy.md)
    - [第 10 部分：终结器](2026/Writing%20a%20.NET%20Garbage%20Collector%20in%20C%23%20-%20Part%2010%20Finalizers.md)

## 2025

- [.NET 10 性能改进：JIT 与去抽象化](2025/performance-improvements-in-net-10.md)
- 用 C# 编写 .NET 垃圾回收器（Kevin Gosse）
    - [第 1 部分：项目搭建与加载自定义 GC](2025/writing-a-net-gc-in-c-part-1.md)
    - [第 2 部分：实现最小 GC](2025/writing-a-net-gc-in-c-part-2.md)
    - [第 3 部分：使用 DAC 检查托管对象](2025/writing-a-net-gc-in-c-part-3.md)
    - [第 4 部分：遍历托管堆](2025/writing-a-net-gc-in-c-part-4.md)
    - [第 5 部分：解析 GCDesc，找出对象引用](2025/writing-a-net-gc-in-c-part-5.md)

## 2024

- [使用异步 I/O 提升应用程序性能](2024/Boost-application-performance-using-asynchronous-IO.md)
- [用 C# 构建高性能 TCP 服务器](2024/Building-High-Performance-TCP-Server-in-C%23.md)
- [Go 内存模型](2024/go-memory-model.md)
- [硬件内存模型](2024/hardware-memory-models.md)
- [System.IO.Pipelines：.NET中的高性能IO](2024/high-performance-io-in-dotnet.md)
- [实现 Blocked Floyd-Warshall 用于解决所有对最短路径问题 C# 实现](2024/implementing-blocked-floyd-warshall-algorithm-for-solving-all-pairs-shortest-path-problem-in-c.md)
- [无锁数据结构](2024/Lock-Free-Data-Structures.md)
- [分布式编程的逻辑与网格](2024/Logic-and-Lattices-for-Distributed-Programming.md)
- [Merkle 树](2024/merkle-tree.md)
- [编程语言内存模型](2024/programming-language-memory-models.md)
- [Reactor 设计与实现：一个用于事件复用的面向对象框架（第二部分）](2024/Reactor-Pattern.md)
- [了解 Reactor 模式：基于线程和事件驱动](2024/understanding-reactor-pattern-thread-based-and-event-driven.md)

## 2023

- [ConfigureAwait in .NET8](2023/configureawait-in-net-8.md)
- [内存分配](2023/memory-allocation.md)

## 2022

- [容器时代的名词解释](2022/docker-kubernetes-terminology-explain.md)
- [.NET API 接口数据传输加密最佳实践](2022/10/http-transport-security-bestpractice.md)
- [Stackful和Stackless协程的可恢复函数](2022/stackful-coroutines-and-stackless-resumable-functions.md)
- [无栈协程与有栈协程](2022/stackless-vs-stackfull-coroutines.md)
- [老项目的倔强——性能优化篇](2022/老项目的倔强——性能优化篇.md)

## 2021

- [并发解决方案模型——Actor 模型](2021/actor-model.md)
- [循环对齐](2021/loop-alignment.md)

