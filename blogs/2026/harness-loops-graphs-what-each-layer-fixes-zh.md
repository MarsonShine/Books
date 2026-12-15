# Harness、循环、图：每一层修复了什么，又破坏了什么

> 原文：[Harness, Loops, Graphs: What Each Layer Fixes and What It Breaks](https://x.com/i/article/2114299133674565632)
>
> 作者：m4lka（[@m4lkxx](https://x.com/m4lkxx)）｜发布于 2026 年 10 月 25 日
>
> 中文译文

![文章封面：Harness、循环与图，从聊天到学习的 7 个层级](images/harness-loops-graphs-layers-cover.jpg)

你并没有在“使用”你的 agent。

你就是它的循环。

它写，你读。

它说“做完了”，你去检查。

它弄坏了什么，你解释坏在哪里。

然后你再输入一遍。

几乎每一个所谓的“自主”系统，背后都有一个人在默默干着三件本该由系统来干的活：

- 给模型一个干活的地方
- 告诉它做得对不对
- 决定接下来做什么

这三件事各有名字。

Harness。循环。图。

大多数文章把它们并排摆在一起，像架子上的三件工具，而这正是它们让人觉得难以理解的原因。

它们不是一份任你挑选的菜单。

它们是一架梯子。

每一层的存在，都是因为下面那一层会以某种特定且可预见的方式出问题。

下面是这 7 个层级：每一层增添了什么、修好了什么，以及恰恰是哪种故障把你推上下一级。

全文只用一个例子：来了一份 bug 报告，agent 要修掉它并提交一个 PR。

---

## 30 秒速览

```
HARNESS  =  what the agent CAN do      ->  environment
LOOP     =  what is actually TRUE      ->  evidence
GRAPH    =  what happens NEXT          ->  authority
```

![三层总览：Harness 决定 agent 能做什么，循环决定什么才是事实，图决定接下来发生什么。图中多个循环节点汇入合并、关卡和 PR；下方标注 Harness 等于能力，循环等于诚实，图等于条理](images/harness-loops-graphs-layers-fig-01.png)

用它们搭出的梯子是这样的：

```
LEVEL 0   chat                 you are everything
LEVEL 1   harness: hands       it can act
LEVEL 2   harness: memory      it can continue
LEVEL 3   loop: the check      it can be wrong out loud
LEVEL 4   loop: feedback       it can get un-wrong
LEVEL 5   graph: shape         the work has the right form
LEVEL 6   graph: gates         mistakes stay small
LEVEL 7   learning             the same mistake never comes back
```

![梯子图：从“你”到 Harness、记忆、检查、反馈、形状、关卡，再到学习，每一次修复都会引出下一次故障](images/harness-loops-graphs-layers-fig-02.png)

---

## 第 0 级：对话

你把 bug 报告粘贴进去。

模型给出一个修复方案。

你把它复制到编辑器里，跑测试，把报错贴回去，再问一遍。

看看谁在干什么：

```
HARNESS   you      your hands run the code
LOOP      you      your eyes decide if it worked
GRAPH     you      your head decides what to do next
```

这个系统里，模型是唯一不用干重活的部分。

它是一个非常聪明的函数，而你是包在它外面的整个程序。

偶尔问一次，这没什么问题。

但凡是你要做第二遍的事，这就是灾难。

**哪里会坏：你。三件事的瓶颈全都是你。**

---

## 第 1 级：Harness——给它一双手

第一个修法显而易见：让 agent 能碰到真实世界。

Shell、文件访问、测试运行器、Git，任务需要的话再加一个浏览器。

关于 harness，我所知最干净的定义是：

把模型从你的架构图上删掉。

页面上还剩下的东西，就是 harness。

现在，agent 自己读仓库、改文件、跑测试。

不用再来回复制粘贴了。

但请注意 harness 到底是什么。

它不是“更多的工具”。

你每加一个工具，模型就多一种出错的选择。

十个职责单一、文档齐全的工具，胜过四十个功能重叠的工具。

给 agent 一个能完成任务的最小环境。

**哪里会坏：它会行动，却没有记忆，也没有墙。**

干了四十分钟后，上下文里塞满了测试日志。

上下文被压缩，agent 忘了自己已经试过哪个修法，于是又试了一遍。

而且它对所有东西都有写权限，包括那个它永远不该碰的配置文件。

---

## 第 2 级：Harness——记忆与墙

现在缺两样东西：能活过上下文窗口的状态，以及不依赖模型“表现良好”的限制。

**记忆放在模型之外：**

```
PROGRESS.md
  goal       fix #482: login redirect loop
  tried      reorder auth middleware  ->  still red
  known      only happens when the session cookie is expired
  next       inspect auth/refresh.py
  never      touch migrations/
```

再加上用 git 提交作为检查点，以及按引用传递产物，而不是粘贴整段对话记录。

上下文窗口是内存（RAM）。

Harness 是磁盘。

模型会忘，文件不会。

**墙，是即使模型犯了错也依然成立的一切：**

- 最小权限
- 隔离的 worktree 或沙箱
- 命令允许列表
- 硬性的 token 与时间预算

墙不是一条指令。

“请不要动数据库迁移”只是一个愿望。

agent 没有的权限，才是一堵墙。

现在 agent 可以连续工作一小时，崩溃后能恢复，也毁不掉任何重要的东西。

**哪里会坏：它最后交差时说**

“修好了！现在所有测试应该都能通过了。”

“应该”。

Harness 让 agent 有能力把事做成。

系统里却没有任何东西保证它做得对。

一个有能力却没有检查的 agent，只是让你更快地、更加自信地犯错。

---

## 第 3 级：循环——一个可能失败的检查

一个循环有四个动作：产出、检查、纠正、重复。

所有人都盯着“重复”。

唯一重要的却是“检查”。

没有一个真正可能失败的检查，“重复”就只是“重复犯错”。

并非所有证据都同样可靠，所以按“有多难伪造”给它们排序：

```
STRONGEST   deterministic   tests exit 0, schema validates, build compiles
            observable      the trace: did it really run the test, or just say so?
            independent     a reviewer in a separate context, with a separate prompt
WEAKEST     self-report     "I'm confident", "looks good", "no errors"
```

![证据阶梯：由强到弱依次为确定性证据、可观察证据、独立审查，最弱的是自我报告](images/harness-loops-graphs-layers-fig-03.png)

规则是：

**一项检查的强度，取决于它当作证据接受的东西里最弱的那一个。**

如果你的循环接受“模型说它做完了”，那它就是一个自我报告循环，步骤再多也一样。

现在，在 agent 写任何代码之前，先为我们的 bug 写出检查：

```
GREEN when
  a new test reproduces #482 and FAILS on the current code
  the same test PASSES after the fix
  the full suite is green
  the diff touches only auth/
```

看第一行。

一个在修复之前就已经能通过的测试，什么都证明不了。

检查必须有可能失败，而且你应该亲眼看它失败一次。

这里还有一个隐藏的好处。

如果你写不出这项检查，说明你还没弄懂这个任务。

写出检查，就是在写规格说明。

**哪里会坏：agent 失败，重试，然后用同样的方式失败六次。**

因为“红灯”不是反馈。

它是判决。

---

## 第 4 级：循环——能让结果收敛的反馈

判决只说“错了”。

反馈会说“错在这里，是这种错，而且这一招你已经试过了”。

它最简单的形式，就是 agent 的预期与世界实际所为之间的差距：

```
FAILED      test_expired_session_redirect
EXPECTED    302 -> /login
SAW         302 -> /dashboard      (auth/refresh.py:61)
FENCE       auth/refresh.py only
DEAD ENDS   middleware reorder
```

EXPECTED 和 SAW 把一盏红灯变成了一个方向。

FENCE 把下一次尝试限制在一个文件之内。

DEAD ENDS 是循环自身的记忆，这样第 3 次尝试就不会悄悄变回第 1 次。

然后是出口。没有出口的循环不是坚持不懈，而是成本漏洞：

```
EXIT when
  green                          ->  done
  the same SAW comes back twice  ->  stop and escalate
  budget spent                   ->  stop and escalate
```

中间那条规则最重要。

当 agent 连续两次得到完全相同的结果时，它已经无法再从这个循环中学到东西了。

再试也没有用，因为缺的不是努力。

缺的是 agent 看不见的某个东西，或者任务本身的方向就定错了。

循环能修正工作。

循环修正不了问题本身。

**哪里会坏：工作会变得非常出色——一次一个单元。**

但真实的工单上写的是：修复登录循环，检查另外两个服务是否用了同一个 refresh 辅助函数，并更新文档。

于是 agent 在同一个上下文里，一条线做下来。

它先修复，再审计 billing，再审计 admin，最后写文档。

admin 审计读到 billing 审计的结论，然后照抄一遍。

每一步都正确。

但整体缓慢、串行，而且只有一种意见。

再怎么调优循环也无济于事，因为问题不在任何一个步骤内部。

而在步骤之间。

---

## 第 5 级：图——工作的形状

一张图由三样东西组成：

```
NODE    one bounded job: one input in, one output out
EDGE    a real dependency: this output feeds that input
STATE   what survives between nodes
```

工作流里的大多数箭头都不是依赖。

它们只是习惯：某人碰巧按这个顺序想到了这些步骤。

所以对每一条箭头做一次“提前启动测试”：

**如果 B 在 A 完成之前就开始，会有什么坏掉？**

如果答案是“没有”，这条箭头就只是习惯，为它等待的每一秒都是浪费。

在修复落地之前就开始 billing 审计。会有什么坏掉吗？不会。

在修复落地之前就创建 PR 呢？会。这条箭头才是真的依赖。

下面是我们的工单重新组织后的样子：

```
                         -> FIX auth/refresh.py ------\
ISSUE #482  ->  SCOPE  ->  -> AUDIT billing -------------> MERGE -> GATE -> PR
                         -> AUDIT admin --------------/
                         -> UPDATE docs --------------/
```

有几个决策决定了这张图究竟是在帮忙，还是只是看起来很高级：

**在故障彼此独立的地方切分。**如果两块工作可能因为不同的原因出故障，它们就是两个节点。如果它们总是一起出故障，那就是一个节点。

**给每个工人独立的房间。**四个 agent 挤在同一个共享上下文里，不算一个团队。那是一个 agent 戴着四顶帽子，最先写下的那个观点会变成所有人的观点。

**问“答案是否相同”。**如果一个步骤每次看到相同的输入都应给出相同的输出，那它就是代码。合并、排序、去重、计数。模型该用在“换一个答案也可能对”的步骤上。

**在工作离开节点的地方设关卡，**而不是等到最后才设——到那时每个错误都已经和其他东西搅在一起了。

这两层是这样配合的：

**循环问的是“这一块对不对？”图问的是“这些块选对了吗？”**

两个你都需要。上面每一个 FIX 和 AUDIT 节点，内部都各自跑着一个第 4 级循环。

**哪里会坏：两件事，都是新问题。**

某一项审计失败，整批就得重跑。三个本来没问题的结果这次变得不一样了。不是更好，只是不一样，而现在它们全都需要重新检查。

而且所有通过关卡的东西都按同样的速度前进。文档里的一个错别字和对认证流程的一处改动，得到的是一模一样的对待。

---

## 第 6 级：图——关卡与回流路径

**冻结已经通过的部分。**

节点的输出一旦通过关卡，就变成只读。

下游的任何东西都不许重新打开它。

出了问题时，只有失败的那个节点带着反馈重跑，冻结的结果原封不动。

每一次重跑已经做好的工作，都是一次把它弄坏的新机会，而且你什么也换不回来。

**按撤销的代价设关卡。**

靠信心来把关，等于让模型给自己的考卷打分。

更好的问题是：如果这里是错的，把它撤回要付出多大代价？

```
ONE-CLICK UNDO   revert a commit         docs, tests, one function           ships on green
CLEANUP UNDO     fix what it touched     shared helpers, schemas, auth flow  green + trace + second opinion
NO UNDO          it already happened     migrations, deletes, sent emails, $  a person signs
```

![按撤销代价设关卡：一键可撤销的通过即发布，需要清理才能撤销的要求通过、加追踪记录、加第二意见，无法撤销的必须有人签字](images/harness-loops-graphs-layers-fig-04.png)

最后一档根本没有附带任何分数。

不是 0.95，也不是 0.99。

没有需要模型去攻克的数字，也就没有可以争辩的余地。

在前两档内部，按阶梯顺序阅读证据：先看测试，再看追踪记录，然后是第二意见，模型自己的信心排在最末。

**模型给这次改动贴标签。由代码决定这个标签能解锁什么。**

模型可以说“这次改动涉及 auth”。

而“auth”意味着一次批准还是两次，是在运行开始之前就写进代码里的。

**只在无法撤销的地方投入你的注意力。**

你是整张图里最昂贵、也最慢的节点。

把自己放在错误无法挽回的地方，别的地方都不用去。

在我们的例子里：文档改动自己就能发布，auth 修复要在 PR 上等你批准一次，而那两项审计，只要它们意见一致，你根本不用看。

**哪里会坏：它能正常工作了。**

然后到了下周，同一类 bug 又来了。

agent 第一次尝试就犯同样的错，白白用掉同样的两次重试，最后落到同一个修复上。

系统跑得很快，但在多次运行之间没有记忆。

你在花钱让它把同一课学第二遍。

---

## 第 7 级：系统在每一层上学习

大多数走到这一步的人，会往规划器上加一条反馈边，然后就停手了。

但每一种故障都属于某一层，而一条教训只有落到负责它的那一层上，才能真正留下来：

```
FAILURE                                      LESSON BECOMES               LAYER
agent could not see production logs          read-only log tool           HARNESS
retried a dead approach from last week       entry in the never list      HARNESS (memory)
"fixed" with no reproducing test             new required check           LOOP
billing and admin audits overlapped          new split rule               GRAPH
```

把教训放错层，它就变成了建议。

在提示词里写一句“注意不要重复劳动”，是一个愿望。

在拆分器里写一条拆分规则，才是结构。

而且教训是一条约束，不是一段日志。

你不是把上周的日志喂给下周的运行。

你喂给它的，是那些日志教会你的那一条规则。

第 7 级的检验标准很简单：

**同一类故障，不会让你付出两次代价。**

---

## 你在第几级？

```
SYMPTOM                                              MISSING LEVEL
you copy-paste between chat and terminal             1  harness: hands
the agent retries approaches it already tried        2  harness: memory
"done" means nothing until you check it              3  loop: the check
retries burn budget on the same error                4  loop: feedback
every step is right, the whole thing is slow         5  graph: shape
one failure means rework, everything needs you       6  graph: gates
the same mistake shows up every week                 7  learning
```

![症状对照：从在聊天与终端之间复制粘贴、重复尝试已有方案、“做完了”不查就不算数等症状，对应到缺失的层级](images/harness-loops-graphs-layers-fig-05.png)

从最上面开始，找到你的第一个症状。

那就是你的下一级。不是再往后那一级。

---

## 如何向上爬

你没法跳级。

十个没有检查的 agent 不会给你十倍的产出，只会给你十倍的收尾工作。

一个完美的循环，如果没有 harness，连跑测试的地方都没有。

但你要从中间开始设计。

在动手构建任何东西之前，先把第 3 级的检查写在纸上。

如果你能说清什么叫“全绿”，你就知道 harness 需要哪些工具来证明它，也知道图应该把关卡放在哪里。

如果你说不清什么叫“全绿”，哪一层都救不了你。

而且你不必爬到顶。

大多数任务在第 4 级就完成了。

只有当这一级的故障造成的代价超过构建下一级的成本时，才继续往上爬。

---

## 简短版

Harness 让 agent 有能力。

循环让它诚实。

图让它有条理。

学习让它比昨天更好。

跳过某一层，缺的那一块就成了你自己。

目标从来都不是一个不需要你的 agent。

而是一个只在恰当的位置、需要你出手一次的系统。

---

**如果这篇文章对你有用，请收藏它，留到你的 agent 说出“现在应该能通过了”的那一天。**

关注 [@m4lkxx](https://x.com/m4lkxx)，阅读更多关于 agent 系统如何真正运转的内容。

更短的笔记、新工具和我正在测试的方案，欢迎加入我的 Telegram：[t.me/m4lka4](https://t.me/m4lka4)
