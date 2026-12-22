# 当前状态

更新：2026-12-22
Status: idle
Task: none
Next: 无。

2026-12-22 对照英文原文和示例代码，润色 [Behavior Policy](../Design%20Patterns%20for%20AI%20Agents/behavior-policy.zh.md) 及其后的 Gearbox、LLM Gateway 和 Loop Checkpoints 三篇译文（T-AI-PATTERNS-PROSE）。结合文件修改示例说明策略如何选择动作、命令如何接收参数，以及运行框架何时重新读取文件。

`mkdocs build --strict` 和首页检查通过。四篇译文的 19 个代码块（含注释）和链接目标均保持不变。核对生成页面中的标题、列表、5 张表格、9 张图片、本地链接与 70 个锚点链接，均通过。

2026-12-22 修复[软件架构基础](../FundamentalsOfSoftwareArchitecture/README.md)的公式、列表、代码块和资源链接，以及 [AI 智能体设计模式](../Design%20Patterns%20for%20AI%20Agents/README.md)的入口、目录和 Gearbox 断链（T-BOOKS-PAGES-LINKS）。[Pages 构建失败](https://github.com/MarsonShine/Books/actions/runs/50960933688)源于 CS329Z 链到未发布的根 README，改为返回上级目录并实测到达 `/Books/`。

在 `41bd107` 的站点源文件上仅叠加本次 7 份公开文档，使用与该次 Actions 相同的依赖版本。4 项站点测试、`mkdocs build --strict` 和 `python scripts/check_homepage.py site` 均通过（71 个本地链接和锚点、63 个目标页面）。对照 GitHub 风格 Markdown 和站点 HTML，核对两个专题的 34 页、45 条本地文章链接、566 个页内链接和 254 张图片。推送后的构建与部署记录见 [Pages 工作流](https://github.com/MarsonShine/Books/actions/workflows/pages.yml)。

2026-12-21 新增 [Stanford CS329Z 第 15 讲：How Coding Agents Work: SWE-agent & Claude Code](../Stanford-CS329Z-Engineering-AI-Agents/L15-How-Coding-Agents-Work.essence.md)（T-CS329Z-L15）。186 段、16 节，覆盖 ReAct 到终端智能体、程序合成谱系、HumanEval 与 pass@k、InterCode 交互、SWE-bench 与 SWE-agent 接口设计、工作流与自主路线、mini/Live SWE-agent、评估谱系与未来

2026-12-21 新增 [Stanford CS329Z 第 14 讲：AI Agent Safety: Prompt Injection & Guardrails](../Stanford-CS329Z-Engineering-AI-Agents/L14-AI-Agent-Safety.essence.md)（T-CS329Z-L14）。160 段、14 节，覆盖事故四类（奖励黑客、错误行动、错误上下文、错误报告）、提示注入与投毒、滥用失配与多智能体共谋、防御与动作选择器/计划执行/双 LLM 设计模式

2026-12-21 新增 [Stanford CS329Z 第 13 讲：LLM-as-a-Judge: How to Grade AI Agents](../Stanford-CS329Z-Engineering-AI-Agents/L13-LLM-as-a-Judge.essence.md)（T-CS329Z-L13）。174 段、14 节，覆盖验证质量、单元测试/人类/LLM 三类评分器、G-Eval 与 GPTScore、奖励模型与 RLHF、Chatbot Arena 与 Prometheus、智能体裁判、位置与长度偏见、pass@k 与 pass^k

2026-12-21 新增 [Stanford CS329Z 第 12 讲：How to Evaluate AI Agents: Benchmark Design](../Stanford-CS329Z-Engineering-AI-Agents/L12-How-to-Evaluate-AI-Agents.essence.md)（T-CS329Z-L12）。188 段、14 节，覆盖考试/聊天/安全基准、benchmaxing、任务表述与评估协议、文字游戏到 τ-bench/OSWorld/Code Clash 案例、好基准的七个性质

2026-12-21 新增 [Stanford CS329Z 第 11 讲：Better Data for AI Agents: Data Selection & Quality](../Stanford-CS329Z-Engineering-AI-Agents/L11-Better-Data-for-AI-Agents.essence.md)（T-CS329Z-L11）。156 段、14 节，覆盖有效任务与 SWE-bench Verified、APIGen 与 CodeMidas 自动过滤、可学习任务与自演化课程、SWE-prime 动作屏蔽、失败轨迹学习、更多 vs. 更好数据

2026-12-21 新增 [Stanford CS329Z 第 10 讲：What Data Do AI Agents Need?](../Stanford-CS329Z-Engineering-AI-Agents/L10-What-Data-Do-AI-Agents-Need.essence.md)（T-CS329Z-L10）。188 段、13 节，覆盖轨迹/环境/验证、五种数据来源（人类演示、网络挖掘、LLM 合成、SWE-smith、模拟用户）与奖励黑客陷阱

2026-12-21 新增 [Stanford CS329Z 第 9 讲：Optimizing AI Agents: Prompts vs. Weights (GEPA, GRPO)](../Stanford-CS329Z-Engineering-AI-Agents/L09-Optimizing-AI-Agents-Prompts-vs-Weights.essence.md)（T-CS329Z-L09）。210 段、16 节，覆盖 few-shot/反思式优化、GEPA、SFT、RL 与 GRPO、on-policy 蒸馏及策略选择

2026-12-21 新增 [Stanford CS329Z 第 8 讲：Multi-Agent Systems: When More Agents Help or Hurt](../Stanford-CS329Z-Engineering-AI-Agents/L08-Multi-Agent-Systems.essence.md)（T-CS329Z-L08）。194 段、16 节，覆盖单/多智能体对比、四种编排架构、通信与 A2A、协调基础设施与失败模式

2026-12-21 新增 [Stanford CS329Z 第 7 讲：How AI Agent Memory Works: MemGPT & Memory Types](../Stanford-CS329Z-Engineering-AI-Agents/L07-How-AI-Agent-Memory-Works.essence.md)（T-CS329Z-L07）。203 段、16 节，覆盖记忆类型、存储后端（文件系统/数据库/知识图谱）、四种架构模式（Voyager、MemGPT、Generative Agents、睡眠时间计算）、评估基准与开放挑战

2026-12-21 新增 [Stanford CS329Z 第 6 讲：AI Agent Design Patterns: ReAct, CodeAct & More](../Stanford-CS329Z-Engineering-AI-Agents/L06-AI-Agent-Design-Patterns.essence.md)（T-CS329Z-L06）。192 段、14 节，覆盖工作流五种模式、STORM、Archon、ReAct、反思与 CRITIC、CodeAct、ReWOO/LLMCompiler、上下文管理与 Pi harness 案例。

2026-12-21 新增 [Stanford CS329Z 第 5 讲：DSPy vs. LangGraph: AI Agent Frameworks Explained](../Stanford-CS329Z-Engineering-AI-Agents/L05-DSPy-vs-LangGraph.essence.md)（T-CS329Z-L05）。209 段、15 节，覆盖框架版图、DSPy 签名/模块/优化器、LangGraph 状态图与条件边、开源 harness、Temporal 编排、可观测性与最佳实践。

2026-12-21 新增 [Stanford CS329Z 第 4 讲：How AI Agents Use Tools: Function Calling & MCP](../Stanford-CS329Z-Engineering-AI-Agents/L04-How-AI-Agents-Use-Tools.essence.md)（T-CS329Z-L04）。167 段、15 节，覆盖 RAG 失败模式与位置偏差、引用幻觉、工具定义、Toolformer、ToolkenGPT、ToolLLM、Gorilla、REST/函数调用/MCP 与工具调用评估。

2026-12-21 新增 [Stanford CS329Z 第 3 讲：RAG Explained: From BM25 to Agentic RAG](../Stanford-CS329Z-Engineering-AI-Agents/L03-RAG-Explained.essence.md)（T-CS329Z-L03）。158 段、14 节，覆盖 RAG 动机、检索器—阅读器到 RAG 流程、索引与分块、上下文检索与后分块、RAPTOR/GraphRAG、HNSW、BM25 与 DPR、检索指标、ColBERT、智能体式 RAG 与失败模式。

2026-12-21 新增 [Stanford CS329Z 第 2 讲：LLMs for Agent Builders: Context Engineering](../Stanford-CS329Z-Engineering-AI-Agents/L02-LLMs-for-Agent-Builders-Context-Engineering.essence.md)（T-CS329Z-L02）。193 段、14 节，覆盖语言模型概率与采样、Transformer 与线性注意力、预训练/中期训练/后训练、推理预填充解码与 KV 缓存、测试时扩展、结构化输出、上下文工程与递归语言模型。

2026-12-21 新增 [Stanford CS329Z 第 1 讲：What Are AI Agents?](../Stanford-CS329Z-Engineering-AI-Agents/L01-What-Are-AI-Agents.essence.md)（T-CS329Z-L01）。140 段、14 节；中文约 1.35 万字，时间戳逐段对应。

2026-12-21 新增 [Stanford CS329Z 第 16 讲：Proactive AI Agents](../Stanford-CS329Z-Engineering-AI-Agents/L16-Proactive-AI-Agents.essence.md) 三份文档与课程索引（T-CS329Z-L16）。完成 129 段英文原文、中文译文与 19 节精华版，时间戳逐段对应；`mkdocs build --strict`、首页检查（69 个链接、61 个目标页面）与课程索引页通过。

2026-12-21 新增[注意力机制](../AI-LLMs/attention-explained.md)与 [KV 缓存](../AI-LLMs/kv-cache-explained.md)两篇拓展阅读（T-AI-HANDBOOK-GUIDES）。三段 C# 示例输出与手算结果一致。严格构建与首页检查通过，已核对专题入口、手册与拓展双向链接、页码锚点和配图。

2026-12-21 [《读懂 AI》系列手册](../AI-LLMs/README.md)（T-AI-HANDBOOK-INDEX）。《读懂注意力机制》和《读懂 KV 缓存》归入 AI-LLMs，首页与专题按册次排列。仓库保留中文 Markdown、配图与英文原版 PDF。两册译文可以互相跳转。

2026-12-21 [读懂 KV 缓存](../AI-LLMs/understanding-kv-cache-zh.md)（T-KV-CACHE-CARDS）。按 33 页 PDF 补齐中英文稿并校对两轮。30 节、20 张表、16 幅插图、13 条参考文献和算例已核对。严格构建、首页、双语页面与离线包检查通过。

2026-12-18 修复 [CBOR 示例](../CSharpGuide/dotnet11-features/docs/cbor.md) 的 CVE-2026-128145（T-CBOR-SECURITY）。System.Formats.Cbor 升至 11.0.1。Debug 和 Release 均读出 10、20 并结束。项目直接和传递依赖审计、全站严格构建和页面版本核对通过。

2026-12-18 [Agent 时间管理案例](../AI-LLMs/Agent-Time-Budget.md)（T-AGENT-TIME-BUDGET）。补全原题并单列推演假设。时间计算、首页与专题入口、生成页五张表和锚点通过。已将三篇译文的缺失转写稿链接改为作者原文入口，同步首页和 AI 专题索引。全站严格构建通过，已核对三篇译文的出处及 24 张配图。

2026-12-18 [如何用斯坦福的方法构建 AI 智能体](../blogs/2026/how-to-build-ai-agents-stanford-zh.md)（T-STANFORD-AGENTS）。按英文原文迁移并润色汉化版 14 页图卡，新增文章、配图和博客索引。24 节、15 条规则、14 张图卡链接检查通过，`mkdocs build` 与首页检查通过；`mkdocs build --strict` 仍因既有 3 篇英文原文缺失报 6 个断链警告。

2026-12-18 [自适应调度](../AI-LLMs/Persistent-Reasoning-Explained.md)（T-ADAPTIVE-HARNESS）。.NET 编译、策略自测、附件运行、恢复和本地 HTTP 延迟对照通过。未连接真实模型。沿用上轮隔离基线，严格构建通过。当前工作区三篇博客英文原文缺失，六处断链导致严格构建失败。

2026-12-18 [普通模型的 .NET Harness](../AI-LLMs/Persistent-Reasoning-Explained.md)（T-PERSISTENT-HARNESS）。编译、站点下载运行、超时与恢复通过。本地 HTTP 模拟验证反馈、错误及重试上限，未调用真实模型。沿用前述隔离基线，严格构建通过。当前工作区严格构建因两篇博客英文原文缺失出现 4 处断链（transactional-outbox、better-decisions-when-unsure）。

2026-12-18 完成 [Persistent 模式与自研 Agent](../AI-LLMs/Persistent-Reasoning-Explained.md)（T-PERSISTENT-REASONING）。

- 离线三响应演示、120 种排程枚举、超时、调用错配、未授权工具、托管时钟和交付版本检查通过。未调用付费 API。
- 已预览站点 SVG，核对首页、专题、正文锚点和附件。工作区严格构建 FAIL，博客的两个链接指向缺失的 transactional-outbox.md。隔离的 Git 基线另缺 ai-learn-any-skill-10x.md，加入本地已有的该原文和本篇改动后，mkdocs build --strict 通过。

2026-12-16 [项目指令](../AGENTS.md)和 Copilot 入口已同步 Harness v4。翻译和审校时保留原文中的提示词及命令。已核对 Codex 实际输入与 Copilot 指令来源，未改文章或站点。

2026-12-14 保留[本地翻译入口](../.github/skills/translate-tech-en-zh/SKILL.md)和独立审校 Agent。隔离用户目录下 Copilot 离线发现翻译技能，已核对代码及注释原文约束。

2026-12-14 更新项目指令和翻译入口。B01–B10 覆盖代码保留、缺失原文、审校与站点验收方案。配对回答和限制见 ai-skills 仓库 `workspaces/astra-63/README.md`。本轮未改业务代码、示例或文章。

## 2026-12-09 Books.Choice 编辑性能

- 检查期间 VS 打开的是 `MySourceGenerator/ChoiceSyntax.cs`。解决方案中只有消费项目 `SourceGeneratorGuide` 把这份 DLL 注册为分析器。14:23 起连续三段约 4 秒采样中，VS 窗口均有响应，进程占整机 CPU 约 0–2.3%，同期系统可用物理内存约 39 GiB。未捕获卡顿当时的调用栈。
- 用 VS 随附的 Roslyn 5.13 对照无扩展、旧版、新版。普通字符串的闭引号、行注释和块注释里的示例引号，新版组件的触发判断均从 true 变为 false。宿主在三组中都会检查这些位置并返回 0 项。性别属性的开引号、首字母和手动列出成员三种操作，无扩展时 0 项，旧版和新版均为 3 项。
- 在 .NET 11.0.1、Roslyn 5.12 中单线程交错运行旧版、新版、空操作回调与无回调对照，各预热 2 轮后取 9 轮中位数。对两个标注目标做 256 次传参和 256 次赋值，两次独立测量的诊断回调耗时分别由 0.839 降至 0.344 ms、由 1.184 降至 0.307 ms；整轮分析均少分配约 292 KiB。未标注的 512 处和实际示例文件分别少分配约 40 KiB、4 KiB，这两组耗时差异落在测量波动内。上述时间仅计分析器回调。
- `dotnet test CSharpGuide/SourceGeneratorDemo/SourceGeneratorTests` 的 Debug、Release 各 8 项通过。`dotnet pack CSharpGuide/SourceGeneratorDemo/MySourceGenerator -c ChoiceTools` 产出 1.0.1，只含一份分析器 DLL。`python -X utf8 -m mkdocs build --strict --quiet` 退出 0。[业务项目接入](../CSharpGuide/docs/string-syntax.md#在自己的业务项目里接入)

## 2026-12-09 Visual Studio 选值与业务项目接入

- 在独立的 VS 18.13 窗口中把光标放在 `Gender = ""` 的两个引号中间。用菜单“编辑 → IntelliSense → 列出成员”以及 `Ctrl+J` 均显示 `female`、`male`、`unknown`，单独按 `Ctrl+Space` 没有列表，临时插桩也没有收到新的补全请求。具体按键映射或拦截原因未确定。灯泡中的“显示修复方案”能列出三个替换项，在临时文件中选择 `female` 后已核对保存的源码。教程和示例注释采用实测的 `Ctrl+J`。[编辑指南](../CSharpGuide/docs/string-syntax.md)
- 原有诊断现配有 `ChoiceCodeFixProvider`。Debug、Release 均运行了 `dotnet test CSharpGuide/SourceGeneratorDemo/SourceGeneratorDemo.sln`，各 7 项通过，覆盖空字符串、错拼、保留注释和转义、常量引用。
- `dotnet pack CSharpGuide/SourceGeneratorDemo/MySourceGenerator/MySourceGenerator.csproj -c ChoiceTools` 产出 `Books.StringSyntax.Choice.1.0.0.nupkg`，只携带一份分析器 DLL，未声明运行时依赖。从教程提取 NuGet.Config、PackageReference 和 Program.cs，在全新缓存中以相对本地源还原并运行，输出 `female`，将值清空后以 `-warnaserror:BOOKS001` 构建只报告预期错误。业务输出中的 DLL 仅有 Business.dll。已从实际安装的包运行 5 项补全与修复用例。

## 2026-12-09 自定义字符串选值补全

- 原来的 `Books.Choice` 只会对拼写错误报告 `BOOKS001`。现有分析器项目加入补全提供器，与诊断共用特性中的可选值。教程演示 `ReadField("")` 的书目字段和 `new ReaderProfile { Gender = "" }` 的性别代码。[编辑步骤与排查方法](../CSharpGuide/docs/string-syntax.md)
- 使用项目实际生成的 DLL 和示例源码，在临时进程中分别以 SDK 的 Roslyn 5.12、Visual Studio 18.13 随附的 Roslyn 5.13 从项目分析器引用加载补全。书目返回 2 项，性别返回 3 项。已核对键入引号、输入首字母、手动触发、在错拼词中间替换及普通字符串对照。未操作 Visual Studio 窗口。
- `dotnet test CSharpGuide/SourceGeneratorDemo/SourceGeneratorDemo.sln -c Release` 的 3 项测试通过，覆盖命名参数、属性赋值、合法和非法常量、接受含引号及反斜杠的候选。`dotnet build` 在 Debug 和 Release 均通过，完整构建仍有原有的打包与可空性警告。临时项目副本将 `titel` 和 `femlae` 一起传入，`-warnaserror:BOOKS001` 准确报告两个位置，恢复合法值后构建通过。
- `dotnet run --project CSharpGuide/SourceGeneratorDemo/SourceGeneratorGuide -c Release -- string-syntax` 输出 `资料 JSON = {"gender":"female"}`，默认生成器入口运行正常。`python -X utf8 -m mkdocs build --strict` 通过，教程的 6 个本地附件与源码逐字节相同。

## 2026-12-09 StringSyntax 学习板块

- 现有 `SourceGeneratorDemo` 的控制台和测试项目升级至 .NET 11、C# 15，分析器保留 `netstandard2.0` 以便 IDE 宿主加载。教程覆盖 15 个内置标识、包装 API 和自定义 `Books.Choice` 诊断。[学习指南](../CSharpGuide/docs/string-syntax.md)
- 用 SDK 11.0.101 运行 `dotnet build CSharpGuide/SourceGeneratorDemo/SourceGeneratorDemo.sln -c Release` 及同一解决方案的 `dotnet test -c Release` 通过，2 项测试通过。还原使用 `RestoreSources=https://api.nuget.org/v3/index.json`。完整重建仍可看到原有打包及可空性警告。
- `dotnet run --project CSharpGuide/SourceGeneratorDemo/SourceGeneratorGuide -c Release --no-build -- string-syntax` 的 20 行输出逐行吻合，无参数运行保留原来的 4 行输出。在临时副本中把 `ReadField("title")` 改为 `ReadField("titel")`，以 `-warnaserror:BOOKS001` 构建，只有预期的实参被报错。
- 在实际示例源码上用 Roslyn 5.12 的 C# 语言服务核对分类、补全和诊断。BCL 正则、字段、自定义方法均返回 62 个正则候选，日期格式调用和属性初始化返回 59 个日期候选。错误输入分别触发 `RE0001`、`JSON001`、`BOOKS001`。Visual Studio 的实际窗口效果留待更新后观察。
- `python -X utf8 -m mkdocs build --strict` 通过，已核对生成的 C# 指南入口与教程中的 4 个本地附件。`python -X utf8 scripts/check_homepage.py site` 检查了 63 个本地链接与锚点、55 个目标页面。

## 2026-12-04 GitHub Pages 恢复发布

- Pages 的发布源设为 `master` 根目录，GitHub 默认的分支部署和仓库内的 MkDocs 工作流同时运行，公开首页返回 HTTP 404。将 Pages 发布源切换为 GitHub Actions 后，手动运行 `master` 上提交 `9f12339` 的 `pages.yml`，构建和部署均成功。[部署记录](https://github.com/MarsonShine/Books/actions/runs/47300296431)
- `python -X utf8 -m unittest discover -s tests -p test_prepare_docs.py -v` 的 4 项测试通过，`python -X utf8 -m mkdocs build --strict` 通过，`python -X utf8 scripts/check_homepage.py site` 检查了 63 个链接和锚点、55 个目标页面。
- 使用 `curl.exe --noproxy '*' --fail --silent --show-error --location` 访问正式地址，首页、博客索引和最新译文均返回 HTTP 200。分别核对了 MkDocs 样式引用、索引里的译文链接和译文正文。[首页](https://marsonshine.github.io/Books/) · [博客索引](https://marsonshine.github.io/Books/blogs/) · [Runtime Async 译文](https://marsonshine.github.io/Books/blogs/2026/runtime-async/)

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
