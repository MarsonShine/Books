# Gearbox 校对记录

- 原文：<https://www.aipatterns.io/design-patterns/gearbox>
- 英文：`Design Patterns for AI Agents/gearbox.en.md`
- 中文：`Design Patterns for AI Agents/gearbox.zh.md`
- 日期：2026-12-22
- 说明：沿用此前对 X Article 版本的中文译文，并按 aipatterns.io 现行版本补齐 Problem 小节、模式表格、代码块与结构图。

## 第一轮：对照现行网页版原文

- 对照 X Article 旧稿，确认新增的 Problem 小节、模式对照表、参与者表与 7 段 TypeScript 代码块均已补译/转换；原截屏代码改为可复制的代码块。
- 核对 `shift()` / `steer()`、三种模式名称与 `Inference`、`ToolCall` 等代码标识，统一使用代码格式。
- 修订：
  - 模式表头 `What happens to the pending tool call?` 改为「待处理的工具调用如何处理？」。
  - 参与者表 `Tests the pending instruction against a condition` 改为「按条件检查待处理指令」，并为 Specification 补注「规约」。
  - 缩略图与两类图注按新图重译，`Cruise` 不再误作 `Creative`。

## 第二轮：中文通读与复用旧译核对

- 复用此前已两轮校对过的意图、解决方案、实现、示例、影响、适用场景、相关模式、结论与参考各段，并检查它们与新增小节的术语一致：`Loop`、`Backlog`、`harness`、`进行中的指令`、`待处理的指令`、`操控输入`。
- 检查 Problem 与 Solution 的衔接：前端智能体等待后端智能体，对应到「暂停循环、稍后继续且不丢失下一步」。
- 复核相对链接：`backlog.zh.md`、`backlog.en.md`、`gearbox.en.md` 及 3 张本地图片路径有效；代码注释保持英文原样。
