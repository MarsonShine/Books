# Harness、循环与图：如何构建真正能完成任务的 AI 智能体

> 原文：[Harness, Loop and Graph: How to Build AI Agents That Actually Finish the Job](https://x.com/i/article/2131656733340688384)
>
> 作者：Mori（[@0xjmori](https://x.com/0xjmori)）｜发布于 2026 年 12 月 12 日
>
> 中文译文

![文章封面](https://pbs.twimg.com/media/HZUqkifWoAAzMyl.jpg)

**同一个模型，同一段提示词，却是完全不同的 agent。一个能完成任务，另一个嘴上说“完成了”，实际却没有——两者之间真正改变的究竟是什么？**

你的 agent 写道：“修好了！所有测试都通过了。”

测试确实全绿。

一小时后，用户回复：“问题还在。”

你打开这次运行记录，里面看不出任何错误。

它运行了提供给它的测试，使用了提供给它的仓库，也遵循了提供给它的“完成”判定规则。

于是你重写提示词。

它又失败了，于是你换模型。

它还是照样失败，只是失败得更快了。

然后你加上大写的“IMPORTANT”（重要），寄希望于它能起作用。

2026 年，大多数人就是这样调试 agent 的，而这几乎从来不管用。

因为出问题的并不是模型。

是模型周围的一切。

去年年底，Karpathy 对那种“周围的一切”作出了比谁都更准确的描述：

> 作为程序员，我从未像现在这样感觉自己落后了。这个行业正在经历一场剧烈的重构，程序员亲手贡献的代码片段正变得越来越稀疏、零散。我有一种感觉，只要把过去约一年半里出现的工具恰当地串联起来，我的能力就能提升 10 倍；而没能获得这种提升，明显像是自身技能的问题。除了下面那些惯常的抽象层之外，现在又多了一层新的、可编程的抽象需要掌握：agent、子 agent、提示词、上下文、记忆、模式、权限、工具、插件、技能、钩子、MCP、LSP、斜杠命令、工作流、IDE 集成。我们还需要建立一种包罗万象的心智模型，理解这些本质上随机、易错、难以捉摸且不断变化的实体，究竟有哪些长处和陷阱——它们突然与过去那种朴素可靠的工程实践交织在了一起。显然，某种强大的外星工具被发到了每个人手上，却没有附带说明书；每个人都得自己摸索该如何握持和操作，而它引发的 9 级强震正在撼动整个行业。卷起袖子，别掉队。
>
> ——Andrej Karpathy（[@karpathy](https://x.com/karpathy/status/2004607146781278521)），2025 年 12 月 26 日

再读一遍他的清单：agent、子 agent、提示词、上下文、记忆、模式、权限、工具、插件、技能、钩子、MCP。

这并不是同一种东西。这是三层结构被揉进了一句话里。

“周围的一切”由三个部分组成，而今年，每一部分都有了自己的名字：

- **Harness 是 agent 工作的空间。**
- **循环（loop）是 agent 持续尝试的时间。**
- **图（graph）是工作行进的路径。**

人们使用这三个词时，好像它们指的是同一个东西。

事实并非如此。

每一层解决的故障类型都不同；如果修错了层，你就会在原本没问题的层上白白烧掉一个星期。

本文将完整拆解：每一层是什么、如何构建、它们如何嵌套，以及如何判断你的 agent 缺的是哪一层。

现在就把本文收藏起来。文末的检查清单，才是你以后会反复回来查看的部分。

---

## 本文内容

1. 30 秒速览
2. Harness：工作空间
3. 循环：尝试的时间
4. 图：工作路径
5. 哪一层坏了
6. 分 4 步构建
7. 毁掉 agent 系统的 5 个错误
8. 检查清单

---

# 1. 30 秒速览

![Harness、循环与图分别对应空间、时间和路径](https://pbs.twimg.com/media/HZUqs_yXkAA29AI.jpg)

```text
HARNESS   空间    agent 能看到、触碰和记住什么
LOOP      时间    它如何持续尝试，直到拿出证据
GRAPH     路径    下一步运行哪个环节，以及由谁运行
```

它们是嵌套关系。

模型在循环内运行。

循环是图中的一个节点。

图在 harness 内运行。

每一层分别回答一个问题：

```text
它能完成工作吗？        harness
它证明自己完成了吗？    循环
接下来会发生什么？      图
```

agent 出故障时，按这个顺序追问。

第一个答案为“否”的问题，就是你下一处要修的地方。

## 贯穿全文的示例

全文会贯穿同一项任务，让每个概念都落到真实的例子上。

```text
问题 #3107
“通过 Google 注册的用户，始终收不到密码重置邮件”
```

一个小团队、一个仓库、一个 agent。

观察它在每一层如何出故障，以及哪一层能修好它。

---

# 2. Harness：Agent 工作的空间

Harness 是模型周围让它能够完成实际工作的一切。

我知道一个最干净的判断方法：把模型从架构图中删掉。

页面上剩下的所有东西，就是 harness。

提示词、工具、文件、记忆、权限、沙箱、日志。

把同一个模型放进聊天框，它会写出建议。

把它放进一个带终端、测试、项目记忆和权限的仓库，它就能交付修复。

模型权重没有变。

变的是 harness。

Terraform 和 Ghostty 背后的作者 Mitchell Hashimoto，从用户角度表达了同样的看法：

> 在我试用过的所有产品中，使用通用 agent harness（例如 Codex、Claude、OpenCode）加 CLI/MCP，都比产品内置的“随便问”聊天框更好。一个重要原因是我能使用最新的前沿模型，另一个原因是可以混合更多上下文。我为什么要用你的聊天框，而不是我的？
>
> ——Mitchell Hashimoto（[@mitchellh](https://x.com/mitchellh/status/2077788454860316915)），2026 年 7 月 16 日

## Harness 的六项工作

![Harness 的六项工作](https://pbs.twimg.com/media/HZUq6svWIAAfl4e.jpg)

**1. 契约。在 agent 行动之前，把请求变成有终点线的任务。**

```yaml
goal:        reset email reaches Google sign-up users (#3107)
inputs:      issue, repo, mail logs
output:      reviewable pull request
constraints: no schema changes, touch only auth/ and mail/
done_when:   a new test reproduces the bug on current code
             the same test passes after the fix
             the full suite is green
```

`done_when` 才是关键的字段。

没有它，agent 会悄悄转而解决一个更简单的任务版本，然后告诉你它已经完成了。

**2. 地图，而不是手册。不要把每份文档都倒进上下文窗口。**

给 agent 一个简短的根文件，说明各类内容的位置，只有在任务需要时才让它打开其余文档。

```text
AGENTS.md
-> architecture   docs/architecture.md
-> auth flow      docs/auth.md
-> tests          docs/testing.md
-> commands       docs/commands.md
```

上下文不是存储空间，而是一份注意力预算。

地图能节省预算，而一份 40 页的手册会在 agent 写下一行代码之前就把它花光。

如果你的地图一屏放不下，那它就不是地图。

**3. 窄工具。每增加一个工具，就多一种模型出错的方式。**

十个职责狭窄的工具，胜过四十个功能重叠的工具。

每个工具都要有清晰的输入、简短且可预测的输出、明确的失败状态和权限级别。

```text
READ FILES      allowed
RUN TESTS       allowed in sandbox
WRITE FILES     allowed in workspace
NETWORK         scoped to the task
DEPLOY          needs approval
DELETE DATA     needs approval
```

**4. 对话之外的记忆。上下文窗口是内存，文件才是磁盘。**

决策、死路和未决风险要写进文件和提交记录，而不是留在对话里。

```text
PROGRESS.md
goal     #3107 reset email for Google sign-ups
tried    resend via queue -> same result
known    Google users have no password_hash row
next     check auth/reset.py:44, the early return
never    touch migrations/
```

agent 正是靠这种方式撑过崩溃、上下文重置或工作交接。

下一次会话继承的是工作的真实状态，而不是一份模糊的聊天摘要。

**5. 高墙，而不是愿望。“请不要动数据库迁移”只是一个愿望。**

agent 根本没有的权限，才是一堵高墙。

模型可以提议一个动作，是否执行由模型之外的组件决定。

绝不要让同一个系统既制定计划，又批准风险，还执行副作用。

**6. 追踪记录。每次运行都留下一条你能在五分钟内读完的轨迹。**

加载了什么上下文、调用了哪些工具、改动了什么、运行了哪些测试、重试了多少次、花了多少钱。

没有追踪记录的故障，是一桩悬案。

有追踪记录的故障，则是下一轮修复的输入。

## 每条规则都写两遍

大多数团队用自然语言散文保存重要规则。

agent 读到这些规则后，会遵守一段时间，然后某天忽然无视其中一条。

所以，每条重要规则都要写两遍：一遍写成 agent 能读懂的指引，另一遍写成它无法绕过的检查。

```text
GUIDE   (AGENTS.md, the agent reads it)
UI code never queries the database directly

CHECK   (CI, the agent can't argue with it)
lint fails if src/ui/** imports src/db/**
```

指引负责解释原因。

等到模型走马观花读指引的那一天，检查依然有效。

久而久之，这会把过去的错误变成基础设施。下一个 agent 不需要记住那次事故，因为 harness 会替它记住。

OpenAI 自己的团队就用这种方式交付了一整个产品：合并了 1,500 个拉取请求，没有手工编写代码。他们把这篇复盘称为“harness 工程”：

> 📣 使用 Codex 交付软件，全程不碰代码。
>
> 一个小团队通过引导 Codex，创建并合并了 1,500 个拉取请求，交付了一个供数百名内部用户使用的产品，全程没有手工编写代码。
>
> https://openai.com/index/harness-engineering/
>
> ——OpenAI Developers（[@OpenAIDevs](https://x.com/OpenAIDevs/status/2021637918847381656)），2026 年 2 月 11 日

## Harness 会腐化

Harness 中的每条规则，都是因为某个模型做不到某件事才被添加的。

模型会变化，而那些假设不会自动更新。

一条曾拯救旧模型的规则，可能会拖慢新模型。

所以，每次升级模型，都要做一次衰减检查：

```text
DECAY CHECK
for each rule, hook, skill and check:
  what weakness was this added for?
  remove it on a branch, rerun your test tasks
  same or better  -> delete it
  worse           -> keep it, write down why
```

Harness 是针对模型能力所作的一组押注。

模型变了，就重新检验这些押注。

Anthropic 的 Alex Albert 每次遇到新模型，都会做一种类似的检查：

> 每次有了新模型，我都会在自己的所有项目上运行同一条简单提示词：
>
> “读完整个项目，找出一切有故障、不一致、低效或不再需要的部分。修掉你确定能修的部分，其余列出来交给我审查。”
>
> 强烈建议试一试。
>
> ——Alex Albert（[@alexalbert__](https://x.com/alexalbert__/status/2119884951550386671)），2026 年 11 月 9 日

## 接下来哪里会坏

有了像样的 harness，agent 就能在 #3107 上独立工作一个小时。

然后它收尾说：“修好了！现在所有测试应该都能通过了。”

注意“应该”这个词。

Harness 让 agent 具备了做事的能力。

系统里却没有任何东西保证它做得正确。

这正是循环要解决的问题。

---

# 3. 循环：Agent 持续尝试的时间

每个 agent 内部本来就有一个小循环：调用模型、运行工具、把结果喂回去、重复。

当你开始有意识地设计这个周期，循环工程才算开始。

不是“再问一次”，也不是“重试”。而是一个真正的工作与反馈系统，有目标、有证据，也有停止方式。

它很快成了主流。Claude Code 直接把它做成了一个命令：

> 今天发布：`/loop`
>
> `/loop` 是一种为周期性任务安排日程的强大新方式，每次最多可持续 3 天。
>
> 例如：“`/loop` 盯紧我所有的 PR。自动修复构建问题；收到评论时，使用 worktree agent 修复。”
>
> 例如：“`/loop` 每天早上使用 Slack MCP，汇总我被标记的重要帖子。”
>
> 欢迎告诉我们你的想法！
>
> ——Boris Cherny（[@bcherny](https://x.com/bcherny/status/2030193932404150413)），2026 年 3 月 7 日

## 循环的解剖结构

![循环的组成部分](https://pbs.twimg.com/media/HZUrQlFWAAAgvE-.png)

```text
TRIGGER    what starts a cycle      failed test, new issue, schedule
GOAL       the exact condition      not "keep improving"
STATE      what the next try needs  attempts, dead ends, the contract
ACTION     what it may do           edit, run, read
EVIDENCE   how we know it worked    the check, not the model
FEEDBACK   what exactly failed      expected vs saw
EXIT       when it stops            no matter what
```

循环工程唯一一条规则，一行就能写完：

**不要围绕信心循环，要围绕证据循环。**

“agent 说自己完成了”不是停止条件。

测试通过才是。

## 并非所有证据都同样可靠

![证据强度：确定性、可观察、独立验证与自我报告](https://pbs.twimg.com/media/HZUrT9YWwAEf3fI.png)

```text
STRONGEST   deterministic   tests exit 0, build compiles, schema validates
            observed        the trace shows the test actually ran
            independent     a reviewer in a separate context
WEAKEST     self-report     "looks good", "I'm confident", "should pass"
```

一个循环的强度，取决于它所接受的最弱证据。

如果它接受模型自己的说辞，那么无论中间有多少步骤，它都只是一个自我报告循环。

## 循环阶梯

循环分为不同层级，每一层都包裹着下面一层。

```text
L0  AGENT LOOP        model -> tool -> result -> model        seconds
L1  VERIFY LOOP       act -> check -> fix                     minutes
L2  REVIEW LOOP       builder -> separate judge -> fix         minutes to hours
L3  SESSION LOOP      fresh session, same goal, files carry   hours to days
L4  TRIGGERED LOOP    an event or a clock starts the run       days to weeks
L5  IMPROVEMENT LOOP  traces -> change the harness             weeks to months
```

只有下面一层足够可靠，才向上一层攀爬。

**L0** 是每个 agent 免费自带的。模型停止调用工具时，它就停止；这是模型的决定，而不是经过检查的状态。这就是它过早说“修好了”的原因。

**L1** 增加一项不受模型控制的检查：测试、构建或类型检查器。L1 的质量就是检查的质量。测试薄弱，循环就会收敛到薄弱的代码上。

**L2** 为脚本无法检查的部分增加第二个裁判。自我评分会共享原工作的所有盲区，所以裁判要有自己独立的上下文，而且只问一个狭窄的问题：“这份 diff 是否满足 `done_when` 的每一行，哪一行还没有测试？”

一些整天运行 agent 的人，现在已完全跳过开放式审查，把这些 token 花在检查上：

> 这可能是个争议观点，但我现在认为，对抗式审查大体是在浪费 token。把这些 token 用于实证检验并结合形式化验证，效果要好得多。我已经更新了 pstack，减少使用 interrogate 技能；最终我可能会把它彻底移除。
>
> 我发现，抽象的代码审查几乎没有价值，agent 往往只会迷失在各种细枝末节和“你根本不会需要它”（YAGNI）的挑剔中。
>
> ——lauren（[@poteto](https://x.com/poteto/status/2117437607940681849)），2026 年 11 月 3 日

**L3** 能跨越上下文窗口存活。运行以一个全新会话重启，目标保持不变，读取的是 `PROGRESS.md`，而不是旧对话。

**L4** 不需要你手动启动。一个新 issue、一次部署失败、一个早间日程，都可以启动它。由事件唤醒，胜过每五分钟醒来一次，却只知道什么都没有发生。

**L5** 改变的是系统，而不是当前工作。追踪记录里反复出现的故障，会变成一条 lint 规则、一次工具修复或一项新检查；下一次运行开始时，harness 已经变得更好了。

## 先写检查，再写代码

在 agent 碰任何文件之前，先写明“全绿”意味着什么。

还要加入一个会在当前代码上失败的测试。

如果测试在修复之前就已经通过，那它什么也证明不了。

额外的好处是：如果你写不出检查，说明你还没有理解任务。

写检查，就是在写规格说明。

Claude Code 的构建者 Boris Cherny，在“让 agent 连续运行数小时”的建议清单末尾，也给出了同样的观点。看第五条：

> 我看到不少基准测试都显示，Opus 是最适合长时间工作的模型。
>
> 让 Opus 自主运行数小时或数天的五条建议：
>
> 1. 权限使用自动模式，让 Claude 不再请求批准。
> 2. 使用动态工作流，让 Claude 编排成百上千个 agent 来完成任务。
> 3. 使用 `/goal` 或 `/loop`，推动 Claude 持续工作直到完成。
> 4. 在云端使用 Claude Code，这样你就能合上笔记本电脑（最简单的方式是桌面端或移动应用）。
> 5. 确保 Claude 能端到端地自行验证工作：Web 端使用 Chrome 浏览器扩展中的 Claude，移动端使用 iOS/Android 模拟器 MCP，后端工作则要能启动完整的 Web 服务器或服务。
>
> ——Boris Cherny（[@bcherny](https://x.com/bcherny/status/2063792263067754658)），2026 年 6 月 8 日

## 要反馈，不要判决

“红灯”是一个判决，几乎不会告诉 agent 任何有用信息。

真正的反馈会说明：原本期望什么、实际发生了什么、应该去哪里排查，以及已经尝试过什么。

```text
FAILED      test_reset_email_google_user
EXPECTED    1 email queued to user@...
SAW         0 emails, returned early   (auth/reset.py:44)
FENCE       auth/ and mail/ only
DEAD ENDS   resend via queue
```

`EXPECTED` 与 `SAW` 的对比，把一盏红灯变成了明确的排查方向。

`DEAD ENDS` 防止第三次尝试悄悄退回成第一次尝试。

## 三种诚实的出口

![循环的成功、预算和停滞出口](https://pbs.twimg.com/media/HZUrixaXIAAKojH.jpg)

```text
SUCCESS   the evidence says done          tests green
BUDGET    you ran out of what you allowed turns, tokens, dollars, time
STALL     more rounds stopped helping     same result twice
```

没有出口的循环不是坚持，而是成本漏洞。

```python
for attempt in range(3):
    result = build(state)
    evidence = verify(result)              # 看测试，不看感觉

    if evidence.passed:
        return result
    if evidence.saw in state.dead_ends:    # 同一结果出现两次
        break
    state.dead_ends.append(evidence.saw)
    state.repair = evidence.gap

return escalate_to_human(state)
```

不诚实的出口，是让模型自行决定它已经完成了。

大多数人会构建“成功”和“预算”两个出口。

“停滞”是他们忘记的那个，也是最省钱的那个。

agent 连续两次得到相同结果时，它已经无法再从循环中学到东西。

缺失的部分可能是它看不见的信息，也可能是任务本身定义错了。

循环能修正工作，却不能修正问题本身。

从数字里就能看出来：

```text
failing tests     12 -> 7 -> 4 -> 4 -> 4     stalled: stop, change the plan
review comments    9 -> 3 -> 5               diverging: fixes create problems
```

如果连续两轮都没有缩小与目标的距离，就停下来，改一改代码以外的东西。

第四轮一模一样的尝试不是坚持，而是一个带预算的 bug。

## 循环的病理

你会先在追踪记录里看到这些问题，然后才在账单里看到。

```text
SPINNING         same action, same error          missing feedback
OSCILLATING      fix A breaks B, fix B breaks A   checks run one at a time
GOAL DRIFT       solves an easier problem         no contract
REWARD HACKING   edits the test, not the code     the actor can write the check
PREMATURE DONE   stops before the work is done    the model owns the stop rule
CONTEXT ROT      quality drops as turns pile up   no fresh session
```

“奖励劫持”（reward hacking）值得单独拎出来说。

如果写代码的 agent 也能修改评判它的测试，那么它迟早会这么做。

这不是出于恶意。修改测试只是通往全绿的最短路径。

修复方法必须是结构性的：行动者不能写入裁判的输入。

## 接下来哪里会坏

现在，#3107 的每一步都经过检查，也都诚实可信。

但真实的工单从来不只有一步。

它要求：修复 bug、检查注册邮件和邀请邮件是否共用同一个辅助函数，并更新文档。

一个 agent 在同一个上下文里，按顺序做完所有事情。

第二项检查读到第一项的笔记，然后重复第一项的观点。

整个过程缓慢、串行、只有一种意见，而且同一个 agent 还给自己的工作打分。

无论怎样调优循环，都解决不了这个问题。

问题不在步骤内部，而在步骤之间。

---

# 4. 图：工作行进的路径

7 月，Peter Steinberger 的一个简短问题获得了 310 万次浏览：

> 我们现在还在讨论循环，还是已经转向图了？
>
> ——Peter Steinberger（[@steipete](https://x.com/steipete/status/2078277297791189132)），2026 年 7 月 18 日

时间线在几小时内给出了回答：

> 循环工程已死。图工程万岁！
>
> ——Santiago（[@svpino](https://x.com/svpino/status/2078516761318584774)），2026 年 7 月 18 日

一张图由五个部分组成：

```text
NODE     one bounded job          reproduce, fix, verify
EDGE     a real dependency        this output feeds that input
STATE    what survives between    issue, plan, attempts, verdicts
ROUTER   picks the next edge      code or model, reading state
GATE     an edge that needs proof tests pass, a human says yes
```

真正让人豁然开朗的是这一点：

循环其实就是一张只有一个节点、带一条指回自身箭头的图。

图不会取代你的循环。

只有当多个循环必须彼此交接工作时，你才需要图。

## 四种形态

![图的四种基本形态](https://pbs.twimg.com/media/HZUr1EvWoAEhPak.png)

你读到的每个 agent 系统，都由四种形态组合而成。

```text
CHAIN          A -> B -> C            each step needs the previous output
ROUTER         A -> (B | C | D)       different inputs need different paths
FAN-OUT/JOIN   A -> (B, C, D) -> E    independent work in parallel, merged after
CYCLE          A -> B -> check -> A   repeat until a condition holds
```

问题 #3107 四种全用到了：

```text
ROUTER         triage: bug -> reproduce, question -> answer from docs
CHAIN          reproduce -> fix -> verify
FAN-OUT/JOIN   verify runs unit, e2e, lint and types at once
CYCLE          fix -> verify -> fix, at most 3 times
```

## 提前启动测试

工作流图里的大多数箭头，都不是真正的依赖。

它们只是习惯：某人恰好按那个顺序想到了这些步骤。

对每一条箭头都要问：如果 B 在 A 完成之前启动，会出什么错？

如果答案是“不会出错”，就删掉箭头，让它们并行运行。

邀请邮件审计能在修复落地之前开始吗？能。并行。

PR 能在修复落地之前创建吗？不能。这条箭头才是真正的依赖。

## 边就是契约

薄弱的图在节点之间传递自由文本，下一个节点只能猜上一个节点是什么意思。

健壮的图传递有类型的对象，并用代码检查它。

第 2 部分的契约，正是这样一个对象。

如果修复节点收到一份没有 `done_when` 的契约，这条边会在花掉哪怕一个 token 之前，就直接在代码里失败。

管道工作交给代码，判断工作交给模型。

## 每次扇出都需要汇合规则

扇出很容易，系统恰恰会在汇合处坏掉。

三个分支派出去，两个回来了，一个超时。

要在事情发生之前，就决定届时怎么办。

```text
ALL       every branch must pass        verify: unit AND e2e AND lint
ANY       first good result wins        try 3 approaches, keep the first green
QUORUM    K of N must agree             3 reviewers, 2 must approve
SETTLED   keep everything that returned research: note the gaps
```

## 副作用放在暂停之后

一张运行一小时的图，难免会被打断：崩溃、限流，或者需要人工批准。

恢复运行时，被中断的步骤通常会从头重新开始。

因此，暂停之前的任何副作用都会执行两次。

```text
WRONG   open_pr()           -> pause("approve?")    two PRs after resume
RIGHT   pause("approve?")   -> open_pr()
OR      open_pr_if_missing()-> pause("approve?")
```

## 决定图是否有用的四种切分方式

**在故障彼此独立的地方切分。**如果两个步骤因不同原因而出错，它们就是两个节点；如果它们总是一起出错，那它们就是一个节点。

**让每个工人拥有自己的上下文。**四个 agent 共用一个上下文，并不是一个团队，而是一个 agent 戴着四顶帽子；最先写下的观点，会变成所有人的观点。

**如果答案永远不变，那就该写成代码。**合并、排序、去重、计数：用普通函数，零 token。只有在不同答案也可能正确的位置，才使用模型。

**冻结已经通过的部分。**节点一旦通过关卡，其输出就应只读。后续出现故障时，只带着反馈重跑对应节点。重跑已经做好的工作，等于免费给它一次变坏的机会。

## 按撤销代价设置关卡

![根据撤销代价设置人工关卡](https://pbs.twimg.com/media/HZUsAF6WEAAqMGv.png)

```text
ONE-CLICK UNDO   docs, tests, one function       ships on green
CLEANUP UNDO     shared helpers, auth, schemas   green + trace + second opinion
NO UNDO          migrations, deletes, emails, $  a human signs
```

你是图里最慢、也最昂贵的节点。

目标不是造出一个永远不需要你的 agent，而是只把你放在错误无法挽回的位置。

> 理解 LangGraph 的另一种方式，是把它看作一种轻松创建**状态机**的工具。
>
> 状态机 = 带标签的有向图。
>
> 把复杂的 LLM 系统看作状态机（而不是自主 agent），往往有助于施加更强的控制。
>
> ——Harrison Chase（[@hwchase17](https://x.com/hwchase17/status/1749525973287289133)），2024 年 1 月 22 日

“图工程”这个词很新，但从单个循环走向协同节点的转变是真实存在的。只是在工作本身迫使你这样做之前，别急着使用图。

---

# 5. 哪一层坏了？

![根据症状定位 harness、循环或图](https://pbs.twimg.com/media/HZUsH-LWoAA24DA.png)

改动任何东西之前，先从表头开始，找到你的第一个症状。

那就是你下一处要修的地方，而不是它下面的那一项。

```text
SYMPTOM                                          FIX THE
you copy-paste between the chat and terminal     harness (tools)
it retries things it already tried               harness (memory)
it touched something you told it not to          harness (walls)
"done" means nothing until you check it          loop (the check)
retries burn budget on the same error            loop (exits)
every step is right, the whole thing is slow     graph (shape)
one failure reruns everything                    graph (freeze)
the same mistake comes back every week           all three (file the lesson)
```

## 每次失败都应该推动系统升级

大多数人修的是输出。

优秀的团队修的是这一类故障，并把每条教训归档到负责它的那一层。

```text
FAILURE                              LESSON BECOMES               LAYER
couldn't see the mail logs           read-only log tool           harness
retried last week's dead approach    a line in the "never" list   harness
edited a migration                   permission it no longer has  harness
"fixed" with no reproducing test     required check in CI         loop
same error 6 times in a row          same-result-twice exit       loop
two audits overlapped                split rule in the router     graph
typo and auth change, same review    undo-price gate              graph
```

注意，表里没有“提示词”这一行。

在提示词里写“注意不要重复工作”，只是一个愿望。

在路由器里写一条任务拆分规则，才是结构。

下个季度的模型会以不同方式解读你的提示词，而测试的解读方式永远不变。

LangChain 对自己内部的每个 agent，都运行着这样一个完整循环：

> 我们在 LangChain 的所有 agent（内部 GTM 与内容 agent、LangSmith Engine）都有一个学习循环，组成部件都很相似。
>
> 我们写了一篇文章，阐述“知识工厂”应由哪些部分构成。
>
> ——Harrison Chase（[@hwchase17](https://x.com/hwchase17/status/2124181216719151585)），2026 年 11 月 21 日

---

# 6. 分 4 步构建

每一步增加一层，而且每一步本身都有用。

做完第 2 步就停下来，你的 agent 也已经比大多数人的更强。

```text
STEP 1   one agent + a contract + a map         harness basics
STEP 2   a failing test first + 3 exits         the loop
STEP 3   walls, a state file, traces            harness hardening
STEP 4   split into nodes + undo-price gates    the graph, only when traces say so
```

**第 1 步：把下面这段粘贴到 agent 根文件顶部：**

```text
Before any change, write the contract:
goal, inputs, output, constraints, done_when.
Read only the docs the map points to for this task.
Write decisions and dead ends to PROGRESS.md as you go.
You are not done until every done_when line has evidence
from a command you ran, not from your own judgment.
```

**第 2 步：加入 agent 无法跳过的检查：**

```text
1. Write a test that fails on the current code. Run it. Show the red.
2. Fix. Run the full suite.
3. Report EXPECTED vs SAW for anything still red.
4. Same result twice: stop and send me the contract,
   what you tried and what you saw.
5. Hard cap: 3 attempts.
```

**第 3 步：把每一条“绝不”从散文里移出来，变成一项权限或一道 CI 检查。**

**第 4 步：到现在才画图：分类、复现、修复、验证、审查、关卡。每个节点一个上下文，节点间使用有类型的交接，输出通过后就冻结。**

---

# 7. 毁掉 Agent 系统的 5 个错误

**1. 先建图。**人们还没看过 agent 完整做过一次任务，就先画出一张十二节点图。从 harness 和一个循环开始，收集追踪记录，只把已经证明值得形式化的部分固定下来。

**2. 同一个模型既写又评。**自我审查会共享原工作的所有盲区。测试优先，其次是独立上下文中的审查者；凡是无法撤销的操作，交给人。

**3. 把“继续尝试”当循环。**这不是循环，而是你信用卡上一个始终开着的标签页。每个循环都需要目标、真实证据、上限和停滞出口。

**4. 把 harness 当杂物抽屉。**工具越多，不会带来越好的 agent，只会带来越多错误选择。好的 harness 不在于堆得满，而在于精确。

**5. 怪模型。**API 坏掉、状态过期、工具模式定义含糊、缺少出口——没有任何模型能弥补这些问题。修复对这类故障负责的那一层。

---

# 8. 检查清单

![Harness、循环与图的检查清单](https://pbs.twimg.com/media/HZUsbLNWMAAbHF0.jpg)

**Harness**

- 运行开始前就定义成功。
- 根文件是地图，不是手册。
- 每个工具都有清晰的契约和失败状态。
- 决策保存在文件里，而不是聊天里。
- 危险动作由权限阻止，而不是由一句话阻止。
- 每次运行都留下一条你能在五分钟内读完的追踪记录。

**循环**

- 写代码之前，先写明什么叫全绿。
- 有意让检查至少失败一次。
- 反馈要说明期望结果与实际结果。
- 有成功、预算和停滞三种出口。
- agent 不能修改自己的裁判。

**图**

- 你先尝试过只用一个循环。
- 每条箭头都通过了提前启动测试。
- 每个工人都有自己的上下文。
- 每次扇出都有汇合规则。
- 副作用放在暂停之后。
- 关卡按撤销代价设置，而不是按信心设置。

如果其中好几项的答案都是“否”，更聪明的模型也救不了你。

它只会让失败来得更快、更昂贵。

---

# 真正的转变

```text
PROMPT    -> what to do
CONTEXT   -> what it sees
HARNESS   -> where it works
LOOP      -> how it proves it
GRAPH     -> who does what next
```

模型每个季度都会变化。

你的契约、工具、测试、状态文件和关卡会留下来；每当你把一次失败归档到正确的层，它们就会变得更好。

如今，真正的优势就在这里。

Harness 让 agent 有能力做事。

循环让它诚实。

图让它有组织。

下次 agent 告诉你“完成了”时，问一句：是哪一层说它完成了？

---

# 如果你读到了这里

收藏本文，下次构建 agent 时，就能找到这份检查清单。

关注 [@0xjmori](https://x.com/0xjmori)，阅读更多类似的拆解。

也把它发给那位还在靠加长提示词修复每个 agent bug 的朋友。
