# Harness、循环与图：如何构建真正能完成任务的 AI 智能体

> 原文：[Harness, Loop and Graph: How to Build AI Agents That Actually Finish the Job](https://x.com/i/article/2131656733340688384)
>
> 作者：Mori（[@0xjmori](https://x.com/0xjmori)）｜发布于 2026 年 12 月 12 日
>
> 中文译文

![文章封面](https://pbs.twimg.com/media/HZUqkifWoAAzMyl.jpg)

**模型和提示词都一样，为什么一个智能体能把问题修好，另一个却只会告诉你“修好了”？**

智能体向你报告：“修好了！所有测试都通过了。”你看了一眼测试结果，确实全都通过了。可一小时后，用户回了一句：“问题还在。”

你翻遍运行记录，也看不出哪一步出了错。智能体用的是你指定的代码仓库，跑的是你提供的测试，连判断任务是否完成的标准都是你定的。

你重写了提示词，没用。换了个模型，结果还是一样，只是这次更快就得到了错误的结论。最后，你在提示词里加了一句大写的“IMPORTANT”，希望它这次能上点心。

到了 2026 年，大多数人还在这样调试智能体，效果却微乎其微。原因就藏在那份看似正常的运行记录里。模型照着要求做了，可你为它准备的工作环境和验收流程，允许它在用户的问题依然存在时宣布完工。

去年年底，Karpathy 把程序员如今需要操心的这些事说得很透彻。

> 当了这么多年程序员，我从来没觉得自己落后这么多。整个行业的工作方式都在变，程序员亲手写的代码越来越少，也越来越零散。我总觉得，要是能把过去一年半左右涌现的工具用好、配合好，我的效率就能提高十倍。没能做到这点，怎么看都像是我自己本事还没跟上。
>
> 在我们熟悉的那些抽象层之上，现在又多了一层可以编程的东西要学。智能体、子智能体、提示词、上下文、记忆、模式、权限、工具、插件、技能、钩子、MCP、LSP、斜杠命令、工作流、IDE 集成……光会用还不够，还得弄明白它们各自擅长什么、容易在哪儿出错。它们的表现有随机性，会犯错，行为难以捉摸，还在不断变化。突然间，我们得把这一切和过去那些朴素可靠的工程方法结合起来。
>
> 就好像每个人都领到了一件威力惊人的外星工具，却没领到说明书。大家还在摸索该怎么拿、怎么用，它已经在整个行业引发了一场九级地震。撸起袖子，赶紧学吧。
>
> ——Andrej Karpathy（[@karpathy](https://x.com/karpathy/status/2004607146781278521)），2025 年 12 月 26 日

再看一眼他列出的智能体、提示词、记忆、权限、工具和钩子。要弄清它们怎么配合，可以从三个问题入手。今年，大家开始用三个词来区分这三层设计。

- **工作环境（Harness）** 决定智能体能看到哪些信息、能执行哪些操作、下次还能记得什么。
- **执行循环（Loop）** 决定每次尝试后怎样验证结果，失败后怎样调整，什么时候停下来。
- **工作流图（Graph）** 决定任务怎么拆分，哪些步骤可以同时做，谁要等谁的结果。

这三个词常被混用，可每一层要解决的问题都不同。找错了原因，你可能花上整整一周，把原本就能正常工作的那一层改个遍。

下面我会用同一个案例，讲清楚这三层怎么搭、怎么配合，以及出了问题该先查哪一层。文末还有一份检查清单，值得收藏起来，留着下次排查时用。

---

## 本文内容

1. 30 秒速览
2. 工作环境决定智能体能做什么
3. 执行循环决定何时重试、何时停止
4. 工作流图决定谁先做、谁接手
5. 出了问题，先查哪一层？
6. 分四步搭建智能体
7. 五个常见误区
8. 检查清单

---

# 1. 30 秒速览

![Harness、循环与图分别对应空间、时间和路径](https://pbs.twimg.com/media/HZUqs_yXkAA29AI.jpg)

```text
HARNESS   空间    agent 能看到、触碰和记住什么
LOOP      时间    它如何持续尝试，直到拿出证据
GRAPH     路径    下一步运行哪个环节，以及由谁运行
```

这三层可以套在一起。模型在循环中反复调用工具、查看结果。这样一个循环可以充当工作流图中的一个节点，整个工作流则在 Harness 提供的环境里运行。

排查问题时，也可以按下面的顺序问。

```text
它能完成工作吗？        harness
它证明自己完成了吗？    循环
接下来会发生什么？      图
```

先看智能体有没有完成任务所需的条件，再看它能不能证明任务已经完成。前两项都没问题，才需要查下一步该交给谁、流程怎么走。哪一项答不上来，就先查那一层。

## 贯穿全文的示例

假设你在一个小团队里维护一个代码仓库，手上只有一个智能体。今天，你把下面这张工单交给它。

```text
问题 #3107
“通过 Google 注册的用户，始终收不到密码重置邮件”
```

我们就跟着这封没送到的邮件，看看智能体会在哪些地方卡住，又该怎么解决。

---

# 2. 工作环境决定智能体能做什么

想知道 Harness 包括什么？试着把架构图里的模型擦掉。图上剩下的提示词、工具、文件、记忆、权限、沙箱和日志，都属于 Harness。

同一个模型，放在聊天框里，它能给你一些排查建议。让它访问代码仓库，给它终端、测试工具、项目记录和必要的权限，它就有机会直接交出修复方案。模型的权重没变，变的是它能拿到的信息和能动手做的事。

Terraform 和 Ghostty 的作者 Mitchell Hashimoto 从使用者的角度谈过同样的体会。

> 我试过不少产品。每次用 Codex、Claude、OpenCode 这类通用智能体工具，配上 CLI 或 MCP，体验都比用产品内置的“有问必答”聊天框好。一大原因是我能用上最新、最强的模型，另一个原因是我能把更多来源的资料放在一起用。我已经有自己的聊天框了，为什么还要用你的？
>
> ——Mitchell Hashimoto（[@mitchellh](https://x.com/mitchellh/status/2077788454860316915)），2026 年 7 月 16 日

## 搭建工作环境时要做好六件事

![Harness 的六项工作](https://pbs.twimg.com/media/HZUq6svWIAAfl4e.jpg)

**1. 先约定任务范围和验收标准。** 智能体动手前，先把用户的要求写清楚。它可以用哪些资料，能改哪里，最后要交付什么，怎样才算完成？

```yaml
goal:        reset email reaches Google sign-up users (#3107)
inputs:      issue, repo, mail logs
output:      reviewable pull request
constraints: no schema changes, touch only auth/ and mail/
done_when:   a new test reproduces the bug on current code
             the same test passes after the fix
             the full suite is green
```

最关键的是 `done_when`。对 #3107 来说，“现有测试全部通过”和“证明 Google 注册用户能收到重置邮件”是两件事。少了这项约定，智能体很容易做完前一件事就交差。

**2. 在仓库根目录放一份简短的文档索引。** 告诉智能体去哪里找资料，让它按需阅读。

```text
AGENTS.md
-> architecture   docs/architecture.md
-> auth flow      docs/auth.md
-> tests          docs/testing.md
-> commands       docs/commands.md
```

上下文窗口能放下几十页手册，并不意味着模型能同样关注其中的每个细节。读完四十页才开始写第一行代码，真正有用的线索很容易被淹没。作为入口，这份索引最好一屏就能看完。

**3. 让每个工具只负责一件明确的事。** 工具越多，模型选错的机会也越多。十个分工明确的工具，通常比四十个功能重叠的工具好用。

每个工具都要说明需要哪些输入、会返回什么、失败时如何识别、使用它需要什么权限。返回结果要简短，格式要稳定。

```text
READ FILES      allowed
RUN TESTS       allowed in sandbox
WRITE FILES     allowed in workspace
NETWORK         scoped to the task
DEPLOY          needs approval
DELETE DATA     needs approval
```

**4. 把进展记在对话之外。** 可以把上下文窗口想成内存，把文件想成磁盘。做了哪些决定，试过哪些办法、为什么没用，还有哪些风险没排除，都要写进项目文件或 Git 提交说明里。只记在聊天里，换个会话就可能丢了。

```text
PROGRESS.md
goal     #3107 reset email for Google sign-ups
tried    resend via queue -> same result
known    Google users have no password_hash row
next     check auth/reset.py:44, the early return
never    touch migrations/
```

拿这份 `PROGRESS.md` 来说，上一轮已经试过让队列重新发送邮件，用户还是收不到。排查时还发现，通过 Google 注册的用户没有对应的 `password_hash` 记录。接下来该查的是 `auth/reset.py` 第 44 行，看看程序会不会在邮件入队前就返回了。

这样，即使程序崩溃、上下文被清空，或任务转交给别人，接手的人也知道哪些办法已经试过、下一步该查哪里，省得再重发一次邮件。

**5. 用权限限制危险操作。** 你可以在提示词里写“请勿修改数据库迁移脚本”。要确保这条要求生效，就别给智能体写入迁移目录的权限。

模型可以提出操作建议，能不能执行由外部系统决定。尤其是会改变外部数据的操作，要把制定计划、审批风险和实际执行这三项职责分开。

**6. 留下一份五分钟内能看完的运行记录。** 记下智能体读了哪些资料、调用了哪些工具、改了什么、跑了哪些测试、重试了几次、花了多少钱。

有了这些记录，下次出错时就能从具体的一步开始查，少靠猜测。

## 每条重要规则都写两遍

很多团队只把规则写进文档。智能体起初会照做，直到某天漏看一条。重要的规则值得写两遍，一遍写成给智能体看的说明，另一遍写成它绕不过去的自动检查。

```text
GUIDE   (AGENTS.md, the agent reads it)
UI code never queries the database directly

CHECK   (CI, the agent can't argue with it)
lint fails if src/ui/** imports src/db/**
```

比如，文档解释为什么界面层不能直接查询数据库，持续集成（CI）则检查界面层有没有直接导入数据库模块。即便模型漏读了说明，检查也会拦住这次改动。

每次踩坑后都补上这样的检查，后来接手的智能体就用不着了解每一次事故的来龙去脉了。

OpenAI 的团队用这种方式交付了一个完整产品。他们在复盘中把这套做法称为 Harness 工程。

> 📣 用 Codex 交付软件，全程不用亲手写代码。
>
> 一个小团队指导 Codex 创建并合并了 1,500 个拉取请求（PR），为数百名内部用户交付了一款产品。整个过程没有手写一行代码。
>
> https://openai.com/index/harness-engineering/
>
> ——OpenAI Developers（[@OpenAIDevs](https://x.com/OpenAIDevs/status/2021637918847381656)），2026 年 2 月 11 日

## 模型升级后，旧规则还管用吗？

当初加一条规则，往往是为了弥补模型的某个短板。模型升级了，规则却会原样留下。过去帮了大忙的限制，如今可能只会拖慢进度。

所以，每次换模型，都值得逐条检查这些规则是否还有用。

```text
DECAY CHECK
for each rule, hook, skill and check:
  what weakness was this added for?
  remove it on a branch, rerun your test tasks
  same or better  -> delete it
  worse           -> keep it, write down why
```

回想当初为什么要加这条规则，然后在单独的分支上移除它，重跑同一组任务。效果一样或更好，就删掉它。效果变差，就保留它，并写下原因。这样才能知道，你对模型能力的判断是否还成立。

Anthropic 的 Alex Albert 每次拿到新模型也会做类似的检查。

> 每次有新模型出来，我都会在自己的所有项目里用同一条简单的提示词。
>
> “通读整个项目，找出所有出错、前后不一致、效率低下或已经用不上的地方。有把握的直接修好，其余的列出来给我看。”
>
> 强烈建议试试。
>
> ——Alex Albert（[@alexalbert__](https://x.com/alexalbert__/status/2119884951550386671)），2026 年 11 月 9 日

## 能动手修，怎么知道修好了？

现在，智能体已经能独立排查 #3107，忙上一个小时。最后它说：“修好了！现在所有测试应该都能通过了。”

留意这个“应该”。有了工具和权限，智能体确实能改代码了。可它到底跑没跑测试，改动有没有解决用户的问题？

这就轮到执行循环了。

---

# 3. 执行循环决定何时重试、何时停止

智能体本来就会反复做几件事。调用模型，执行工具，把结果交回模型，再决定下一步。

设计执行循环时，光让模型“再试一次”远远不够。你得先想好每一轮要达到什么目标，拿什么验证，失败后把哪些信息交给下一轮，以及什么时候必须停下来。

这套做法很快就普及了。Claude Code 甚至专门提供了一条命令来安排周期性任务。

> 今天推出了 `/loop`。
>
> 有了 `/loop`，你可以安排任务定期执行，一次最长可持续三天。
>
> 比如，“`/loop` 帮我盯着所有 PR。构建失败就自动修复。收到评审意见时，让智能体在独立的 Git 工作树里处理。”
>
> 又比如，“`/loop` 每天早上通过 Slack MCP，汇总提到我的重要帖子。”
>
> 欢迎告诉我们你的想法！
>
> ——Boris Cherny（[@bcherny](https://x.com/bcherny/status/2030193932404150413)），2026 年 3 月 7 日

## 设计一轮执行，要回答七个问题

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

什么会触发这一轮？目标是什么？上次试过什么？这次允许做什么？怎样验证结果？失败后要反馈什么？什么情况下必须停止？

最重要的原则只有一条。**让验证结果决定要不要继续。** 智能体说“我修好了”时，先看看能复现问题的那条测试通过了没有。

## 哪些证据更可靠？

![证据强度：确定性、可观察、独立验证与自我报告](https://pbs.twimg.com/media/HZUrT9YWwAEf3fI.png)

```text
STRONGEST   deterministic   tests exit 0, build compiles, schema validates
            observed        the trace shows the test actually ran
            independent     a reviewer in a separate context
WEAKEST     self-report     "looks good", "I'm confident", "should pass"
```

假设你规定智能体必须运行测试，却又允许它用一句“看起来没问题”结束任务。那它即使跳过测试也能交差。流程设计得再细，最终能保证什么，仍然取决于你肯接受的最低验收标准。

## 从一次工具调用到持续改进，循环有六个层次

内层循环负责眼前的一步，外层循环可以反复调用内层。先把当前这一层做可靠，再往外加。

```text
L0  AGENT LOOP        model -> tool -> result -> model        seconds
L1  VERIFY LOOP       act -> check -> fix                     minutes
L2  REVIEW LOOP       builder -> separate judge -> fix         minutes to hours
L3  SESSION LOOP      fresh session, same goal, files carry   hours to days
L4  TRIGGERED LOOP    an event or a clock starts the run       days to weeks
L5  IMPROVEMENT LOOP  traces -> change the harness             weeks to months
```

**L0，调用工具。** 这是智能体自带的循环。模型一旦决定不再调用工具，这一轮就结束了。此时可能连测试都没跑，它却已经说“修好了”。

**L1，自动验证。** 改完代码后，由模型控制之外的程序跑测试、构建项目或检查类型。检查能发现什么，循环才能帮你修正什么。现有测试漏掉了 Google 注册用户，跑再多次也发现不了 #3107。

**L2，独立审查。** 脚本查不出来的部分，请另一位审查者在独立的上下文里看。自己审自己的代码，很容易再次漏掉同一个问题。把问题问具体些，比如“这次代码改动满足了 `done_when` 里的每一项要求吗？哪一项还没有测试覆盖？”

有些每天大量使用智能体的人，干脆省去了漫无目的的审查，把这部分 token 用来做验证。

> 这个观点可能会有争议。我现在觉得，让智能体专门挑错做对抗式审查，多半是在浪费 token。用同样的 token 做实际测试，再配合形式化验证，效果好得多。我已经更新了 pstack，减少调用 interrogate 技能，以后可能会彻底去掉它。
>
> 我的体会是，脱离实际验证，光对着代码泛泛而谈，价值很小。智能体往往会纠缠于细枝末节，反复挑剔某个功能“以后根本用不上”（YAGNI）。
>
> ——lauren（[@poteto](https://x.com/poteto/status/2117437607940681849)），2026 年 11 月 3 日

**L3，跨会话接着做。** 上下文快用完时，开一个新会话。任务目标不变，新会话读完 `PROGRESS.md` 就能接着干，无须重读整段聊天。

**L4，按事件或时间启动。** 新工单、部署失败、每天早上的定时任务都能触发执行。能在事件发生时启动，就省得每隔五分钟查一次，结果大多数时候什么也没发生。

**L5，改进工作环境。** 翻看多次运行记录，找出反复发生的错误。该加静态检查规则就加，该修工具就修。这样一来，下一次任务刚开始，智能体就已经有了更好用的工具和检查。

## 先写检查，再写代码

动手改代码前，先说清楚哪些检查通过才算修好。尤其要补一条能在当前代码上复现问题的测试，亲眼看它失败一次。

如果修复前测试就能通过，修复后再通过一次也证明不了这次改动有效。写不出这样的测试，往往说明你还没弄清楚正确的行为到底是什么。把预期写成检查的过程，也是在把需求说清楚。

Claude Code 的开发者 Boris Cherny 谈到怎样让智能体连续工作数小时时，也提到了这一点。注意看第五条。

> 我看到不少基准测试都表明，Opus 最适合长时间执行任务。
>
> 想让 Opus 自主工作几个小时甚至几天，我有五条建议。
>
> 1. 把权限设置为自动模式，省去 Claude 反复请求批准的步骤。
> 2. 使用动态工作流，让 Claude 协调成百上千个智能体一起完成任务。
> 3. 用 `/goal` 或 `/loop` 让 Claude 持续工作，直到任务完成。
> 4. 在云端运行 Claude Code，这样你就可以合上笔记本电脑了。最方便的入口是桌面应用或手机应用。
> 5. 确保 Claude 能独立完成端到端验证。做 Web 开发时可以用 Claude 的 Chrome 扩展，做移动开发时可以用 iOS 或 Android 模拟器的 MCP 工具，做后端开发时则要能启动完整的 Web 服务器或相关服务。
>
> ——Boris Cherny（[@bcherny](https://x.com/bcherny/status/2063792263067754658)），2026 年 6 月 8 日

## 测试失败后，告诉智能体实际发生了什么

只告诉智能体“测试没过”，它还是不知道从哪儿查起。一份有用的反馈应该写清预期和实际结果、可能出错的位置、允许修改的范围，以及哪些办法已经试过。

```text
FAILED      test_reset_email_google_user
EXPECTED    1 email queued to user@...
SAW         0 emails, returned early   (auth/reset.py:44)
FENCE       auth/ and mail/ only
DEAD ENDS   resend via queue
```

这里预期有一封邮件进入队列（`EXPECTED`），实际却是零封（`SAW`）。程序在 `auth/reset.py` 第 44 行就返回了。既然邮件压根没入队，反复让队列重发又有什么用？

`DEAD ENDS` 这一栏就用来记下这些已经试过、没有解决问题的办法。这样到了第三轮，智能体也不会把第一轮的老办法当成新思路。

## 什么时候该停下来？

![循环的成功、预算和停滞出口](https://pbs.twimg.com/media/HZUrixaXIAAKojH.jpg)

```text
SUCCESS   the evidence says done          tests green
BUDGET    you ran out of what you allowed turns, tokens, dollars, time
STALL     more rounds stopped helping     same result twice
```

有三种情况该停。**验收通过**，可以交付。**用完预算**，已经达到轮次、token、费用或时间上限。**排查没有进展**，再试一次仍得到相同的结果。

下面这段代码最多尝试三次。一旦验证通过就返回结果，遇到重复的失败结果或用完次数，就把现场信息交给人处理。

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

让模型自己宣布完工，绕过了验证。很多人记得设置验收标准和预算上限，却漏掉了最能省钱的一项，也就是发现尝试不再奏效时及时停下来。

连续两次得到相同的失败结果，往往意味着当前做法已经提供不了新线索。也许智能体看不到关键日志，也许一开始就把问题定义错了。沿着原来的思路继续改代码，解决不了这些问题。

看看下面两组数字。

```text
failing tests     12 -> 7 -> 4 -> 4 -> 4     stalled: stop, change the plan
review comments    9 -> 3 -> 5               diverging: fixes create problems
```

第一组里，失败的测试从 12 个降到 4 个，随后连续两轮都卡在 4 个。第二组里，评审意见从 9 条降到 3 条，又回升到 5 条，说明修复可能引入了新问题。

连续两轮都没能更接近目标，就先停下来检查原来的假设、手头的信息和排查方案。照原样再跑一轮，只会多付一轮的钱。

## 从运行记录里识别六种常见问题

通常在账单涨起来之前，运行记录里就能看出苗头。

```text
SPINNING         same action, same error          missing feedback
OSCILLATING      fix A breaks B, fix B breaks A   checks run one at a time
GOAL DRIFT       solves an easier problem         no contract
REWARD HACKING   edits the test, not the code     the actor can write the check
PREMATURE DONE   stops before the work is done    the model owns the stop rule
CONTEXT ROT      quality drops as turns pile up   no fresh session
```

智能体可能一直重复同一个错误，修好 A 又弄坏 B，悄悄换了个更简单的目标，改测试来过关，提前宣布完成，或者随着对话越来越长，表现越来越差。

其中，“钻验收规则的空子”（reward hacking）尤其值得留意。如果写代码的智能体也能随意修改验收测试，碰到难修的问题时，它迟早会发现，放宽测试条件更容易让所有测试通过。

这和恶意无关。你把目标设成了“让测试通过”，它就找到了最省事的做法。要堵住这个漏洞，可以把用来验收的测试设为只读，让负责修复的智能体无法更改评分依据。

## 每一步都能验证，整项任务就能做好吗？

回到 #3107。现在我们能验证修复是否有效了，可工单里还有两件事。一个是查清注册邮件和邀请邮件是否共用同一个辅助函数，另一个是更新文档。

让同一个智能体在一段对话里依次做完这些事，既慢，又很难得到独立的判断。它做第二项检查时读到了自己先前的分析，很可能顺着原来的思路再得出一次相同的结论。最后，连审查也由它自己完成。

继续调整某一步里的重试逻辑，解决不了这些问题。接下来要考虑的是各个步骤之间怎么分工。

---

# 4. 工作流图决定谁先做、谁接手

7 月，Peter Steinberger 随口问了一个问题，获得了 310 万次浏览。

> 我们现在还在聊循环，还是已经开始聊图了？
>
> ——Peter Steinberger（[@steipete](https://x.com/steipete/status/2078277297791189132)），2026 年 7 月 18 日

几个小时后，就有人在 X 上接了这个梗。

> 循环工程已死，图工程万岁！
>
> ——Santiago（[@svpino](https://x.com/svpino/status/2078516761318584774)），2026 年 7 月 18 日

把任务里的每一步画成一个点，再用箭头标出步骤之间的依赖关系，就有了一张工作流图。要让它实际跑起来，需要弄清五个概念。

```text
NODE     one bounded job          reproduce, fix, verify
EDGE     a real dependency        this output feeds that input
STATE    what survives between    issue, plan, attempts, verdicts
ROUTER   picks the next edge      code or model, reading state
GATE     an edge that needs proof tests pass, a human says yes
```

**节点（Node）** 负责一项具体工作，比如复现问题。**边（Edge）** 连接有依赖关系的步骤，比如把复现问题的测试交给修复步骤。**状态（State）** 保存后面还要用的工单、计划、尝试记录和检查结果。

接下来走哪条分支，由**路由器（Router）** 根据当前状态决定。有些步骤必须满足条件才能继续，比如测试通过或有人批准，这样的条件就是**关卡（Gate）**。

这么看，最简单的循环也能画成一张图。只要画一个节点，再画一条指回它自己的箭头就行了。

原来的循环仍然有用。等到几个循环需要互相交接工作时，再把它们画进同一张图。

## 四种基本走法

![图的四种基本形态](https://pbs.twimg.com/media/HZUr1EvWoAEhPak.png)

常见的智能体工作流都可以用下面四种方式组合出来。

```text
CHAIN          A -> B -> C            each step needs the previous output
ROUTER         A -> (B | C | D)       different inputs need different paths
FAN-OUT/JOIN   A -> (B, C, D) -> E    independent work in parallel, merged after
CYCLE          A -> B -> check -> A   repeat until a condition holds
```

以 #3107 为例，四种都用得上。

```text
ROUTER         triage: bug -> reproduce, question -> answer from docs
CHAIN          reproduce -> fix -> verify
FAN-OUT/JOIN   verify runs unit, e2e, lint and types at once
CYCLE          fix -> verify -> fix, at most 3 times
```

- **分支选择**。先判断工单类型。遇到故障就去复现，遇到使用问题就查文档答复。
- **顺序执行**。先复现，再修复，最后验证。
- **并行执行后汇总**。验证时同时跑单元测试、端到端测试、静态检查和类型检查，再汇总结果。
- **循环执行**。验证失败就把结果交回修复步骤，最多尝试三次。

## 后一步能不能提前开始？

工作流图里有不少箭头，只是因为画图的人恰好按这个顺序想到了各个步骤。要判断箭头有没有必要，逐条问一句就够了。

**如果 A 还没做完，B 就开始了，会出什么问题？**

如果什么问题都没有，就去掉这条依赖，让两步同时进行。

比如，修复密码重置功能的同时，完全可以检查邀请邮件用了哪个辅助函数。可要提交一份包含修复代码的 PR，就得先有这份改动。这条依赖应该保留。

## 交接时，约定好要传哪些数据

上一步只留下几句自由发挥的文字，下一步就得猜它的意思。更可靠的办法是约定好字段和类型，让程序在交接时校验数据。

第 2 节写下的任务约定就可以作为这样的对象传递。假如修复步骤收到的任务缺少 `done_when`，程序当场就能发现，连调用模型的 token 都省了。

数据传递和格式校验交给程序，需要判断的地方再用模型。

## 并行任务只完成了一部分，怎么办？

同时启动三个任务很容易。难的是两个返回了结果，第三个超时了，接下来还能不能继续？拆分任务时就该定好汇总规则。

```text
ALL       every branch must pass        verify: unit AND e2e AND lint
ANY       first good result wins        try 3 approaches, keep the first green
QUORUM    K of N must agree             3 reviewers, 2 must approve
SETTLED   keep everything that returned research: note the gaps
```

比如，验证代码时可以要求全部检查通过（`ALL`）。同时试三种修复方案时，可以采用第一个通过验证的方案（`ANY`）。三人评审可以约定至少两人同意（`QUORUM`）。做调研时，可以等各分支结束后汇总已有材料，标明还缺哪些信息（`SETTLED`）。

## 任务恢复后，怎样避免重复创建 PR？

工作流跑上一个小时，中途可能遇到程序崩溃、请求限流，也可能停下来等人审批。恢复运行时，被打断的那一步往往会从头执行。

假如这一步先创建 PR，再暂停等审批，恢复时就可能又建一个 PR。

```text
WRONG   open_pr()           -> pause("approve?")    two PRs after resume
RIGHT   pause("approve?")   -> open_pr()
OR      open_pr_if_missing()-> pause("approve?")
```

可以把创建 PR 的操作放在审批之后。如果必须先创建，就先检查对应的 PR 是否已经存在。这样的操作即使重复执行，也只会创建一次。

## 怎么把任务拆成合适的节点？

**看哪些步骤可能单独失败。** 两步出错的原因不同，就拆开，方便单独重试。如果两步总是一起出错，可以放进同一个节点。

**让各个智能体独立判断。** 四个智能体共用同一段上下文，第一个写下的意见很容易影响另外三个。要听到独立的意见，就得给每个智能体单独的上下文。

**结果确定的工作直接写成函数。** 合并、排序、去重、计数，都可以用普通函数完成，不消耗 token。遇到需要权衡、可能有多个合理答案的问题，再交给模型。

**保留已经通过验证的结果。** 节点通过检查后，把输出设为只读。后续某一步失败，就把反馈交给出错的节点，只重跑那一步。重做已经完成的部分，反而可能引入新问题。

## 出错后越难补救，事前审核就要越严格

![根据撤销代价设置人工关卡](https://pbs.twimg.com/media/HZUsAF6WEAAqMGv.png)

```text
ONE-CLICK UNDO   docs, tests, one function       ships on green
CLEANUP UNDO     shared helpers, auth, schemas   green + trace + second opinion
NO UNDO          migrations, deletes, emails, $  a human signs
```

文档改错了，通常很容易撤回，检查通过就可以交付。改动涉及共用函数、身份验证或数据结构时，恢复起来更麻烦，最好再查看运行记录，请另一位审查者把关。发邮件、删数据、转账这类操作一旦执行，后果可能无法挽回，应该事先由人批准。

人工审批往往是整个流程中最慢、成本最高的一步。把人的精力留给那些一旦做错就很难补救的决定。

> 也可以这样理解 LangGraph，它让你很容易就能创建**状态机**。
>
> 状态机可以表示为一张带标签的有向图。
>
> 设计复杂的大语言模型（LLM）系统时，试着把它看成一个状态机。和把它看成一个自主行动的智能体相比，这种思路往往更容易让你控制系统的行为。
>
> ——Harrison Chase（[@hwchase17](https://x.com/hwchase17/status/1749525973287289133)），2024 年 1 月 22 日

“图工程”这个叫法很新。随着任务变复杂，单个循环确实可能逐渐发展成多个节点协同工作。等到任务真正需要这种分工时再引入图就好。

---

# 5. 出了问题，先查哪一层？

![根据症状定位 harness、循环或图](https://pbs.twimg.com/media/HZUsH-LWoAA24DA.png)

先别急着改系统。从上往下看这张表，找到第一条符合你实际情况的描述，先处理那一项。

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

如果你总要在聊天框和终端之间来回复制内容，先给智能体配好工具。它忘了上次试过什么，或改了不该改的文件，就去查进度记录和权限。这些都属于工作环境的问题。

如果每次听到“完成了”还得亲自再查一遍，或者同一个错误反复出现，一直耗到预算用完，就该检查执行循环里的验收标准和停止条件。

如果每一步单独看都没问题，合起来却很慢，甚至一处失败就得全部重来，再去查工作流图里的依赖关系和结果复用。要是同一个错误每周都出现，三层都值得重新检查。

## 这次修好了，下次怎样避免再犯？

眼前的错误当然要修。再多做一步，找出系统中哪个地方能拦住同类错误，把这次的教训落实到那里。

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

比如，智能体读不到邮件日志，就给它一个只读的日志查询工具。没写复现测试也能交差，就把这项检查加入 CI。两次排查做了重复的工作，就在分派任务时划清各自负责的范围。

留意一下，表里没有哪一项建议你加长提示词。写一句“注意不要重复工作”，还得靠模型自己理解怎么避免重复。把分工规则写进路由程序，任务分出去时就已经划好了范围。下个季度换个模型，它对同一句提示词的理解可能会变，自动检查的判定标准却能保持一致。

LangChain 也为每个内部智能体建立了这样的持续改进流程。

> 在 LangChain，我们给所有智能体都设计了一个学习循环，包括内部负责市场推广与销售（GTM）的智能体、内容智能体和 LangSmith Engine。这些循环的组成部分都很相似。
>
> 我们写了一篇文章，介绍这样的“知识工厂”应该包含哪些部分。
>
> ——Harrison Chase（[@hwchase17](https://x.com/hwchase17/status/2124181216719151585)），2026 年 11 月 21 日

---

# 6. 分四步搭建智能体

每做完一步，系统就能解决一类实际问题。即使只做到第二步，你的智能体也已经比大多数人的更可靠了。

```text
STEP 1   one agent + a contract + a map         harness basics
STEP 2   a failing test first + 3 exits         the loop
STEP 3   walls, a state file, traces            harness hardening
STEP 4   split into nodes + undo-price gates    the graph, only when traces say so
```

**第 1 步，写下任务约定，给出文档索引。** 从一个智能体开始，把下面这段指令放在仓库根目录的 `AGENTS.md` 开头。

```text
Before any change, write the contract:
goal, inputs, output, constraints, done_when.
Read only the docs the map points to for this task.
Write decisions and dead ends to PROGRESS.md as you go.
You are not done until every done_when line has evidence
from a command you ran, not from your own judgment.
```

它要求智能体先写清目标、输入、交付物、约束和验收标准，按索引查阅相关文档，随时记录决定和无效尝试。每一项验收标准都得有实际运行命令得到的结果作证。

**第 2 步，把验证设为必经步骤。** 先运行能复现问题的测试，确认它会失败。修复后跑完整套测试。还有失败项，就报告预期与实际结果。连续两次结果相同就停下来，把任务约定、尝试记录和观察结果交给人。总共最多尝试三次。

```text
1. Write a test that fails on the current code. Run it. Show the red.
2. Fix. Run the full suite.
3. Report EXPECTED vs SAW for anything still red.
4. Same result twice: stop and send me the contract,
   what you tried and what you saw.
5. Hard cap: 3 attempts.
```

**第 3 步，落实权限限制，保留进度和运行记录。** 逐条检查文档里写着“绝不能做”的事，用权限设置或 CI 检查把它们管起来。

**第 4 步，确实需要分工时再画工作流图。** 如果运行记录表明单个循环已经不够用，就把工单分类、复现、修复、验证和审查拆成节点。每个节点使用独立的上下文，按约定好的数据格式交接，保留已通过验证的结果。最后，按出错后的补救成本决定哪些操作需要审批。

---

# 7. 五个常见误区

**1. 一上来就画图。** 还没看智能体完整做过一次任务，就先画了十二个节点。先配好工作环境，跑通一个循环，看看运行记录里哪些步骤确实需要拆开。

**2. 让同一个模型写完再给自己打分。** 写代码时漏掉的问题，自己审查时也容易漏掉。先跑测试，再让审查者在独立的上下文里检查。无法撤销的操作交给人决定。

**3. 只说“继续试”。** 如果没规定怎样算成功、最多能花多少钱、多久没进展就该停，智能体就可能一直重试，费用也会一直涨。

**4. 把所有工具都塞进工作环境。** 功能相近的工具越多，智能体越容易选错。先弄清任务需要哪些能力，再给它配上分工明确的工具。

**5. 一出错就怪模型。** API 出了故障、进度记录过期、工具的参数定义含糊、循环没有停止条件，换模型都无济于事。先定位问题出在哪一层，再动手修。

---

# 8. 检查清单

![Harness、循环与图的检查清单](https://pbs.twimg.com/media/HZUsbLNWMAAbHF0.jpg)

**工作环境（Harness）**

- 开始前，是否已经写清楚怎样才算完成？
- 智能体能否通过根目录里的一页索引找到所需文档？
- 每个工具的输入、输出和失败时的表现是否明确？
- 换个会话后，能否从文件里查到之前的决定和试过的办法？
- 即使智能体漏读了提示词，权限设置还能拦住危险操作吗？
- 能否在五分钟内看完一次运行的关键记录？

**执行循环（Loop）**

- 写代码前，是否已经明确哪些检查必须通过？
- 修复前，是否亲眼看到新增的测试复现了问题？
- 检查失败时，反馈里是否写明预期和实际结果？
- 验收通过、预算用完或多次尝试没有进展时，循环都会停下来吗？
- 负责修复的智能体是否无法篡改验收标准？

**工作流图（Graph）**

- 是否先试过用一个循环完成任务？
- 对于每条依赖，能否说清后一步提前开始会有什么问题？
- 需要独立判断的智能体是否各有一份上下文？
- 并行任务遇到失败或超时时，是否知道该怎样汇总结果？
- 创建 PR 等操作是否放在暂停审批之后，或能保证重复执行也不会产生多份结果？
- 哪些操作需要人批准，是否取决于做错后有多难补救？

如果好几项的答案都是“否”，换个更强的模型很可能只会让同样的错误发生得更快，代价也更高。

---

# 真正改变的是什么？

```text
PROMPT    -> what to do
CONTEXT   -> what it sees
HARNESS   -> where it works
LOOP      -> how it proves it
GRAPH     -> who does what next
```

提示词告诉模型要做什么，上下文决定它能看到什么。再往下，你还要为它准备好工作环境，让它通过执行循环验证结果，用工作流图安排下一步由谁接手。

模型每个季度都在变，项目里的任务约定、工具、测试、进度文件和审批规则却能一直用下去。每次出错后，把教训写进相应的工具、检查或流程，下一次任务就能从中受益。长久积累下来的优势就在这里。

下次智能体说“完成了”，不妨追问一句：**这个结论是怎么得出来的？是模型自己觉得做完了，还是工作流里规定的验收检查真的通过了？**

---

# 如果你读到了这里

收藏这篇文章，下次搭建智能体时，就能随时翻到这份检查清单。

想看更多这样的分析，可以关注 [@0xjmori](https://x.com/0xjmori)。如果你身边有朋友每次遇到智能体出错都只想到加长提示词，也把这篇文章发给他吧。
