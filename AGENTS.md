# Books Writing and Engineering Guide

<!-- harness:managed v2 sha256:42d3afbf18f5cd42f5eccda2780d359e6e568c3437aaa64259a87b2c2ed8d03f -->
## Working Agreement

- Keep one current task per working tree. Give independent concurrent tasks separate Git worktrees and distinct task IDs; a new chat in the same directory shares that directory's changes.
- Before editing, state the task's in-scope paths, out-of-scope work, and acceptance command.
- A change outside the declared scope is a scope violation: revert it or split it into a new task.
- Done means the acceptance command passed and its output is recorded. Code inspection is not evidence.
- For a parallel task, keep its ID, status and next action in the worktree-root `HANDOFF.md`. Check that tree with `closeout --worktree-task`. Archive its result before retiring the tree.
- The integrator owns `docs/status.md` and `docs/tasks/active.md`; single-task work keeps the existing workflow. A small single-task edit may report its acceptance check without a separate task card.
- Project facts belong in `README.md` and the `## Project` section. Do not copy commands into this block.
- This block is generated. Change the baseline and run `harness sync`; do not edit it by hand.
<!-- /harness:managed -->

## Project Map

从 [README](README.md) 查专题、站点入口与命令。参阅[状态](docs/status.md)、[当前任务](docs/tasks/active.md)和 [Harness 恢复](docs/harness.md)。

## Task Intent and Scope

分析、审查、总结、提案和等待确认的阶段只读，不创建任务卡、不更新状态、不运行自动修复。按用户指定的检查点停下。实现包含范围内的验证。提交、推送、部署、发布或对外发送需要相应授权。只访问必要的数据，输出与记录中隐去敏感信息。

## Outcome and Engineering Judgment

从请求和项目提取目标、约束、范围、证据和退出条件。依据事实判断建议，区分假设与偏好。遇到质疑时核实新证据，说明仍然成立的依据或纠正具体错误。用相同标准比较方案。可以换方法，改变交付目标、缩减范围或降低正确性、安全、兼容性及性能要求前先说明取舍并取得确认。

## Technical Writing

按目标读者和请求区分写作、总结、审校与改写。保留技术含义，区分事实、作者观点和推断。对照源码、调用关系及测量记录，不补造来源、数据或实验。局部修改保留无关段落、文章路径和链接。

## Translation

普通英译中默认只给完整译文。优先使用 `ai-skills:translate-tech-en-zh`，不可用时按[仓库翻译技能](.github/skills/translate-tech-en-zh/SKILL.md)处理。一次翻译只用一个入口。显式专业审校由 Translator Agent 处理。按用户指定的术语表、对照或直译格式交付。保留结构、链接和术语，代码及注释逐字保留。未标围栏的代码块可补 Markdown 围栏和已知语言标签。只有明确要求维护双语配对时才同步。缺原文时说明缺口，不能用摘要或登录页代替。

## Documentation and Diagrams

需要解释关系、流程、精确布局或性能差异时使用 `ai-skills:design-document-diagrams`。图放在正文相邻位置，使用相对路径及替代文本。核对源码、标签、箭头和测量条件，在 Markdown 或 MkDocs 目标预览中检查。图源变更后重新核实导出结果，未预览时说明限制。

## Example Projects

使用所属专题工具链，对照示例源码与真实运行结果核实文章说明。并发示例检查输出和退出行为。

## Verification

按行为选择能发现回归的最小充分检查，保留明确测试要求、已有 TDD 和必需门禁。替代检查须在等价条件下证明相同契约。复用结果前确认源码、依赖、配置、产物、运行环境和验收目标仍适用。只补验失效或未覆盖的结论，保留失败输出及原因。

按实际覆盖报告。PASS 表示原条件通过，FAIL 表示验收发现不符合，BLOCKED 表示权限或环境阻止验证，PARTIAL 表示只证明了部分目标。区分产品失败与环境受阻，分别列出未通过的必要项，未运行不能算通过。

## Recovery and Stop Conditions

暂时故障可在预算内重试。确定性失败先改变假设、输入或方法。重复失败且无新证据时停止原尝试，重新评估路径。权限限制和明确禁止的操作不可绕过。技能或依赖缺失时说明影响，继续独立且获授权的部分。证据充分后停止，仍有缺口时明确未完成项及原因。

站点受影响时按 README 严格构建并检查首页，核实文章、配图、附件投影和公开边界。涉及热更新时实际验证刷新。源文变化后旧站点不能证明当前结果。

## Project

- Stack: 中文 Markdown 笔记、MkDocs Material 站点和按专题独立维护的示例工程。
- Build: 站点从根 README 的主题目录生成；各示例使用所属项目的工具链。
- Test: 检查生成首页、文档投影与热更新，以及并发示例的源码、输出和退出行为。
- Commands: `README.md`
- Boundaries: 保留已有文章路径。维护记录和构建产物不属于公开站点。
