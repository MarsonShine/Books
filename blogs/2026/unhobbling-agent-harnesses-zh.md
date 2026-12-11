# 给智能体 harness 松绑

> 中文译文，译自 [Unhobbling agent harnesses](https://claude.dev/blog/unhobbling-agent-harnesses/)
> 作者：Lance Martin（Anthropic 技术团队成员）　|　发布于 2026 年 12 月 8 日　|　约 8 分钟阅读

需要避开的常见反模式。

Agent harness（智能体运行框架）要在*增加结构*和*给 Claude 让路*之间找到平衡。

harness 工程经常是在*增加结构*，比如规定式指令，用来补模型的短板，或者修掉那些观察到的 agent 失败。可 Claude 越来越强之后，*给 Claude 让路*就变得重要了——把已经没用的结构删掉（图 1）。

本文点出几种会把前沿模型绊住的 harness 反模式。我们还在 [claude-api skill](https://github.com/anthropics/skills/tree/main/skills/claude-api) 里放了两个命令——[harness-audit 和 prompt-audit](https://claude.dev/blog/unhobbling-agent-harnesses/#applying-this-guidance)——帮你把它们找出来、修掉。

![一张概念图：性能随 harness 结构变化。较新模型的曲线峰值更高，且峰值出现在更少的结构处；为较早模型量身定做的 harness，放到较新模型身上就成了过度约束。](images/unhobbling-fig-01-goldilocks-zone.png)

*图 1 — harness 结构的「恰到好处」区间（Goldilocks zone）因模型而异。*

## 补一个 Claude 已经没有的坑

Claude 在自查和长时程任务上都变强了，于是昨天的最佳实践变成了今天的反模式。下面这些补丁如今多半只增加成本，不带来任何性能收益。

### 验证仪式

更早的 Claude 模型[会不检查就说活儿干完了](https://www.anthropic.com/engineering/effective-harnesses-for-long-running-agents)。为此，harness 用规定式指令给它们加结构，比如「把你的工作再检查一遍」。

从 Opus 5 这一代开始，更强的模型没人要求也会自己检查。如今我们已经在文档里建议[移除这类验证仪式指令](https://platform.claude.com/docs/en/build-with-claude/prompt-engineering/prompting-claude-opus-5#task-scope-and-over-verification)。

为了展示负面影响，我们在玩具级客服台基准测试上加了一条验证仪式。这条仪式要求 Claude Opus 5.5 在处理完任何退款或升级之后，再把订单查一遍。结果成本因为多余的查询涨了约 23%，性能毫无提升（图 2）。

![一个 agent 循环：提示词里多了一句「再检查一遍」，于是多出一次重复的订单查询。柱状图显示每单成本从没有仪式时的 1.59 美分升到 1.95 美分。](images/unhobbling-fig-02-verification-ritual.png)

*图 2 — 这条验证仪式要求 agent 在每次退款或升级处理之后，再把订单查一遍。在客服台基准测试上，它让全部 44 个工单的每单成本平均上涨了约 23%。*

### 冗余的复核步骤

更早的 Claude 模型在长时程任务上不太可靠。缓解的办法，是让 harness 加一层结构，例如提示 Claude 去审阅*中间*动作或中间的工作阶段，用来引导下一步决策。比如用 Claude Opus 4.5 做游戏生成器时，[我们加了一个评估者智能体](https://www.anthropic.com/engineering/harness-design-long-running-apps)，在每个构建阶段之后测试应用。

到了 Claude Opus 4.6，我们把这个评估者从中间构建阶段挪走，改成在最终应用上只做一次完工检查。现在这类最终完工检查可以直接用 harness 自带的功能，比如 Claude Code 里的 [`/goal`](https://code.claude.com/docs/en/goal)，或者 Claude Managed Agents（beta）里的[动态工作流](https://platform.claude.com/docs/en/managed-agents/workflow-runs)。

在我们的客服台基准测试上，一个逐次检查每个工具调用的复核者，把每单成本抬高了约 89%，准确率却没变（图 3）。

![一个 agent 循环：复核者模型在工具调用到达工具之前逐个检查。柱状图显示每单成本从没有复核者时的 1.81 美分升到 3.42 美分。](images/unhobbling-fig-03-review-every-tool-call.png)

*图 3 — 在我们的客服台基准测试上，一个逐次检查每个工具调用的复核者模型，相比基线 harness 让每单成本平均上升了约 89%。*

### 推理脚手架

在内置思考出现之前，Claude 只能在可见输出里推理。于是 harness 加结构，让 Claude 把想法说出来，或者在专门的 `<brainstorm>` 标签里做头脑风暴。再往后，harness 还可以用专门的[「思考」工具](https://www.anthropic.com/engineering/claude-think-tool)，让 Claude 在工具调用之间思考。

从 Claude 4 系列开始，[交错思考](https://platform.claude.com/docs/en/build-with-claude/extended-thinking)让 Claude 原生就能在工具调用之间推理，专门的思考工具在多数情况下不再必要。到了 [Opus 5.5](https://platform.claude.com/docs/en/build-with-claude/prompt-engineering/prompting-claude-opus-5-5)，要求 Claude 把推理写出来的指令甚至可能让请求被拒绝。

## 规定 Claude 怎么解题

结构可以规定 Claude 怎么解一道题，可如今 Claude 常常能自己找到更好的解法（图 4）。

![一个 agent 循环，工具调用上挂着一个「固定步骤」的框。旁边画了两条路线：一条五步的长路和 Claude 自己的两步短路，都从起点走到完成。](images/unhobbling-fig-04-fixed-steps.png)

*图 4 — harness 可以靠指定某种解题方式来约束 Claude。*

### 固定的流程指引

更早的 Claude 模型，常常需要有人告诉它一件事该怎么做。harness 把这份结构加在代码里——比如一个步骤顺序固定的[工作流](https://www.anthropic.com/research/building-effective-agents)——或者写成规则。在我们的游戏生成器里，Claude Opus 4.5 需要把[长构建拆成多个冲刺](https://www.anthropic.com/engineering/harness-design-long-running-apps)才能保持连贯；Claude Code 也用规则来防止误删文件这类错误。

面向 Claude Opus 5、Claude Fable 5 这类模型时，Claude Code 删掉了[超过 80% 的系统提示词](https://claude.dev/blog/the-new-rules-of-context-engineering-for-claude-5-generation-models/)，其中包括大量固定规则，而在编码评测上没有可测量的损失。判断权从提示词交回了 Claude 自己。

举个例子：旧版 Claude Code 的系统提示词让 Claude 默认别写注释。这条规则是事前定死的，碰上到处都是详细文档字符串的代码库就未必对。替换它的那句提示词，改成让 Claude 对齐周围代码的「注释密度、命名和惯用法」，判断由此交给代码库的上下文。

在把[费马大定理](https://claude.dev/blog/safely-scaling-multi-agent-teams-with-fable-5-2/)（FLT）形式化的过程中，我们也看到了同样的转向。在[第一次形式化](https://www.anthropic.com/research/formalizing-fermats-last-theorem)时，agent 有好几次早期尝试就把项目跟丢了。于是我们加结构：换成 Prove2Me 这个平台，由它来组织 agent 如何拆分、如何跟踪工作。随后一个大致相当于 Claude Fable 5.1 的内部研究模型完成了证明。在[后来的一次运行](https://claude.dev/blog/safely-scaling-multi-agent-teams-with-fable-5-2/)里，我们把 Prove2Me 换成通用工具：git 和一个 SQL 数据库。团队怎么协调，由 Fable 5.2 的一个早期版本自己决定（图 5）。从上次证明的一部分接着做，团队完成得更快，输出 token 只用了三分之一。

![一段 30 小时运行的动画。数据库起初是空的。主智能体建起 announce、assign、notes、subtasks、landed 等一张张表。1000 个智能体组成的团队往表里写（红线从团队连到各表）、也从表里读（绿线从各表连回同一个团队）。到第 30 小时，写操作 36,612 次，读操作 311,734 次。notes 表最忙，写了 20,625 次、读了 177,177 次。](images/unhobbling-fig-05-flt-shared-database.png)

*图 5 — 在为 FLT 做形式化时，我们给了 Claude 一个数据库，但没告诉它该怎么用。主智能体建好表，1000 个智能体组成的团队往表里写（红色）、也从表里读（绿色）。*

### 窄工具

工具决定了 Claude 能采取哪些动作，也就塑造了它解题的方式。窄工具（narrow tools）对能力较弱的模型有帮助：某个具体动作变得好找、也好用。比如给 agent 一个消息工具，沟通方式就明确了。

可 Claude 越强，窄工具就越容易变成天花板——它能做什么，是由工具的开发者事先定下的。能力更强的模型更能用好通用工具：接口简单，Claude 一看就懂，用处却很宽。

在 [FLT](https://claude.dev/blog/safely-scaling-multi-agent-teams-with-fable-5-2/) 那项工作里，我们给 agent 的是一个共享 SQL 数据库，而不是消息工具。Claude 自己建了公告、任务分配、笔记、子任务和已完成工作这几张表（图 5）。

### 校准失当的子智能体

harness 还能通过切分工作来塑造 Claude 的解法。面对更早的模型，harness 有时会加上这样的结构：把上下文按预先定义好的子智能体角色切开，并且强制某些委派决策。

Claude 在上下文管理上变强了，[不用人吩咐就会自己委派给子智能体](https://platform.claude.com/docs/en/build-with-claude/prompt-engineering/claude-prompting-best-practices#subagent-orchestration)。在若干企业部署里我们[发现](https://claude.com/resources/articles/building-agents-when-to-fold-subagents-into-your-main-agent-loop)，单个 agent 用 skill 来管理自己的上下文，往往比预先定义好的一套专家子智能体做得更好。

在我们的客服台基准测试上，把「让专家可用」改成「强制 Claude 把事实核查交给专家」，每单成本上升了约 55%。专家会自己跑查询，而 Claude 往往还是把同一个订单又查了一遍（图 6）。

![一个 agent 循环：提示词里一句「必须委派」，让工作流向一个自己跑查询的专家 agent，同时 Claude 自己的查询照旧在跑。柱状图显示每单成本从没有强制时的 1.63 美分升到 2.52 美分。](images/unhobbling-fig-06-mandatory-delegation.png)

*图 6 — 在我们的客服台基准测试上，强制把事实核查委派给专家，相比同一套 harness 只提供专家、不作强制，每单平均成本高出约 55%。*

## 遮蔽或扭曲资源信号

要决定怎么解题，Claude 往往需要知道：自己有多少时间、能花多少、该使劲到什么程度。harness 可以把这些信号藏起来，也可以把它们扭曲掉（图 7）。

![从 Claude 到完成的三条路径。上限被藏起来，工作就被截断；上限可见但太小，Claude 提前收尾；上限可见且大小与工作相称，它才能做完。](images/unhobbling-fig-07-resource-signals.png)

*图 7 — 看不见的上限，Claude 没法据此规划；而上限定得太小，工作就会提前收尾。*

### 过小的 token 预算

harness 可以加结构来限制 Claude 的产出，比如固定的 token 预算。token 消耗因模型而异，为一个模型定的预算，放到另一个模型身上可能就不够用。

举个例子：思考会抬高每次请求的[输出 token 数](https://platform.claude.com/docs/en/models/opus-5-5/migration-guide)，而在 Claude Opus 4.8 及更早的 Opus 模型上，思考默认是关的；到了 Opus 5.5，它一直开着。

预算一旦小到不够用，Claude 就可能在活干完之前停下。在我们的客服台基准测试上，我们给 Claude 一个 6,000 token 的预算，让它处理一班 12 个工单，并把倒计时显示给它看。

没有任何机制强制执行这个上限，可倒计时一逼近，Claude 就停手了，写下一份没人接手的交接说明。每班最后五个工单它只解决了 41%；换成 40,000 token 的预算则是 100%（图 8）。

![一个 agent 循环：6,000 token 的倒计时随工具结果一起送达，Claude 写下一条没人接的交接说明。柱状图显示班末工单解决率掉了 59 个百分点，从 40,000 token 预算时的 100% 降到 6,000 token 预算时的 41%。](images/unhobbling-fig-08-undersized-token-budget.png)

*图 8 — 在我们的玩具级客服台基准测试上，一班 12 个工单只给 6,000 token 预算，90 个班末工单里只有 37 个被解决（41%）。同样的倒计时改从 40,000 token 起算，90 个则全部解决。班末指每班最后五个工单，共 18 个班次。*

### 没有时间感

harness 可以加结构来限制 Claude 能工作多久，比如超时限制。如果没个时钟显示已用时间与这个上限的关系，Claude 会误判自己干了多久：可能开始一件在超时前做不完的活，也可能明明还有时间复查却停手了。

只要 harness 把已用时间显示出来，Opus 5.5 [对它非常敏感](https://platform.claude.com/docs/en/build-with-claude/prompt-engineering/prompting-claude-opus-5-5#time-signals-for-multi-agent-harnesses)。这在管理子智能体时很有用——Claude 得决定怎么花掉分给自己的时间。有了时间预算，Claude 就能自己掌握节奏，让更多子智能体并行干活，从而更早收工。

### 强化词

更早的模型对指令的响应没那么灵敏。harness 于是加结构来激发 Claude 的投入，办法之一就是强化词（booster）：IMPORTANT、MUST、CRITICAL 之类。

此后 Claude 对系统提示词的[响应更好了](https://platform.claude.com/docs/en/build-with-claude/prompt-engineering/claude-prompting-best-practices#tool-usage)，你也可以用 [effort 参数](https://platform.claude.com/docs/en/build-with-claude/effort)来控制它投入多少。强化词如今只是一个次要的、未经校准的投入信号。在我们的客服台基准测试上，一句「每个工单都格外小心」，让它在退款类工单上多查了一次客户的退款历史，成本涨了约 11%（图 9）。

![一个 agent 循环：提示词里一句「格外小心」，多出一次退款历史检查。柱状图显示每单成本从没有强化词时的 1.59 美分升到 1.77 美分。](images/unhobbling-fig-09-booster.png)

*图 9 — 在我们的客服台基准测试上，一个要求 agent 对每个工单都格外小心的强化词，让每单成本平均上涨 11%。*

## 加结构与卸下结构

### 总体指引

以下是我们目前关于如何应对和避免这些反模式的指引。

**验证**

- [对完成的工作跑检查](https://claude.dev/blog/how-the-claude-code-team-thinks-about-verification/)，比对明确的完成标准。
- 把具体的验证失败回传给 Claude，并限制重试次数。
- 避免重复的验证指令，也避免在中间环节做质量复核。

**投入**

- 用 [effort](https://platform.claude.com/docs/en/build-with-claude/effort) 控制 Claude 投入多少。
- 避免强化词（IMPORTANT、MUST、CRITICAL）和脚本化的推理。
- 如果产出看着浅，先提高 effort，再考虑加指令。

**流程指引**

- 把目标、[目标背后的原因](https://platform.claude.com/docs/en/build-with-claude/prompt-engineering/claude-prompting-best-practices#add-context-to-improve-performance)和完成标准交给 Claude。
- 除非步骤顺序或完整性真的重要，否则不要规定步骤。
- 删掉过时的规则。
- 保留下来的规则，说明它什么时候适用、为什么适用。

**工具设计**

- 给 Claude 接口简单的通用工具（比如 shell 或 SQL）。
- 避免功能重叠、只干一件事的工具。
- 保留那些能守住边界的窄工具，或者经测试证明有用的窄工具。

**多智能体**

- 告诉 Claude [什么时候委派子智能体是值得的](https://platform.claude.com/docs/en/build-with-claude/prompt-engineering/prompting-claude-opus-5#controlling-subagent-spawning)。
- 避免强制委派。
- 让 Claude [按每一部分所需的上下文来切分工作](https://claude.com/resources/articles/building-agents-when-to-fold-subagents-into-your-main-agent-loop)。
- 避免固定的子智能体角色（比如照着组织架构图设的角色）。

**资源信号与持续工作**

- 把真实的时间上限和 token 上限告诉 Claude，让它据此规划。
- 说明是要尽快完成，还是把可用资源用足。
- 如果 Claude [提前停手](https://platform.claude.com/docs/en/build-with-claude/prompt-engineering/prompting-claude-fable-5-2)，就点名哪几类「停」要避免，但必要的审批要留着。
- 避免把资源上限定得比任务需求还小，但硬性上限要留着兜底。

### 怎么用上这些指引

这些指引我们还整理成了一个 [skill](https://github.com/anthropics/skills/tree/main/skills/claude-api)，可以在 Claude Code 里运行。要审计你的 Claude Code 指令——比如 `CLAUDE.md` 和各处 skill——先在终端里更新，然后在会话里运行：

```text
$ claude update
$ claude
> /doctor prompt-audit
```

如果是基于 [Claude Platform](https://platform.claude.com/) 自己搭的 harness，就在 agent 的工作目录里运行下面的命令，检查提示词、工具描述或 skill：

```text
$ claude update
$ claude
> /claude-api prompt-audit
```

也可以直接拿 harness 代码本身去查反模式：

```text
> /claude-api harness-audit
```

我们在客服台基准测试里一次埋一个反模式，一共埋了八个，然后对每一个跑对应的审计。平均下来，这些审计命令把每单成本降了约 23%（图 10）。这些反模式是我们自己埋的，所以请把这次的结果当作示例性的，别当结论。

![两张柱状图。埋入反模式时每单成本 2.23 美分，审计后 1.72 美分，下降 23%。准确率在埋入反模式时是 99.1%，审计后 99.9%，上升 0.8 个百分点。](images/unhobbling-fig-10-audit-results.png)

*图 10 — 在我们的客服台基准测试上，审计把每单成本降了约 23%，准确率上升约 0.8 个百分点。每根柱子是五个提示词反模式和三个 harness 反模式的平均值，每个都单独注入、单独测量。*

我们发现这些指引总体上是有用的，但未必适用于每一套 harness。想量出它对你那套的影响，就在采纳审计建议前后各跑一次评测，比较得分和成本。至于落在本文指引范围之外的问题，让 Claude 自己告诉你。

在无人值守运行里，给 Claude 一个工具，让它能报告任务或环境的问题：文件不在了、凭证不管用、某个工具失败却不报错。这些报告能暴露你本来会漏掉的 harness 问题。对于还没有这个工具的无人值守 harness，`/claude-api harness-audit` 会建议加上。如果你的项目会保存这些报告，审计就把它们当证据用。

随着 Claude 越来越强，这份指引和 harness 结构的「恰到好处」区间都会变。这些命令会跟着更新，把我们当前最好的指引固化进去，所以你可以一直用它们，把提示词和 harness 校准到 Claude 的能力水平。
