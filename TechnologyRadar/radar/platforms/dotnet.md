# .NET

- **规范名**：.NET（.NET 10 LTS / .NET 11 STS）
- **别名**：dotnet、.NET 10.0.16、.NET 11.0.1、ASP.NET Core、EF Core
- **象限**：platforms
- **领域**：应用运行时 / 开发平台（首选代码语言 C#）
- **首次发现**：2026-12-29（2026-W53）
- **最近复核**：2026-12-29
- **技术成熟度**：主流（LTS + 年度 STS，月度补丁）
- **个人环（建议）**：Assess（评估——核对是否仍有 .NET 8/9 资产并排期升级）
- **个人环（已确认）**：_（空白）_
- **掌握程度（已确认）**：_（空白）_

## 来源

- .NET and .NET Framework December 2026 servicing updates（2026-12-08）— https://devblogs.microsoft.com/dotnet/dotnet-and-dotnet-framework-december-2026-servicing-updates/
- .NET 10.0.16 发行说明 — https://github.com/dotnet/core/blob/main/release-notes/10.0/10.0.16/10.0.16.md
- .NET 支持策略（2026-12-08 更新）— https://dotnet.microsoft.com/zh-cn/platform/support/policy

## 原理

- 发布节奏：每年 11 月一个主版本，偶数年 STS（2 年支持）、奇数年 LTS（3 年）；每月第二个周二补丁。
- 当前状态（2026-12-08）：.NET 11（STS，2026-11-10 GA，支持至 2028-11-14）最新 11.0.1；.NET 10（LTS，2025-11-11 GA，支持至 2028-11-14）最新 10.0.16。**.NET 8 与 .NET 9 已于 2026-11-10 终止支持。**
- 12 月补丁重点：`CVE-2026-135352`（Microsoft QUIC RCE，CVSS 9.8，Windows）、`CVE-2026-139922`（QUIC RCE 8.1）、`CVE-2026-133293`（异步 socket 缓冲区生命周期 RCE 8.1，Windows）、NuGet 客户端 RCE（7.5，仅 SDK 10.0.116/10.0.405）、一批 ASP.NET Core DoS/信息泄露，以及 Blazor Server 跨 circuit 信息泄露（5.9）。
- 不在共享框架内的包（`Microsoft.AspNetCore.Grpc.JsonTranscoding`、`System.Security.Cryptography.Cose`、`System.Net.Http.WinHttpHandler`）需单独升级到 10.0.16 / 11.0.1 后重新部署。

## 局限与反证

- 本月为常规安全维护，无平台级新特性；不构成架构决策，只构成升级合规项。
- "LTS 惯性"会掩盖 EOL 风险：8/9 已停止安全更新，但旧项目可能仍在引用。
- 补丁信息以官方公告为准；CVE 影响面（是否仅在 Windows、是否只影响 SDK）需逐条对照再决定紧急度。

## 已有知识关联

- 知识地图暂无已确认条目，关联待确认。
- 与 `platforms/mcp.md`：MCP 官方 C# SDK 属 Tier 1；若有 .NET 服务暴露工具，MCP 规范变更同样适用。

## 推荐理由

与 profile 中"示例优先 C#"一致，且 EOL 是硬性合规问题：一次资产盘点即可消除明确风险。

## 下次复核条件

- 2027-01 补丁日（第二个周二）与 .NET 11 后续补丁；
- C# 15（union types 等）在 .NET 11 生态中的落地进展（本期未展开，列入下次候选）。
