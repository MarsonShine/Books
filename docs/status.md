# 当前状态

更新：2026-12-04
Status: idle
Task: none
Next: 等待下一项任务。

## 2026-12-04 Stephen Cleary《Runtime Async》中译

- 新增 [Runtime Async 译文](../blogs/2026/runtime-async.md)，按原文译出 5 个小节和 4 段代码，10 个外链全部保留；代码、`MethodImplOptions.Async`、`AsyncHelpers.Await` 等标识符未改。行文按中文技术读者的习惯重写，去掉逐句直译留下的生硬句式。
- 2026 年“中文译文”目录补入该文（[博客索引](../blogs/README.md)）。`python -m mkdocs build --strict` 通过，`python scripts/check_homepage.py site` 检查了 63 个本地链接和锚点、55 个目标页面；生成的 `site/blogs/2026/runtime-async/index.html` 含 5 个小节和 4 个 C# 代码块，博客索引页已出现该条目。

## 2026-12-01 技术示意图

- 检查了 Git 跟踪的 417 个 Markdown 文件。37 篇文章改用本地 SVG、语义表格或列表，共新增 76 张图，正文引用 77 次。点击图可以打开原尺寸矢量图。原有文章地址保留，图件随静态站点发布。
- 博客专题（`T-DIAGRAM-GC`）在 5 篇文章中加入 22 张 SVG，保留 GC 引用方向、位图及字段偏移。系统专题（`T-DIAGRAM-SYSTEMS`）在 8 篇文章中加入 12 张 SVG 和 7 张表，核对了协议消息先后及 PostgreSQL 查询结果。AI 专题（`T-DIAGRAM-AI`）在 7 篇文章中加入 19 张 SVG，并用表格、步骤、列表或正文替换其余 25 个字符块。
- 向量、浮点数和对象布局图按位宽或字节对齐。概率图沿用原计数或星号刻度。五张样本直方图以浅橙色标出原输出首行缩进丢失后无法唯一还原的峰顶范围。
- `python -m mkdocs build --strict` 和 `python scripts/check_homepage.py site` 通过。检查了新增 SVG 的标题、描述、正文替代文字及生成文件。浏览器验证了异步状态图在桌面和窄屏正文中的缩放。工作区改动按本次仓库约定保留，未提交。

## 2026-11-30 新专题示例回归

- **.NET 对象池**（`T-DOTNET-GCPOOL`）。旧版拒收 16 KiB 缓冲，4 KiB 缓冲租还三轮便从池中消失，重复归还还会让两个租借者拿到同一实例。修复后按运行时类型限制留存的字节数，借出时扣回原记账值，同一次租借的重复归还只计一次。`dotnet run -c Release --project WHPerformanceDotNet/tests/GCPoolChecks` 覆盖复用、归还时重置、恰好 10 MiB、超额和各类型独立计量。示例保留单线程约定及原 .NET Core 3.1 目标，测试运行于 .NET 8。使用说明见[内存分配笔记](../WHPerformanceDotNet/docs/MomeryAllocation.md)。
- **C++ Primer 文本查询**（`T-CPP-TEXTQUERY`）。旧版未命中时错误地用指针构造 `set`，修完后再调用公开的 `print` 仍会因缺少定义而链接失败。C++11 回归通过输入流驱动建索引、查询与打印，验证重复词只计一个命中行、空行与原文行号、未命中，以及销毁索引后结果仍能打印。构建和运行命令见[动态内存章节](../CPPPrimer/docs/dynamic-allocate-memory.md)。
- **Thinking in Java 邮局**（`T-JAVA-POSTOFFICE`）。旧版生成的邮件缺少可读性字段，默认处理第一封信就抛出空指针异常；依次尝试处理器时还会提前打印死信。现在每封信只打印一个终态。`enumerated.PostOfficeChecks` 运行真实入口，核对十封信、五种处理结果、迭代器独立性及耗尽行为。编译与运行命令见[邮局示例](../ThinkingInJava/README.md)。
- **Effective Java 日期区间**。旧版 `getStart().setTime(3000)` 把已构造的 `[1000, 2000]` 区间起点改成了 3000。只修访问器时，构造器仍会接受一对实际已倒序的副本，因为比较时读了外部的结束日期。原生 JDK 回归 `suggests.PeriodChecks` 覆盖两种访问器、传入日期、相等端点和构造时变化的输入。运行命令见 [Effective Java](../EffectiveJava/README.md)。

