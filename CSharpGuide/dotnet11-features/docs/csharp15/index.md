# C# 15 在真实项目里的用法

这份文档不逐条罗列 C# 15 的新语法。它只回答四个在改造中真正用到的特性，分别解决什么问题、在什么条件下成立、写下去以后会发生什么。样本来自两个在 2026 年 11 月完成 .NET 11 升级的仓库：

| 仓库 | 关键提交 | 改造范围 |
| --- | --- | --- |
| `knowledge_graph`（题库与课程内容流水线） | `d3605c7` 升级 .NET 11、`0501785` 用 C# 15 重构、`deb81df` 补充设计文档 | 目录提示词保存、四类题库导入校验、火山 TTS 收流、Join in 听力专项解析、AI 检索范围 |
| `MS.Microservice`（微服务基础库与参考站点） | `6e8f637` 升级 .NET 11、`cee8881` 幂等查询改为 union、`9466209` 复用 Reference 结果转换、`469a76a` 幂等查询性能重构 | 幂等键查询结果、Reference 事务内结果类型、.NET 11 运行时与库特性审计 |

四个特性各自成章：

| 特性 | 解决的问题 | 项目落点 | 章节 |
| --- | --- | --- | --- |
| `union` | 返回值是“几种互斥可能之一”，且调用方必须逐种处理 | 幂等查询结果、导入行校验结果、Reference 事务结果 | [联合类型](unions.md) |
| `closed` | 继承层次对编译器封闭，使 `switch` 无需兜底分支 | 提示词保存结果、解析状态机 | [封闭层次](closed-hierarchies.md) |
| 带标签的 `break`/`continue` | 从 `switch` 内退出外层循环，替代 `goto` | 火山 TTS 收流循环 | [标签跳转](labeled-jumps.md) |
| 集合表达式参数 `with(...)` | 在 `[...]` 里指定比较器与容量 | AI 检索的页面集合 | [集合表达式参数](collection-expression-arguments.md) |

最后还有一篇[升级与迁移手册](migration.md)，记录两个仓库怎么从 .NET 10 走到 .NET 11，以及哪些特性被明确拒绝、理由是什么。

## 语言版本从哪里来

C# 15 是 .NET 11 SDK 中 `net11.0` 项目的默认语言版本，通常不需要写 `LangVersion`。官方说明见 [What's new in C# 15](https://learn.microsoft.com/dotnet/csharp/whats-new/csharp-15)。只有一个目标框架时，这样写就够了：

```xml
<PropertyGroup>
  <TargetFramework>net11.0</TargetFramework>
</PropertyGroup>
```

需要显式指定 `LangVersion` 的是另外几种情况：项目模板或上层 `Directory.Build.props` 把语言版本固定成了更低的版本；或者目标框架不是 `net11.0`、但想用 SDK 11 的编译器享受一部分语法。

```xml
<PropertyGroup>
  <!-- 覆盖上层锁定的 C# 10 -->
  <LangVersion>15.0</LangVersion>
</PropertyGroup>
```

本仓库正是后一种：上层 `Directory.build.props` 把语言版本固定在 C# 10，因此 `CSharpGuide/dotnet11-features` 这类示例项目必须自己写 `LangVersion`。两个样本仓库则是统一升到 `net11.0`（`MS.Microservice` 改在 `Directory.Build.props`，`knowledge_graph` 改在各 csproj），语言版本随目标框架走。

不过语言版本不是万能开关。`union` 依赖 `System.Runtime.CompilerServices` 里的 `UnionAttribute` 与 `IUnion`，这两个类型由 .NET 11 运行时提供；只把 `LangVersion` 调到 15、目标框架仍是 `net10.0`，编译器找不到这两个类型，`union` 用不了。语言特性与运行时是配套升级的，不能只升一半。

## 本文的实测基线

文中所有“实测”结论都来自本机 SDK `11.0.100` 直接调用 `csc` 编译、`dotnet` 运行的结果，与仓库代码无关的部分用小例子复现。几个反复出现的结果：

```text
union: 键盘=120 / missing:P-404
generic union: 1 valid, 1 errors
default union Value is null: True
default union switch throws: SwitchExpressionException
closed: generated v7/reused v3/stale
labeled jump visited: 7
hashset count: 2; list capacity/count: 8/3
```

编译期诊断集中在下面几个编号，后文按需引用：

| 诊断 | 含义 | 出现场合 |
| --- | --- | --- |
| `CS8509` | `switch` 表达式不是穷举，例如缺少某个封闭子类型或 union 的某个 case | 漏写分支 |
| `CS8510` | 该模式不可达，已被前面的分支覆盖 | 把基类型分支放在所有子类型之后 |
| `CS8121` | 用类型模式测试 union 自身（`value is Lookup`） | 混淆了“union 实例”和“union 内容” |
| `CS9354` | `with(...)` 必须是集合表达式的第一个元素 | 参数写在元素后面 |
| `CS9381` | 闭合类型不能同时是 `sealed` 或 `static` | 修饰符叠加 |
| `CS9394` | 标签没有指向外层循环，无法 `continue` | 对 `switch` 标签用 `continue` |

运行时还有一个不在上表里的结果：对未初始化的 union 做不带 `null` 分支的 `switch` 表达式，会抛 `SwitchExpressionException`；同样是漏掉 `null` 分支，写成 `switch` 语句则静默落空。

## 建议的阅读顺序

- 正在决定“返回值该用什么类型”：先读[联合类型](unions.md)，再读[封闭层次](closed-hierarchies.md)，两篇末尾都有选择表。
- 正在收拾嵌套循环里的 `goto` 或布尔标志：直接读[标签跳转](labeled-jumps.md)。
- 正在写 `[...]` 但需要比较器或容量：读[集合表达式参数](collection-expression-arguments.md)。
- 准备整体升级仓库：从[升级与迁移手册](migration.md)开始，它有按阶段排列的检查表。

想先跑一遍可运行的示例，可以看上一级目录的[语言示例页](../csharp15.md)，那里用一个控制台项目演示了四类语法的最小形态。

