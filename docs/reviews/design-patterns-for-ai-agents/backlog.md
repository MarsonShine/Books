# Backlog 校对记录

- 原文：<https://www.aipatterns.io/design-patterns/backlog>
- 英文：`Design Patterns for AI Agents/backlog.en.md`
- 中文：`Design Patterns for AI Agents/backlog.zh.md`
- 日期：2026-12-22

## 第一轮：对照英文原文

- 逐段核对 Intent、Problem、Solution、Structure、Participants、Collaborations、Implementation、Example、Consequences、Applicability、Related patterns、Conclusion、References，确认无漏段。
- 核对表格 1 张、代码块 4 段、配图 4 张，代码块中的注释与原文逐字一致。
- 修订：
  - `Because there is nothing to point at` 原译「没有任何东西可供指认」偏书面，改为「没有一个可以指着看的具体对象」。
  - `pass around` 原译「传阅」多用于文件，改为「传递」。
  - Human-in-the-Loop 条目原句重复「指令」，改为「人审阅进行中的指令，在它运行前予以批准或修改」。

## 第二轮：中文通读与术语统一

- 统一 `hold` 为「暂存」，与 Intent 及协作小节兼图注一致；`in progress` 统一为「进行中」，`done` 统一为「已完成」。
- 合并协作小节中重复的「它」，拆成「在指令真正运行之前……运行结束后……」两分句，明确指代。
- 复核专名与代码标识：Loop、Harness、Instruction、Inference、ToolCall、Gearbox、Mozaik Agent 保持原样；代码注释未翻译。
- 复核相对链接：`gearbox.zh.md`、`backlog.en.md` 指向新专题中的对应文件，4 张本地图片路径存在。