## 2026-11-30 第 6 章组合枚举与搜索树映射

- FunctionalCSharp 的 `Tree.Map` 原先只替换键值，取负后能枚举到 `-1` 却查不到它。新版保持中序求值，每个源值只映射一次。保序时保留原形状，乱序或碰撞时按目标键的比较规则重建。用 `dotnet run -c Release --project FunctionalCSharp/tests/BstMapChecks` 验证了取负查找、跨类型键去重、原树与恒等映射形状、空树和后续插入。两个模块均已接入示例回归工作流。本机还原使用 `RestoreSources=https://api.nuget.org/v3/index.json`。
- 第 6 章的迭代枚举原先把末位上限写作 `k + 1`，`7 选 2` 回归实得 6 组。改用 `n - 1` 后得到 21 组；`3 选 3` 得到 1 组，`2 选 4` 得到 0 组。迭代与递归实现均已逐项与升序位掩码表示的子集比对，覆盖空组合、不可选范围、顺序和结果快照；计数也验证了超过有符号 64 位的大数。验收命令为 `dotnet run -c Release --project Fabulous-Adventures-In-Data-Structures/tests/Chapter6.CombinationChecks`，第 6 章默认示例仍输出原有的 15 组。

## 2026-11-30 示例回归（T-SAMPLE-REGRESSIONS）

- **Go 设计模式**（`T-GO-PATTERN-TRANSITIONS`）。旧版在 A、B、C 撤销到 A 后写入 D，再重做仍返回 C；商品售价 10 时投入 9 仍能出货；列车离站后队首又被排回队列。三个包的回归分别验证截断历史与撤销边界、付款重试与库存、真实列车回调的先进先出交接。在 `DesignPattern/DesignPatternGo` 运行 `go test -count=1 ./...` 通过，三个包打乱顺序重复三次也通过。对应提交为 `606d121`、`65a9bd1` 和 `9d84e59`。
- **不可变双端队列**（`T-IMMUTABLE-DEQUE`）。旧版默认示例在三元素缓冲区继续推入时抛异常，`[1,2,3].PopLeft()` 得到 `[3,3]`，空队列拼接抛异常。`dotnet run -c Release --project Fabulous-Adventures-In-Data-Structures/tests/Chapter3.DequeChecks` 通过，覆盖 121 组拼接长度、双向扩展至 160 个元素后收缩、不同队列实现及操作前的历史版本。第 3 章默认入口输出 `EFGHIJKLMNOPQRSTUVWXYZ`。提交为 `90e96af`。
- **C# 异步**（`T-ASYNC-EXAMPLES`）。旧版首次下载超时只调用一次却返回成功，对未启动任务的 `WhenAll` 以及等待后台故障报告均超时。`dotnet run -c Release --project AsyncInCSharp/tests/AwaitRetry` 和 `dotnet run -c Release --project AsyncInCSharp/tests/ExceptionObservation` 通过。测试以受控任务验证实际挂起、重试成功与失败、取消令牌、多个故障和后台错误报告，运行期间不访问外部网络。提交为 `a1b2d06` 和 `bd9cd86`。
- 本机验证 .NET 示例时为还原指定了 `RestoreSources=https://api.nuget.org/v3/index.json`。PR 和向 `master` 的推送按路径触发上述测试。站点使用 `python -m mkdocs build --strict` 和 `python scripts/check_homepage.py site` 验收。

## 2026-11-30 阅读入口、示例与发布验收

