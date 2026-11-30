# 指标（Metric）

指标是**随时间报告（时序）**的数字测量，最常被用来监测应用程序的健康状况并产生警报。例如，一个网络服务可能会跟踪它每秒收到多少个请求，它花了多少毫秒来回应，以及有多少回应向用户发送了错误。这些指标可以定期报告给监控系统。如果这个例子中的网络服务打算在 400 毫秒内响应请求，然后有一天响应时间放慢到 600 毫秒，监控系统可以通知工程师，应用程序没有按照预期运行。

## 入门指南

在.NET应用程序中使用度量有两个部分：

- 仪表化（Instrumentation）：.NET 库中的代码进行测量，并将这些测量与度量名称联系起来。
- 收集（Collection）：.NET 应用开发者配置哪些命名的度量值需要从应用中传输到外部存储和分析。一些工具也可以让工程师使用配置文件或单独的用户界面在应用程序之外进行配置。

.NET 库的开发者主要对仪表化步骤感兴趣。应用程序开发人员或操作工程师通常专注于收集步骤，利用他们正在使用的库中预先存在的仪表。然而，如果你是一个应用程序的开发者，而现有的指标都不能满足你的需求，你也可以创建新的指标。

## 下一步

- [仪表化教程](metrics-instrumentation.md) — 如何用代码创建新的指标。
- [收集教程](metrics-collection.md) — 如何在 app 中存储和展示指标数据。
- [内建指标](https://learn.microsoft.com/zh-cn/dotnet/core/diagnostics/built-in-metrics) — 发现那些 .NET 运行时库中的已经使用的指标。
- [比较指标 APIs](compare-metric-apis.md)
- [EventCounters](event-counters.md) — 学习什么是 EventCounters、如何实现它以及如何消费它。

## 原文链接

https://learn.microsoft.com/en-us/dotnet/core/diagnostics/metrics