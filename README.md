# Books

这里收录我的中文技术读书笔记、译文和可以动手运行的示例。想试一段代码，可以从 [.NET 11 学习示例](CSharpGuide/dotnet11-features/README.md) 选一个命令，再对照源码和讲解。想深入一个问题，可以从下面的主题进入。

## 主题目录

<!-- topics:start -->
### C# 与 .NET

[从一个 `await` 看异步方法如何执行](AsyncInCSharp/docs/Await-Actually-Do-What.md)，或在[并发示例](ConcurrencyInCSharpCookbook/04DataFlow/README.md)里观察一条消息经过数据流的过程。

- [C# 指南](CSharpGuide/docs/index.md)
- [深入理解 C#](CSharpInDepth/Readme.md)
- [C# 异步](AsyncInCSharp/docs/index.md)
- [C# 并发编程实战](ConcurrencyInCSharpCookbook/03ParallerBasic/README.md)
- [Rx.NET 响应式编程](RxNet/docs/README.md)
- [函数式 C#](FunctionalCSharp/README.md)
- [编写高性能 .NET 代码](WHPerformanceDotNet/README.md)
- [.NET 内存管理](NET-Memory-Management-For-BCPS/README.md)
- [.NET 运行时设计](DotNet-Runtime-Book/docs/design/coreclr/botr/intro-to-clr_cn.md)

### 系统、网络与性能

排查机器为什么变慢，可以先学[用 USE 方法看资源](SystemPerformance-Enterprise-Cloud/README.md)。想追一次域名解析，可以从 [DNS 笔记](TCPIP/DNS.md)读起。

- [深入理解计算机系统（CSAPP）](CSAPP/README.md)
- [UNIX 环境高级编程（APUE）](APUE/README.md)
- [UNIX 编程艺术](TheArtOfUnixProgramming/README.md)
- [Linux 工具与诊断](linux/doc/linux-guiding.md)
- [Shell 脚本与调试](ShellScript/how-debug.md)
- [系统性能分析](SystemPerformance-Enterprise-Cloud/README.md)
- [BPF 性能工具](BPF-Perf-Tools/README.md)
- [TCP/IP 与网络协议](TCPIP/README.md)
- [UNIX 网络编程](NetworkProgramming/deamon-process-inetd-superserver.md)
- [curl 使用笔记](curl/README.md)

### 架构、分布式与数据

从[数据分片](DDIA/data-sharding.md)入手，再看[怎样设计键值存储](SystemDesignInterview/Design-KV-Store.md)，可以把分布式系统的概念放回一个具体设计中。

- [架构整洁之道](CleanArchitecture/README.md)
- [软件架构基础（第 2 版）](FundamentalsOfSoftwareArchitecture/README.md)
- [代码整洁之道](CleanCode/README.md)
- [设计模式](DesignPattern/DesignPatternCore/README.md)
- [函数式设计](FunctionalDesign/README.md)
- [遗留系统替换模式](Pattern-Legacy-Displacement/README.md)
- [设计数据密集型应用（DDIA）](DDIA/README.md)
- [分布式系统基础](distsys/README.md)
- [系统设计面试](SystemDesignInterview/Design-KV-Store.md)
- [可伸缩网络架构的并发编程](CurrentProgramming-for-Scalable-WebArchitectures/README.md)
- [Redis 实现与性能](Redis/docs/data-structure.md)
- [PostgreSQL 内部实现](Postgresql-In-Internal/SQL-IN-EXPLAINATION.md)
- [Kubernetes](Kubernetes/README.md)
- [基础设施即代码](IaaC-ManagingServersInCloud/README.md)

### 编程语言与数据结构

想了解对象如何被回收，可以先读[标记与清除](GarbageCollection/mark-sweep-gc.md)。想试试不修改原集合的数据结构，可以从[不可变栈和队列](Fabulous-Adventures-In-Data-Structures/02-Immutable-stacks-and-queues.md)开始。

- [C++ Primer](CPPPrimer/README.md)
- [Java 编程思想](ThinkingInJava/README.md)
- [Effective Java](EffectiveJava/README.md)
- [TypeScript](ts/README.md)
- [编译原理](dragonbook/docs/README.md)
- [垃圾回收算法与实现](GarbageCollection/README.md)
- [数据结构历险记](Fabulous-Adventures-In-Data-Structures/01-Starting-a-fabulous-adventure.md)

### AI 与 Agent

先读[《读懂注意力机制》](AI-LLMs/understanding-attention-zh.md)，了解查询、键和值如何参与计算。再读[《读懂 KV 缓存》](AI-LLMs/understanding-kv-cache-zh.md)，看解码器如何复用之前算出的键和值，以及怎样估算推理所需的内存。

[Agent 评估笔记](AI-LLMs/Agent-Evaluation-Explained.md)讨论怎样判断一个任务是否真正完成。[智能体设计模式](Agentic-Design-Patterns/README.md)按问题组织了解法。想弄明白 ChatGPT 怎么实时操作电脑，可以读[Skydive 与 Computer Use 拆解](AI-LLMs/Skydive-Computer-Use-Explained.md)。

想了解 Agent 如何安排长任务，可以先看[交付前 35 分钟的决策案例](AI-LLMs/Agent-Time-Budget.md)，再运行 [OpenAI Persistent 模式与 C# 实践](AI-LLMs/Persistent-Reasoning-Explained.md)中的示例。

想看清智能体循环内部怎样组织指令、切换行为和回退重做，可以读 [AI 智能体设计模式](Design%20Patterns%20for%20AI%20Agents/README.md)，它把 [aipatterns.io](https://www.aipatterns.io/design-patterns) 的系列文章按 Backlog、Gearbox、Behavior Policy 等模式逐篇译出。

- [大语言模型与 Agent](AI-LLMs/README.md)
- [智能体设计模式](Agentic-Design-Patterns/README.md)
- [AI 智能体设计模式（Design Patterns for AI Agents）](Design%20Patterns%20for%20AI%20Agents/README.md)
- [斯坦福 CS329Z：AI 智能体工程（16 讲）](Stanford-CS329Z-Engineering-AI-Agents/README.md)
- [AI Harness 工程](AI-Harness-Engineering/image-prompt-workflow-analysis.md)
- [Llama 论文笔记](LLAMA/llama2-paper.md)

### 博客与译文

[用 C# 编写 .NET 垃圾回收器](blogs/dotnet-gc-in-csharp.md)可以按篇序阅读。关于 [`Lazy<T>` 初始化失败后能否重试](blogs/2026/lazy-thread-safety-modes-notes.md)，可以先看笔记中的示例，再看[原文中译](blogs/2026/lazy-thread-safety-modes-notes-zh.md)。

- [博客归档](blogs/README.md)
<!-- topics:end -->
<!-- reader-guide:end -->

---

## 本地预览与部署

站点首页与导航共用本页的主题目录。新增专题时，在对应领域加入一条指向实际 Markdown 入口的列表项，新文章放到该专题目录下。站点保留原始文章路径。

本站使用 [MkDocs](https://www.mkdocs.org/) + [Material 主题](https://squidfunk.github.io/mkdocs-material/) 构建，通过 GitHub Actions 自动部署到 GitHub Pages。

### 安装依赖

```bash
python -m pip install "mkdocs<2" mkdocs-material
```

当前 `Material for MkDocs` 还未支持 MkDocs 2，因此这里显式约束到 `MkDocs 1.x`，避免本地和 CI 安装到不兼容版本。

### 本地预览

```bash
mkdocs serve
```

启动后打开终端显示的预览地址。修改本页或专题目录中的原稿后，浏览器会刷新。

构建时，`hooks/prepare_docs.py` 将专题文章、配图和文中链接的本地附件复制到 `_mkdocs_docs/`，也会解析 Windows 检出时保留的 Git 链接占位文件。

### 构建静态文件

```bash
mkdocs build --strict
python scripts/check_homepage.py site
```

构建产物输出到 `site/` 目录。

### 部署到 GitHub Pages

推送到 `master` 分支后，GitHub Actions 工作流（`.github/workflows/pages.yml`）将自动构建并部署到 GitHub Pages，无需手动操作。

面向 `master` 的 PR 会构建站点并检查生成首页的正文链接。并发章节的示例验证见 [C# 并发编程实战](ConcurrencyInCSharpCookbook/03ParallerBasic/README.md)。

修改 Go 设计模式后，在 `DesignPattern/DesignPatternGo` 下运行 `go test -count=1 ./...`。[异步重试](AsyncInCSharp/docs/Await-Actually-Do-What.md)、[异步异常](AsyncInCSharp/docs/Exception-In-AsyncCode.md)和[不可变双端队列](Fabulous-Adventures-In-Data-Structures/03-Immutable-deque.md)的章节内有对应的 .NET 回归命令。涉及这些示例的 PR 也会自动运行检查。

## 署名与许可

Copyright 2019 marsonshine。仓库作者的原创笔记和示例代码采用 [Apache License 2.0](LICENSE)。阅读译文时，可从文章署名和原文链接追溯作者。引用的代码、插图、书籍、论文及其他第三方资料，依各自原作的署名与许可使用。