- 根 README 的六个领域涵盖 44 个专题，生成首页和顶栏均使用这份目录。`python scripts/check_homepage.py site` 检查了 63 个不同的本地链接与锚点，涉及 55 个目标页面。浏览器从首页进入 GC 连载目录，正文按第 1–10 部分排列，其中第 6 部分指向英文原作。博客索引覆盖 39 篇文章，2026 年的 12 篇均注明类型和来源。
- `python -m mkdocs build --strict` 通过，零警告，日志只有一次文档准备。与 `f978cd2` 的 HTML 及搜索索引比对，所有原有读者文章路由均保留，新增 GC 系列目录，移除三页维护记录。生成文件从 2,760 个减至 1,473 个。抽查了示例源码、解决方案、启动配置、SVG、PDF 及其大小写路径。
- `python -m unittest discover -s tests -p test_prepare_docs.py -v` 的四项测试在 Windows 和 Debian 均通过。覆盖 Git 占位文件与符号链接、附件筛选、外部目录保护、编辑原稿、增加和删除文章、更新首页目录以及预览空闲时停止重建。
- `python ConcurrencyInCSharpCookbook/check_examples.py` 验证了 13 段文档代码与源码一致，两个默认入口在时限内退出，14 行输出符合预期。两个项目保留 .NET Core 2.1 目标，在 2.1.30 和 .NET 11 运行时验证。错误类型名、错误输出及阻塞等待的临时反例均被检查拦住。CSharpGuide 父解决方案 Release 构建与独立 .NET 11 控制台的 `all` 示例亦通过。
- 面向 `master` 的 PR 运行站点验证，涉及并发章节的改动还会运行示例检查。Pages 部署权限仅授予部署作业。根许可证与 Apache 2.0 官方文本逐字节相同，README 单列作者署名与第三方资料来源说明。仓库托管基线及其恢复说明已同步至 v2。

## 2026-11-30 Pages 与 CSharpGuide 验收

- 解析 Pages 工作流，确认 `push.branches` 为 `[master]`，与远端默认分支一致，并保留 `workflow_dispatch`。
- `python -m mkdocs build` 通过。生成首页的 18 个正文链接均有落地页，修复的 C#、Linux、Java 入口均显示对应文章。构建有 67 条警告，均未涉及首页或这三个目标。
- `dotnet build CSharpGuide/CSharpGuide.sln -c Release` 通过，0 个错误。用 `dotnet msbuild CSharpGuide/CSharpGuide.csproj -getItem:Compile` 核对了父工程所属的 54 个源码文件，28 个独立子工程的源码均已排除。父控制台运行输出 `42`、`0` 和 `是否第一个周五:True`。
- .NET 11 控制台 Release 构建通过，`dotnet run --project CSharpGuide/dotnet11-features -c Release --no-build -- all` 在可写的临时目录中运行并正常退出。

## 结果

