# Model Context Protocol（MCP）

- **规范名**：Model Context Protocol
- **别名**：MCP、MCP 2026-07-28 无状态规范、Skills over MCP、MCP Apps、MCP Tasks
- **象限**：platforms
- **领域**：AI Agent 工具/上下文互操作协议
- **首次发现**：2026-12-29（2026-W53）
- **最近复核**：2026-12-29
- **技术成熟度**：成长——规范由 Linux 基金会下 Agentic AI Foundation 治理，Tier 1 SDK 覆盖 7 种语言，但部分扩展仍为 Beta
- **个人环（建议）**：Assess（评估）
- **个人环（已确认）**：_（空白）_
- **掌握程度（已确认）**：_（空白）_

## 来源

- MCP Blog：Swift SDK 达到 Tier 1 并发布 1.0（2026-12-17）— https://blog.modelcontextprotocol.io/posts/swift-sdk-tier-1/
- MCP TypeScript SDK v2.6.0（2026-12-17）— https://github.com/modelcontextprotocol/typescript-sdk/releases/tag/v2.6.0
- Claude Platform 发布说明（2026-12-15 / 12-21）— https://platform.claude.com/docs/zh-CN/release-notes/overview
- Skills over MCP 正式版（二手报道，2026-12-17～18）— https://www.opcnew.com/en/claude-code-skills-over-mcp-eval-builder
- Interoperable Context 联合信（2026-12-07，二手）— https://baike.baidu.com/item/可互操作上下文/70029488

## 原理

现行正式规范 `2026-07-28` 把核心重构为**无状态请求/响应**：移除会话层（无 `initialize/initialized` 握手、无 `Mcp-Session-Id`），每个请求在 `_meta` 里自带协议版本与客户端信息，新增 `server/discover`；Tasks、MCP Apps、Skills、Server Cards 移出核心，改为带版本号的扩展（如 `io.modelcontextprotocol/tasks`）；鉴权向 OAuth 2.1 部署实践靠拢，弃用 DCR 转向 CIMD；配合 MRTR（SEP-2322）、缓存提示与标准请求头（网关不解析 JSON 即可路由）。

- SDK 落地：Tier 1 = TypeScript、Python、C#、Go、Rust、Ruby、Swift（Swift 1.0 于 12-17 加入）。
- TS SDK 2.6.0 实验性扩展：Events（SEP-3415，轮询/流式/Webhook）、Tasks（异步句柄）、Skills（`extensions: [skills]` 装配）。
- 下一次规范修订计划 2027-03-30。

## 局限与反证

- Tasks、Skills、Server Cards 仍是 Beta，线格式可能在小版本间变化；Swift SDK 不校验工具参数 schema。
- Roots、Sampling、Logging、DCR 被弃用，最早 2027-07-28 或之后的修订版可移除；按 2025-11-25 实验性 Tasks 发货的集成有迁移工作。
- 无状态化把复杂度从运行时挪到治理层：请求上下文必须自包含、写操作需幂等键、鉴权前置。

## 已有知识关联

- 知识地图暂无已确认条目，关联待确认。
- 与 `techniques/agent-skill-supply-chain.md`：Skills 扩展与 Claude Code 的哈希校验是同一信任问题在协议层的体现。

## 推荐理由

MCP 已成为 Agent 工具接入的事实标准，C# SDK 也在 Tier 1 之列；若在任何 .NET 服务中暴露工具或连接远程 MCP Server，规范从有状态到无状态的迁移是必须排期的变更。

## 下次复核条件

- 2027-03-30 下一版规范发布；
- 远程 MCP Server 无状态迁移出现官方迁移指南或大规模兼容性报告时。
