# 知识地图

截至 2026-W53，按聊天记录和仓库内容归类。L0–L5 掌握程度留待本人确认。

## 项目实践

| 领域 | 关键词 | 代表工作 |
|---|---|---|
| C# / .NET | async/await、线程、源生成器 | 并发示例、事件分派 |
| 微服务 | ASP.NET Core、事件总线、幂等、多租户 | 通用组件拆分 |
| Agent 运行时 | MAF、MEAI、工作流编排 | Agent Harness 迁移 |
| 数据可靠性 | PostgreSQL、状态持久化、故障恢复 | 进程崩溃恢复测试 |
| 教育 AI | 题型建模、标签体系、批量打标 | 题库导入、打标审核 |
| Agent 工具 | Skills、输入隔离、权限边界 | 不可信输入防护 |
| 工程质量 | 代码审查、依赖审计、回归测试 | 跨模块回归 |
| 知识管理 | 技术翻译、双语校对、Markdown、MkDocs | 译文审校、站点构建 |

## 阅读与研究

| 方向 | 仓库专题 |
|---|---|
| 运行时与性能 | [.NET 运行时](../DotNet-Runtime-Book/)、[垃圾回收](../GarbageCollection/)、[BPF](../BPF-Perf-Tools/) |
| 数据与分布式系统 | [DDIA](../DDIA/)、[PostgreSQL 内部原理](../Postgresql-In-Internal/)、[Redis](../Redis/) |
| 软件架构 | [架构基础](../FundamentalsOfSoftwareArchitecture/)、[整洁架构](../CleanArchitecture/)、[遗留系统演进](../Pattern-Legacy-Displacement/) |
| AI 工程 | [Agent 设计模式](../Design%20Patterns%20for%20AI%20Agents/)、[Harness 工程](../AI-Harness-Engineering/) |

## 长期跨栈探索

| 方向 | 选题示例 |
|---|---|
| 移动端 | iOS 与 Android、离线同步、功耗优化 |
| 机器人 | 视觉定位、运动规划、力反馈控制 |
| 嵌入式 | 微控制器、实时操作系统、传感器采集 |
| 图形与游戏 | 实时渲染、物理引擎、多人同步 |
| 音视频 | 音频降噪、视频编码、低延迟传输 |
| 人机交互 | 无障碍设计、眼动追踪、触觉反馈 |
| 芯片设计 | RISC-V、FPGA、专用加速器 |
| 科学计算 | 数值模拟、并行计算、误差分析 |

## 历期周报选题（2026-W53）

| 方向 | 跟踪主题 |
|---|---|
| 后端维护 | [.NET 安全补丁](radar/platforms/dotnet.md)、[AI 辅助开源维护](radar/techniques/ai-assisted-maintenance.md) |
| Agent 安全 | [Skills 供应链](radar/techniques/agent-skill-supply-chain.md)、[最小权限](radar/techniques/least-privilege.md)、[安全评测](radar/techniques/agentic-security-evaluation.md) |
| Agent 集成 | [Harness 验证](radar/techniques/agent-harness-verification.md)、[MCP 互操作](radar/platforms/mcp.md) |
| 数据架构 | [数据库分支与 LTAP](radar/techniques/ltap.md) |
| 容器调度 | [Kubernetes DRA](radar/platforms/kubernetes.md) |
| 语言工具链 | [TypeScript 编译器插件](radar/tools/typescript-content-mappers.md) |