- [C# 15 实战文档](../CSharpGuide/dotnet11-features/docs/csharp15/index.md) 新增六页：总览、联合类型、封闭层次、标签跳转、集合表达式参数、升级迁移。素材取自 `knowledge_graph`（`d3605c7`、`0501785`、`deb81df`）与 `MS.Microservice`（`6e8f637`、`cee8881`、`9466209`、`469a76a`）的实际改动，逐条说明语法、编译器行为与取舍。
- 文档已接入 [C# 指南索引](../CSharpGuide/docs/index.md) 与 mkdocs 导航；[C# 15 语言示例页](../CSharpGuide/dotnet11-features/docs/csharp15.md) 增加与实战文档的互链。
- [2026 年博客索引](../blogs/README.md)收录 `Lazy<T>`、字符串插值的独立笔记及对应译文，以及固定缓冲区译文。[C# 指南索引](../CSharpGuide/docs/index.md)收录 `InlineArray` 指南，指南与固定缓冲区译文互相链接。内容、索引和配图已按三个主题提交。
- [C# 内联数组指南的内存布局图](../CSharpGuide/docs/asserts/fixed-buffer-vs-inline-array.svg) 对照了普通数组、固定缓冲区和 `InlineArray`，标明独立的堆数组对象、内嵌的 280 字节以及 `_element0` 对应的槽位。
- [C# 用 `InlineArray` 替代 `fixed` 缓冲区](../CSharpGuide/docs/inline-array.md) 已加入 C# 指南索引，并与[固定缓冲区博文](../blogs/2026/the-hidden-trap-of-fixed-buffers-in-csharp-zh.md) 双向链接。新文说明单个声明字段与 70 个实际元素的关系，以及索引、Span 和默认初始化的差异。
- [C# `Lazy<T>` 的三种线程安全模式与异常缓存](../blogs/2026/lazy-thread-safety-modes-notes.md) 已重写。先用查找表演示默认写法、复用和服务字段，再解释选型、异常缓存和失败后重试。
- [C# 字符串插值中的 `InvariantCulture` 与自定义处理器](../blogs/2026/invariant-culture-string-interpolation-notes.md) 已调整顺序。现代 .NET、旧框架和单个数值的常用写法放在文首，跨目标处理器放在后面。两篇均标明 Andrew Lock 与原文链接，并已列入 [2026 年博客索引](../blogs/README.md)。

## 验证

- 用 SDK `11.0.100` 的 `csc` 直接编译验证四个特性的关键代码（`net11.0` + C# 15），复现 `CS8509`、`CS8510`、`CS8121`、`CS9354`、`CS9381`、`CS9394`，并运行得到 union 默认值、封闭层次穷举 `switch`、标签 `continue` 的迭代次数与 `with(...)` 的容量/去重结果。
- `python -m mkdocs build --site-dir <临时目录>` 通过。新页面没有链接或锚点警告，六个生成页面与迁移页的 `#not-adopted` 锚点已核对。
- 在 `8304741` 的 Git 归档快照上运行 `python -m mkdocs build --site-dir <临时目录>` 成功。核对了 10 处生成页面链接、两个译文子入口和 13 张本地图片。52 条构建警告均未来自本次内容和索引页面。
- SVG 已渲染为 660 和 380 像素宽预览并检查排版。`python -m mkdocs build --site-dir <临时目录>` 通过，并确认生成文章的图片路径、SVG 内容和替代文字。构建的 61 条警告均未来自该文章或 SVG。
- 用 `dotnet run -c Release --no-restore` 在 .NET 10 x64 上验证同一堆对象里的三种字段。1 万次 `new uint[70]` 共分配 3,040,000 字节，两种内联字段各赋默认值 1 万次均增加 0 字节托管分配。
- 从新文提取的示例在 C# 12 的 `net8.0` 和 `net10.0` 项目中通过 `dotnet run --project <临时项目> -c Release --no-restore`，均输出 `280`、`0`、`42`、`0`。另行验证了两种字段布局的缓冲区均为 280 字节、外层构造函数的默认清零、只读 Span、值复制、动态越界异常和常量越界诊断 `CS9166`。
- `python -m mkdocs build --site-dir <临时目录>` 通过。检查了指南索引到新文、原博文到新文、新文到原博文的源链接和三处生成 HTML 正文链接。构建的 58 条警告均未涉及这三个页面。
- 两篇笔记的全部 C# 代码块均从 Markdown 提取后执行。`dotnet run --project <临时项目> -c Release --no-restore` 在 `net10.0` 上验证了顺序读取示例在三种模式下均只构建一次，以及 `LazyInitializer` 第一次失败、第二次成功。在 `net6.0` 上核对了插值输出和 `de-DE` 下已经格式化的文本。跨目标处理器在 `net6.0`、`net10.0` 和 `net48` 上都输出 `samples=  08 mean=1.25`，`net48` 版用 `dotnet build -c Release --no-restore` 构建后直接运行。
- 索引的全部本地链接均存在，两篇笔记的索引文字与一级标题一致。初版另行验证了无参构造函数失败后的重试、缓存异常的对象同一性和 `PublicationOnly` 并发发布后的两种结果。
- `git diff --check` 和 `python "$HOME/.agents/harness/harness.py" check` 通过，后者提示托管基线版本较旧。

## 2026-11-18 结果

- 仓库首页、站点首页和 C# 指南已加入 .NET 11 学习示例入口。专题索引补充了 CBOR 与管道的阅读内容（`b02053c`）。
- 根据 `b88612d` 同步了五项目解决方案、控制台单项目构建命令以及 Web 启动配置和实际监听地址。

## 2026-11-18 验证

- `python -m mkdocs build` 成功。验证了首页、C# 指南及专题 13 页，共 15 个本地路由均返回 HTTP 200。专题正文的 28 个本地链接目标均存在。其他页面有 52 条构建警告。
- 在 `CSharpGuide/dotnet11-features` 下，`dotnet sln dotnet11-features.slnx list` 列出 5 个项目，`dotnet build dotnet11-features.slnx -c Release` 输出 0 个警告、0 个错误。
- 控制台项目 Release 构建和 `dotnet run -c Release --no-build -- all` 成功。按运行时文档强制重建，传统编译和恢复默认设置后分别观察到 `AsyncStateMachineAttribute` 为 `True` 和 `False`。
- `dotnet run --project web -c Release --launch-profile web` 以 Development 环境启动，`GET http://127.0.0.1:5087/health` 返回 HTTP 200 和 `{"status":"healthy"}`。
- `git diff --check` 与 `python "$HOME/.agents/harness/harness.py" check` 均以退出码 0 结束。
