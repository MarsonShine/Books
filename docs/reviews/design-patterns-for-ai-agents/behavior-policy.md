# Behavior Policy 校对记录

- 原文：<https://www.aipatterns.io/design-patterns/behavior-policy>
- 英文：`Design Patterns for AI Agents/behavior-policy.en.md`
- 中文：`Design Patterns for AI Agents/behavior-policy.zh.md`
- 日期：2026-12-22

## 第一轮：对照英文原文

- 核对 12 个二级小节、8 个三级小节、1 张表格、6 段代码块与 2 张图；确认示例中的修订版本、指令类型、API 名称均与原文一致。
- 统一 `evaluate/evaluation` 为「评估」，避免「求值」造成数学计算联想；同步修正「对规则评估」「对策略评估」等动宾搭配。
- 修订：
  - `put all three in the tool` 原译「塞进」偏口语，改为「全放进」。
  - `These conditions are mutually exclusive` 补上「示例中的」，避免读者误以为所有策略条件都互斥。
  - 参考条目的「规则引擎的 TypeScript 实现」去重，改为「用 TypeScript 实现的规则引擎」。

## 第二轮：中文通读与逻辑检查

- 检查三步操作「观察情境 → 评估规则 → 应用行为」在正文、列表与后续示例中的说法一致。
- 将「可如果」改为「但如果」；将结论句改为「可能已经准备了一份有效的编辑，但到真正写入时仍然需要重新考虑」，使转折更自然。
- 复核角色名与代码标识：Agent、Agent context、Policy、Behavior rule、Condition、Input resolver、Command、EditContext、EditDirective、Mozaik Rule Engine 保持原样；代码与注释未改动。
- 确认相关模式链接指向 `gearbox.zh.md`，参考链接与图片路径有效。
