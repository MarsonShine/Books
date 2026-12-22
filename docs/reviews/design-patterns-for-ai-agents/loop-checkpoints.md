# Loop Checkpoints 校对记录

- 原文：<https://www.aipatterns.io/design-patterns/loop-checkpoints>
- 英文：`Design Patterns for AI Agents/loop-checkpoints.en.md`
- 中文：`Design Patterns for AI Agents/loop-checkpoints.zh.md`
- 日期：2026-12-22

## 第一轮：对照英文原文

- 逐节核对 Intent、Problem、Motivation、Solution、Structure、Participants、Collaborations、Implementation（4 个三级小节）、Example、Consequences（Benefits/Liabilities）、Applicability、Related patterns、Conclusion、Hronika；1 张表格、5 段代码、2 张图全部对应。
- 统一 Memento 角色译名：originator = 原发器（角色标注中保留 Agent · originator 原文），memento = 备忘录，caretaker = 负责人；`checkpoint` = 检查点，`cursor` = 游标，`payload` = 载荷（首次括注原词）。
- 修订：
  - 「后续推理仍要围绕这些内容进行推理」重复使用「推理」，改为「后续推理仍然要基于这些内容展开」。
  - `The figure at the top is that record` 原译「顶部插图中的这张列表就是那份记录」生硬，改为「页面顶部那张图展示的就是这份记录」。
  - 删除「即将运行、或者」中多余的顿号，改为「即将运行或已经返回」。

## 第二轮：中文通读与细节检查

- 通读问题—动机—方案—协作—示例链条，确认「游标只移动、不重写载荷」「追加覆盖重做路径」「移动游标不撤销外部副作用」三处关键语义清楚一致。
- 复核代码标识与注释：`createCheckpoint()`、`restore(checkpoint)`、`append` / `undo` / `redo` / `getCheckpoint()`、`inference_request` 等类型字符串及代码注释保持原样。
- 核对 4 个步骤小节标题与原文编号对应；确认 `Hronika`、`hronika.io` 链接有效，相关模式链接指向 `backlog.zh.md` 与 `gearbox.zh.md`，2 张本地图片路径存在。
