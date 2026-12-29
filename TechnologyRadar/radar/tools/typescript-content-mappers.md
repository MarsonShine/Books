# TypeScript Content Mappers

- **规范名**：TypeScript Content Mappers（内容映射器）
- **别名**：Content Mappers、tsc 插件系统、TypeScript 7.1
- **象限**：tools
- **领域**：语言工具链 / 编译器插件 / 前端与全栈类型检查
- **首次发现**：2026-12-29（2026-W53）
- **最近复核**：2026-12-29
- **技术成熟度**：早期——TypeScript 7.1 首发（2026-12-17～18），生态映射器刚起步
- **个人环（建议）**：Inbox（暂无 TS 需求时观察；若维护前端工具链可升至 Assess）
- **个人环（已确认）**：_（空白）_
- **掌握程度（已确认）**：_（空白）_

## 来源

- Colin McDonnell, "TypeScript's new Content Mapper API is a big deal"（2026-12-20）— https://colinhacks.com/essays/typescript-content-mappers
- TypeScript 7.1.2 说明（二手，2026-12-18）— https://www.pengnewtech.com/articles/typescript-7-1-2-native-compiler-features-december-18
- 中文编译 — https://vitejs.cn/news/2026-12-21-hn-50974454

## 原理

- tsc 原生只认识 `.ts/.js/.json`（及变体）；`.vue/.svelte/.sql/.graphql/.toml/.env` 等长期依赖三类变通：代码生成监听器（prisma generate、graphql-codegen）、包装编译器（vue-tsc、svelte-check）、把格式塞进 TS DSL。
- TypeScript 7 迁移到 Go 实现后，JS 层内存改写 tsc 的包装器路线不再可行，Content Mappers 作为第一方替代品出现。
- 机制：tsc 与编辑器通过 **stdio 上的 JSON-RPC** 调用外部可执行程序；在 `tsconfig.json` 注册包即可从 `.ts` 导入其他格式。映射器提供两类能力：Diagnostics（把 `.sql` 错列名等错误以 tsc 诊断形式呈现）与 Span mappings（把虚拟 TS 范围映射回原文件，使悬停/跳转/重命名可用）。映射器可以是 Rust/Go 程序，甚至连接实时数据库。

## 局限与反证

- 映射器执行外部代码：CLI 需 `--runExternalCode`，VS Code 置于工作区信任之后——新增一类供应链信任边界。
- 7.1.2 同时更新 DOM 类型定义、对分布式类型参数检查更严格，升级后可能出现新的类型错误，大型项目需预留清理时间。
- 生态适配进度不一；原生编译器与旧实现的行为差异清单仍在收敛。

## 已有知识关联

- 与 `techniques/agent-skill-supply-chain.md` 同属"外部代码即信任边界"主题。
- 与 `platforms/dotnet.md`：若未来在 .NET + TS 全栈项目中使用，需评估与现有打包链的配合。

## 推荐理由

"tsc 第一方插件系统"是十年级别的架构变化；即使暂时不做前端，也值得理解"编译期调用外部程序"这一模式对类型系统与工具链的长期影响。编码 Agent 时代可随手造 DSL，Content Mappers 降低了为其提供完整 TS 集成的门槛。

## 下次复核条件

- 主流框架（Vue/Svelte/Astro）官方支持 Content Mappers 并弃用包装器时；
- `awesome-content-mappers` 生态出现被广泛采用的映射器，或出现安全事件/信任模型变更。
