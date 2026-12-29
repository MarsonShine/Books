# LTAP 与数据库分支（Lake Transactional/Analytical Processing）

- **规范名**：Lake Transactional/Analytical Processing（LTAP）；数据库分支（Database Branching）
- **别名**：LTAP、Lakebase Postgres + Lakehouse//RT、Aurora PostgreSQL database branching、lakebase
- **象限**：techniques
- **领域**：数据架构 / 事务与分析处理 / Agent-ready 数据库
- **首次发现**：2026-12-29（2026-W53，候选盲区项，**待本人确认是否属于已知领域**）
- **最近复核**：2026-12-29
- **技术成熟度**：早期——均为预览/Beta，厂商自测数据，无第三方复现
- **个人环（建议）**：Inbox（观察）
- **个人环（已确认）**：_（空白）_
- **掌握程度（已确认）**：_（空白）_

## 来源

- AWS 中国区博客：AWS 助力智能体更充分地利用您的数据（re:Invent 2026）— https://aws.amazon.com/cn/blogs/china/aws-helps-agents-do-more-with-your-data/
- AWS 数据库分支文档（Aurora 用户指南，预览）— https://docs.aws.amazon.com/zh_tw/AmazonRDS/latest/AuroraUserGuide/aurora-branching.html
- 分支发布要点汇总（2026-12-02）— https://aws-news.com/article/2026-12-02-announcing-database-branching-for-amazon-aurora-postgresql-preview
- Databricks：LTAP in action — Lakebase Postgres + Lakehouse//RT（2026-12-07）— https://databricks.com/blog/ltap-action-lakebase-postgres-now-supports-real-time-analytics-live-operational-data
- Databricks Lakehouse//RT 文档（Beta，限制与权限）— https://docs.databricks.com/gcp/pt/oltp/projects/query-lakehouse-rt

## 原理

**线 1：事务库分支化（Aurora PostgreSQL，预览）**

- 每个开发者、Agent 或 PR 获得生产库的隔离副本；copy-on-write 存储，只保存改动；每个数据库最多 50 个分支；每个分支有独立无服务器计算（0–16 ACU）与读写端点。
- 继承生产库的加密、网络设置、数据库用户与权限、动态数据脱敏规则；TTL 最长 90 天，到期自删。
- 可通过 Console / CLI / SDK / **AWS MCP Server** 操作，配合 EventBridge 随 PR 生命周期创建/删除。
- 定位：短生命周期、多并发的 schema 迁移测试。

**线 2：存储层融合 LTAP（Databricks，Beta）**

- Lakebase Postgres 把数据放在共享对象存储、计算无状态；Lakehouse//RT 的分析引擎直接读取 Lakebase 存储，按 Postgres MVCC 读取已提交快照，只需向 Postgres 主计算取轻量元数据（LSN 等），分析计算独立、不与 OLTP 争资源。
- 厂商自测：TPC-H SF10（约 10 GB）22 条查询总耗时，Postgres 112 CU 上 96.4s → Lakehouse//RT X-Large 上 5.2s（约 18.5 倍）；称平均 >18x、复杂查询 >100x，TCO 降约 60%（均为厂商口径）。

## 局限与反证

- 均为 Preview / Beta：分支"不能合并回生产"，不适合压测，不自带脱敏（生产未配 masking 则分支也不隐藏），不能关闭 TTL。
- LTAP 走 **Databricks SQL 语义**而非 Postgres 语义；不支持 `jsonb`、数组、`vector` 等类型，表中含不支持列可能导致整表不可查询；该读取路径由 Unity Catalog 治理，Postgres 原生 `GRANT` 不适用；存在行级安全相关限制（以官方文档为准）。
- "140+ 组织撤掉独立实时层（ClickHouse/Druid/Pinot）"是 Databricks 自称，不等于 CDC 或独立分析库过时。
- 分支与 LTAP 都需要特定托管形态（Aurora / Lakebase），不能直接套用到自建 Postgres。

## 已有知识关联

- 与 `platforms/dotnet.md`（应用侧数据访问）、`platforms/kubernetes.md`（Agent 基础设施）分别处于同一"为 Agent 重写基础设施"趋势的不同层。
- 知识地图暂无已确认条目，关联待确认。

## 推荐理由

它把一个组织问题产品化：当编码 Agent 能并行提 schema 变更时，瓶颈从写代码转移到"等 DBA 批库"。即使不使用托管产品，"每个 Agent/PR 一份隔离数据库副本 + 过期自删"的思路可迁移到自建环境（如模板库/快照克隆）。

## 下次复核条件

- Aurora PostgreSQL 数据库分支或 Lakehouse//RT on Lakebase 进入 GA；
- 出现第三方基准、生产失败复盘，或开源等价实现；
- 本人团队出现"多 Agent 并行改 schema"的实际需求。
