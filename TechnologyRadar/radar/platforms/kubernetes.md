# Kubernetes

- **规范名**：Kubernetes
- **别名**：K8s、v1.38 "Hridaya Kamalam"、工作负载感知调度（WAS）、DRA、Per-Pod PID Limits
- **象限**：platforms
- **领域**：容器编排 / 云原生平台
- **首次发现**：2026-12-29（2026-W53）
- **最近复核**：2026-12-29
- **技术成熟度**：主流（成熟平台，按季度发布；单特性成熟度差异大）
- **个人环（建议）**：Assess（评估——仅当工作涉及 K8s 集群或 AI 训练负载）
- **个人环（已确认）**：_（空白）_
- **掌握程度（已确认）**：_（空白）_

## 来源

- Kubernetes v1.38 发布公告（2026-12-16）— https://kubernetes.io/blog/2026/12/16/kubernetes-v1-38-release/
- 工作负载感知调度核心进入 Beta（2026-12-17）— https://kubernetes.io/zh-cn/blog/2026/12/17/kubernetes-v1-38-workload-aware-scheduling
- 单 Pod PID 限制 Alpha（2026-12-23）— https://kubernetes.io/blog/2026/12/23/kubernetes-v1-38-per-pod-pid-limits/
- 升级指南（第三方整理，供对照）— https://todea.co.kr/zh/blog/kubernetes-1-38-release

## 原理

v1.38 共 69 项增强：12 GA / 28 Beta / 29 Alpha。主线是把"一组 Pod 当整体"与"异构设备细粒度共享"做进调度器：

- **GA**：Pod 级资源与原地调整（`spec.resources` 一份共享预算，不重建 Pod 调 CPU/内存）；DRA 可分区设备（驱动声明分区方式，调度器避免冲突分区同分配）与可消耗容量；kubectl WebSocket 流式传输；Informer 流式 list（5000 节点压测 Pod list P99 60s → 约 30s）。
- **Beta**：工作负载感知调度（WAS）核心全部 Beta（拓扑感知调度、`CompositePodGroup`、Job 集成、工作负载感知抢占），仍需显式开启；GA 目标推至 v1.39。
- **Alpha**：单 Pod PID 限制（`spec.resources.limits.pids`，取 Pod 值与节点 `podPidsLimit` 较小者；官方点名 AI Agent 沙箱、CI 运行器等执行不可信代码的负载）；Dynamic Pods（运行中增删普通容器）；Deployment 级 WAS。

## 局限与反证

- Beta/Alpha 特性默认未开启，不能当作生产默认能力；Deployment 级 gang 调度在 Alpha 阶段要求 `Recreate` 策略。
- 升级阻断项多：一批已 GA 特性的 feature gate 被移除（`DynamicResourceAllocation`、`NodeSwap` 等）；cgroup v2 + `LimitedSwap` 节点 Pod 级资源 swap 行为变化；IP/CIDR 严格校验拒绝前导零 IPv4 与 IPv4-mapped IPv6；`KUBECTL_*_WEBSOCKETS` 环境变量移除；`metrics.k8s.io/v1alpha1` 移除。
- 年末相关背景：12-08 修复两个高危控制面漏洞（CVE-2026-124275 / CVE-2026-126533），版本治理需与升级同流水线（二手汇编）。

## 已有知识关联

- 知识地图暂无已确认条目，关联待确认。
- 与 `techniques/ltap.md`、MCP 无状态化共同指向"为 Agent 重写基础设施"的同期趋势。

## 推荐理由

若团队运行 GPU/分布式训练或 Agent 沙箱，v1.38 的 DRA 分区与 WAS 是直接的容量利用率与调度问题；若只是普通应用集群，只需关注升级阻断项。

## 下次复核条件

- v1.39 发布（WAS GA 目标）或 2027 年第一季度补丁日；
- 单 Pod PID 限制进入 Beta（计划 v1.39：默认启用、LimitRange 支持、status 报告实际生效值）。
