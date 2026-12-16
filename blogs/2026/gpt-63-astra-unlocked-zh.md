# 解锁 GPT-6.3 Astra：如何让每一条提示词都获得专家级输出（完整教程）

> 原文：[GPT-6.3 Astra Unlocked: How to Get Expert-Level Output on Every Single Prompt (Full Course)](https://x.com/i/article/2131763390485819392)
>
> 作者：Ricker（[@0xRicker](https://x.com/0xRicker)）｜发布于 2026 年 12 月 12 日
>
> 中文译文

![文章封面：解锁 GPT-6.3 Astra，如何让每一条提示词都获得专家级输出](images/gpt-63-astra-unlocked-cover.jpg)

模型变得更擅长听你的话了。这意味着，现在一条敷衍的提示词换来的，会是一个同样敷衍的结果——而且执行得非常忠实。下面讲的是如何写出专家想要的那种任务简报。

GPT-6.3 Astra 于 12 月 11 日发布。发布帖不到一天就突破了 1,400 万次浏览，时间线里塞满了赛车游戏、房屋漫游视频和 24 小时不间断的编程运行。

> 关注我的 Substack，获取最新的 AI 一手情报：
>
> [@0xMortyx](https://substack.com/@0xMortyx) https://substack.com/@0xMortyx

然后第二波帖子出现了。“它很懒。”“它把我的问题简化了。”“它无视了我一半的规则。”同一个模型，结果却天差地别。

在通读了 OpenAI 自己的提示词指南，以及那些把模型用到极限的人写下的最佳帖子之后，规律其实很简单。**大多数人仍然在用对付 6.2 的方式写提示词。**他们保留着为旧模型打的补丁式旧规则，交给它的是一项任务而不是一个标准，而且从不告诉它如何检查自己的工作。

> **Astra 不需要更长的提示词。它需要的是更高的标准、明确的受众，以及一种证明自己已经完成的方法。**

![OpenAI 的发布帖：GPT-6.3 Astra 可以构建过去必须拍摄的东西，涵盖视觉、专业工作与设计，并附有介绍视频](images/gpt-63-astra-unlocked-fig-01.jpg)

**本文将向你展示：**

- **6.3 究竟改变了什么，以及为什么这会让你的旧提示词失效**
- **一次 15 分钟的清理，删掉那些拖慢它的规则**
- **专家简报：一个适用于任何任务的 7 行结构**
- **如何让它提出异议，并修补它已知的弱点**
- **面向代码、设计、视频、文档和研究的 5 份实操手册**
- **既用上持久模式，又不烧光你的额度**
- **10 条提示词合集、它仍然会在哪里出问题，以及你的第一个晚间计划**

---

**00 - 模型**

## 6.3 究竟改变了什么

以下是简短版本，直接摘自 OpenAI 的发布材料和模型页面。

![GPT-6.3 Astra 规格速览：24 小时持久模式，105 万 token 上下文，12.8 万 token 最大输出，8 美元与 40 美元两档定价，支持音频和视频，速度为 GPT-6.2 Astra 的 3 倍](images/gpt-63-astra-unlocked-fig-02.jpg)

**大多数人读完那份清单就停下了。而对写提示词真正重要的那句话，藏在开发者公告里：它“更擅长理解你想要什么、遵循你的指令，并解释自己的工作”。**

![OpenAI Developers 的帖子：GPT-6.3 Astra 是用于编程、专业工作和设计的新旗舰模型，更擅长理解你想要什么、遵循指令并解释自己的工作](images/gpt-63-astra-unlocked-fig-03.png)

---

**01 - 清理**

## 先删掉你为 6.2 准备的拐杖

OpenAI 针对新模型发布的提示词指南，就是从这里开始的。拿出你现有的提示词，把关于格式、代码风格和前端设计的宽泛指令**一条一条**去掉，并在相同的任务上比较结果。只保留你的应用真正依赖的约定和输出格式。

换句话说，像“一步一步思考”“始终采用现代简洁的设计”或“做到极其简洁”这样的句子，都是给旧模型打的补丁。在 6.3 上，它们反而会给它限速。

![AGENTS.md 规则审计示例：把“每条命令前先思考”“始终使用现代简洁设计”等规则标为删除，把必须引用 docs/index.md 的规则改写为具体检查，把依赖位置等约定标为保留](images/gpt-63-astra-unlocked-fig-04.jpg)

这正是发布后传播最广的帖子之一所建议的做法。

![Eian 的帖子提醒：很多 AGENTS.md、规则、技能和记忆是为旧模型写的，保留它们只会拖累新模型，应针对新模型做一次彻底检查和迁移](images/gpt-63-astra-unlocked-fig-05.png)

```python
Prompt 1 · Rules audit 
run once per project
You're now running on GPT-6.3 Astra. Audit every instruction that shapes how you work here: global and project AGENTS.md, skills, saved memories, prompt templates.

Label each rule:
KEEP     a real convention this project depends on (formats, paths, APIs, naming, compliance)
CUT      a patch for an older model (generic style rules, "think step by step", "be concise")
REWRITE  good intent, bad wording. Rewrite it as a fact or a check, not a command.

Show me the table first. Change nothing until I approve.
Then run our last 3 real tasks with the old rules and with the new ones, and show me the difference.
02

```

中文版：

```
提示词 1 · 规则审计
每个项目运行一次
你现在运行在 GPT-6.3 Astra 上。审计每一条影响你在这里如何工作的指令：全局和项目级的 AGENTS.md、技能、保存的记忆、提示词模板。

给每条规则贴上标签：
保留（KEEP）    这个项目真正依赖的约定（格式、路径、API、命名、合规要求）
删除（CUT）     为旧模型打的补丁（泛泛的风格规则、“一步一步思考”、“保持简洁”）
改写（REWRITE） 意图是好的，措辞不对。把它改写成一条事实或一项检查，而不是一句命令。

先给我看表格。在我批准之前什么都不要改。
然后用旧规则和新规则分别运行我们最近 3 个真实任务，把差别给我看。
```

---

**02 - 框架**

## 专家简报

这是整个教程的核心思想。专家之所以能做出专家级的工作，并不是因为你告诉他们是专家。**而是因为他们知道这是给谁做的、在他们那个领域里“好”是什么样子，以及在交付之前如何检查它。**

所以，不要给 Astra 一项任务，而是给它一份简报。七行。每一行都堵上一个模型原本只能靠猜的缺口。

![专家简报的 7 个要素：结果、受众、标准、约束、证明、时间、判断，并附有各要素相对影响的示意](images/gpt-63-astra-unlocked-fig-06.jpg)

```
Prompt 2 · The Expert Brief 
use for anything
OUTCOME: [what exists when you're done, in one sentence]
AUDIENCE: [who uses it, what they know, what they'll do with it]
THE BAR: [what a top expert in this field would refuse to ship]
         References for the level I want: [2 or 3 examples]
CONSTRAINTS: [only the ones that would break something]
PROOF: before you show me anything, check it by [test / render / reread as the audience].
       Tell me what you checked and what you couldn't.
TIME: [Quick, I need this in 5 min] or [Take 30 min, I want it polished]
JUDGMENT: if my approach is wrong, say so before you start.
          If your reasoning still holds after my reply, defend it.
```

七行的中文版，字段与上面英文逐行对应：

```
专家简报（The Expert Brief）
适用任何任务
成果（OUTCOME）：用一句话说明做完时会存在什么
受众（AUDIENCE）：[谁来用它、他们已经知道什么、他们会拿它做什么]
标杆（THE BAR）：[这个领域的顶尖专家会拒绝交付什么]
      我希望达到的水平的参考：[2 到 3 个例子]
约束（CONSTRAINTS）：[只写那些一旦被打破就会出问题的事项]
证明（PROOF）：在给我看任何东西之前，先用 [测试 / 渲染 / 以受众身份重读] 检查一遍。
      告诉我你检查了什么，哪些没能检查。
时间（TIME）：[快，我 5 分钟内要] 或者 [可以花 30 分钟，我要打磨过的版本]
判断（JUDGMENT）：如果我的做法是错的，在开始之前就说出来。
      如果你的推理在听完我的回复之后依然成立，就坚持它。
```

这七行里有两行直接来自源头。OpenAI 的指南建议告诉模型它可以表示不同意，用的正是这句话：**“如果你的推理在听完我的回复之后依然成立，那就坚持它。”**而 TIME 那一行来自 Codex 团队的一位成员。

![Tibo 的帖子：GPT-6.3 Astra 对基于时间的约束响应良好，可以告诉它“两分钟内要”或者“可以花二十分钟，我想要非常打磨的效果”](images/gpt-63-astra-unlocked-fig-07.png)

最被低估的一行是 THE BAR。“做一个落地页”得到的是所有落地页的平均水平。而“一个看起来像收费 4 万美元的工作室做出来的页面，而不是模板”，得到的就是另一种东西了，因为现在模型知道你要的是它能力范围里的哪一端。

---

**03 - 弱点**

## 让它提出异议（并修补它已知的缺陷）

目前最好的评测来自 Matt Shumer，他说自己在一周内花了 4,500 亿 token 来测试它。请仔细读后半部分。那份清单就是你的提示词检查表。

![Matt Shumer 的评测：一周内用 4,500 亿 token 测试 GPT-6.3 Astra，列出了优点、缺点，以及推荐用法：让 Opus 5.5 管理 6.3 的工人](images/gpt-63-astra-unlocked-fig-08.jpg)

清单上的每一个缺陷，都对应着一行可以加进提示词的话。这就是说“6.3 很懒”的人和从它那里得到专家级作品的人之间的区别。

![缺陷与对应的修复语句：不推就不动、丢失目标、简化问题、纠结细枝末节、写作需要编辑、过度分享敏感信息](images/gpt-63-astra-unlocked-fig-09.jpg)

第三行最重要，OpenAI 也是这么说的。对于无人监督的任务，指南要求你定义结果如何被验证，让模型尝试不同的方法，并且在它用另一种结果替代之前先与你确认。**这就是针对“它解决了一个更容易的问题，然后宣称做完了”的官方修复方案。**

```
Prompt 3 · The critic pass 
paste after any first draft
Stop. Review what you just made as the harshest expert in [field] would.
List the 5 things they would flag, ranked by how much each one hurts the outcome.
Fix the top 3. For the rest, tell me if they're worth fixing.
Then show me v2 and one line on what changed.
```

中文版：

```
提示词 3 · 批评环节
粘贴在任何初稿之后
停下。以 [领域] 里最严苛的专家身份，审视你刚刚做出来的东西。
列出他们会指出的 5 个问题，按每个问题对结果的伤害程度从大到小排序。
修掉前 3 个。其余的，告诉我是否值得修。
然后给我看 v2，并用一行说明改了什么。
```

---

**04 - 实操手册**

## 按任务类型获得专家级输出

专家简报是骨架。随任务变化的，是“标准”和“证明”各自的含义。下面先是一张速查表，然后是每种任务的一份现成简报。

![按任务类型定义“证明”：代码看测试通过，设计看两张截图，视频看每个场景的静帧，文档看读者的三个问题，研究看来源引用](images/gpt-63-astra-unlocked-fig-10.jpg)

### 代码 - 让它先读再写

Astra 是 OpenAI 迄今最好的编程模型。OpenAI 称，在 Terminal-Bench 4.1 上，它击败了所有参与对比的模型，而每个任务的估算成本约为 Opus 的三分之一。它的失败模式不在于能力，而在于它对仓库的理解是错的，却仍然一股脑往前冲。所以，先让它解释当前的系统，再把“完成”定义成一条命令就能确认的东西。

![owen 的帖子：恳请所有人在自己的项目上运行一条提示词，让模型回顾为该项目写过的所有提示词和完整记录，并整理出一份主提示词](images/gpt-63-astra-unlocked-fig-11.png)

```
Prompt 4 · Code brief
OUTCOME: [feature] working in this repo for [user].
Before writing code, read the relevant modules and explain in 5 lines how this works today.
THE BAR: what a staff engineer would merge. Smallest diff that solves the real problem.
No drive-by refactors. If the clean fix needs one, propose it, don't sneak it in.
PROOF: done means [test command] passes and [manual check] behaves like [expected].
FINISH WITH: what changed, what you verified and how, what you did NOT verify.

```

中文版：

```
提示词 4 · 代码简报
成果：[功能] 在这个仓库里为 [用户] 正常工作。
写代码之前，先阅读相关模块，用 5 行说明它目前是如何工作的。
标杆：一位资深工程师（staff engineer）会合并的版本。用最小的 diff 解决真正的问题。
不要顺手重构。如果干净的修法确实需要一次重构，提出来，别偷偷塞进去。
证明：“完成”意味着 [测试命令] 通过，并且 [手动检查] 的表现符合 [预期]。
结束时汇报：改了什么，验证了什么、怎么验证的，以及哪些没有验证。
```

### 设计 - 先定系统，再动手构建

设计品味是人们反馈中提升最大的一项。OpenAI 说 6.3 能产出更漂亮的布局、间距和排版，Lumina 则称它是“迄今为止最擅长 3D 的模型”。

![Lumina 的帖子：GPT-6.3 Astra 的 3D 能力遥遥领先，声音处理无可挑剔，设计品味终于修好了；附有一张赛车游戏的画面](images/gpt-63-astra-unlocked-fig-12.png)

想让你自己的工作也达到这个水平，别只要求“做一个好看的设计”，而是要它先确定一套设计系统，然后让它在两种屏幕尺寸下审视自己的输出。模型能看懂截图，所以要利用这一点。

```
Prompt 5 · Design brief
OUTCOME: [page / app screen] for [audience]. Its one job: [the action you want].
THE BAR: looks like a top studio made it, not a template. References for feel: [2-3 sites].
No generic hero, no gradient blobs, no stock icon grid.
First, decide the type scale, spacing system and palette. Show me in 6 lines, then build.
PROOF: render at 390px and 1440px, screenshot both, list 5 things a senior designer
would flag, fix them, then show me.
```

中文版：

```
提示词 5 · 设计简报
成果：面向 [受众] 的 [页面 / 应用界面]。它唯一的任务：[你希望用户完成的动作]。
标杆：看起来像顶尖工作室做的，而不是模板。感觉上的参考：[2 到 3 个网站]。
不要千篇一律的 hero 区，不要渐变色团，不要现成图标网格。
先确定字号阶梯、间距系统和配色。用 6 行给我看，然后再动手构建。
证明：在 390px 和 1440px 下渲染，分别截图，列出资深设计师会指出的 5 个问题，
修好它们，再拿给我看。
```

### 视频 - 先描述运动，再检查画面

这是新的前沿。6.3 能直接感知运动和声音，所以它能看到自己渲染出来的东西。a16z 的 Justine Moore 说，它是唯一通过了她房屋漫游测试的模型，而其中第 3 点最重要。

![Justine Moore 的帖子：她给模型一个 Zillow 链接并要求生成带音频的房屋漫游视频，6.3 是唯一做成的模型；模型会多次审查并修正自己的作品](images/gpt-63-astra-unlocked-fig-13.jpg)

OpenAI 的指南里有一节讲代码驱动的动画，与此一致：描述你想要的运动，把 WebGL 或 Blender 这类工具当作示例而不是硬性要求，并让模型检查帧与帧之间的运动，而不只是单张静帧。

```
Prompt 6 · Video brief
OUTCOME: a [length] [type] video about [topic] for [platform], with narration.
Before building, describe each scene's motion: what moves, how fast, where the eye goes.
Use whatever renderer fits. WebGL, canvas or Blender are options, not requirements.
THE BAR: narration lands on the visual it describes. No dead frames, no jitter.
PROOF: export stills at every scene boundary and mid-scene, watch the full cut,
check motion between frames, list what looks wrong, fix it, then deliver.

```

中文版：

```
提示词 6 · 视频简报
成果：一条关于 [主题] 的 [时长] [类型] 视频，面向 [平台]，带旁白。
开始制作之前，描述每个镜头的运动：什么在动、多快、视线被引向哪里。
用什么渲染器合适就用什么。WebGL、canvas 或 Blender 是选项，不是硬性要求。
标杆：旁白恰好落在它所描述的画面上。没有死帧，没有抖动。
证明：在每个场景边界和场景中段导出静帧，完整看一遍成片，
检查帧与帧之间的运动，列出看起来不对的地方，修好，再交付。
```

### 文档 - 为一个读者而写

Matt 的评测说写作“大有改进”，但“常常需要大量编辑”。修法在 OpenAI 指南的“为他人写作”一节里：点明受众和目的，把内部的推敲过程排除在面向用户的文字之外。OpenAI 早先的指南也用大白话讲过同样的道理：答案先行，使用平实的英语，段落要短，给出具体例子。

```
Prompt 7 · Docs and professional work
OUTCOME: [memo / model / report] for [reader], who will use it to [decision].
AUDIENCE: they know [x]. They don't know [y]. They have 3 minutes.
THE BAR: lead with the answer. Plain English, short paragraphs.
Every claim tied to a number or a source.
Keep your working out of the final text: no "I considered", no internal notes.
PROOF: reread it as [reader] and list the 3 questions they'd still ask.
Answer them in the doc, then hand it over.
```

中文版：

```
提示词 7 · 文档与专业工作
成果：给 [读者] 的 [备忘录 / 模型 / 报告]，他们会用它来做 [决策]。
受众：他们懂 [x]。他们不懂 [y]。他们只有 3 分钟。
标杆：把答案放在开头。用平实的语言，段落要短。
每条论断都对应一个数字或一个来源。
把推敲过程留在正文之外：不要出现“我考虑过”，不要出现内部备注。
证明：以 [读者] 的身份重读一遍，列出他们仍然会问的 3 个问题。
在文档里回答这些问题，然后再交给我。
```

### 研究 - 让它亮出自己的把握程度

Astra 拥有 105 万 token 的上下文窗口，能一次装下整整一摞报告。风险在于得到一份把强来源和弱来源混在一起的、语气自信的总结。要求它为每条论断标注把握程度，并把分歧摆出来。

```
Prompt 8 · Research brief
QUESTION: [question]. I'll use the answer to [decision], so I care most about [criteria].
Primary sources first. For every claim: the source and your confidence (high / medium / low).
Where sources disagree, show both and say which one you'd bet on and why.
TIME: take 20 minutes. I prefer complete over fast.
```

中文版：

```
提示词 8 · 研究简报
问题：[问题]。我会用这个答案来做 [决策]，所以我最看重 [标准]。
优先使用一手来源。对每条论断都注明：来源，以及你的把握程度（高 / 中 / 低）。
来源之间存在分歧时，把双方都列出来，并说明你会押注哪一方、为什么。
时间：花 20 分钟。比起快，我更看重完整。
```

---

**05 - 持久模式**

## 连续运行 24 小时，又不烧光你的额度

持久模式是人人都想试、大多数人却会用浪费的功能。它让 Astra 可以在同一个请求上连续工作长达一天，探索更多方法，并通过反复实验不断改进。

![OpenAI 的帖子介绍持久模式：模型可以在一个请求上花更多时间，甚至超过一天，用来探索更有野心的方法并反复实验改进；附有 KernelGen 1P 得分随延迟变化的图表](images/gpt-63-astra-unlocked-fig-14.jpg)

看看这张图是靠什么成为可能的：**一个分数**。持久模式要起作用，前提是模型能衡量第 14 次尝试是否胜过第 13 次。你给它一句“做得更好”，它就会花上几个小时打磨那些无关紧要的地方。你给它一个数字，它就会往上爬。

![一次成功的持久运行时间线：先确定简报和分数，第 1 小时已尝试两种方法，第 6 小时保留最优方案并记录失败方案，第 12 小时分数从 0.74 升到 0.81，第 15 小时提前完成](images/gpt-63-astra-unlocked-fig-15.jpg)

每 60 秒更新一次的节奏，同样来自 OpenAI 的指南。它能让你在长时间运行中始终掌握进展，又不用模型为每一次工具调用做解说。

```
Prompt 9 · Persistent run
PERSISTENT RUN
OUTCOME: [what exists at the end]
DONE WHEN: [measurable: all 40 tests pass / eval.py ≥ 0.8 / renders at 60fps]
BUDGET: stop at [N] hours or when done, whichever comes first.
EXPLORE: try at least 2 approaches before committing.
Log what you tried and why it lost in PROGRESS.md.
UPDATES: a short progress update roughly every 60 seconds while I'm watching.
NEVER SUBSTITUTE: if the outcome turns out impossible, stop and tell me.
Don't ship a smaller version as if it were the real one.
```

中文版：

```
提示词 9 · 持久运行
持久运行
成果：[结束时会出现什么]
完成条件：[可衡量：全部 40 个测试通过 / eval.py ≥ 0.8 / 以 60fps 渲染]
预算：到 [N] 小时或完成即停，以先到者为准。
探索：定稿之前至少尝试 2 种方法。
把尝试过的做法以及落败原因记录在 PROGRESS.md 中。
更新：在我旁观时，大约每 60 秒给一次简短的进度更新。
绝不以次充好：如果结果证明无法实现，停下来告诉我。
不要把缩水版当成真正的成果交付。
```

---

**06 - 直接复制**

## 10 条提示词合集

第 1 到第 9 条提示词已经在上面了。下面是第 10 条，再加上全部提示词的精简版，方便存进笔记。

```
Prompt 10 · The debrief 
end of every big task
What did you learn about this project that would have made this task faster?
Propose at most 5 lines for AGENTS.md. Facts and checks only, no style rules.
Show me first. Don't write anything until I approve.
```

中文版：

```
提示词 10 · 复盘
每个大任务结束时
关于这个项目，你学到了什么能让这项任务下次更快完成的东西？
为 AGENTS.md 提议至多 5 行。只写事实和检查，不写风格规则。
先给我看。在我批准之前什么都不要写。
```

![提示词合集精简版：规则审计、专家简报、批评环节、代码、设计、视频、文档、研究、持久运行、复盘，各占一行](images/gpt-63-astra-unlocked-fig-16.jpg)

---

**07 - 坦诚的局限**

## Astra 仍然会在哪里出问题

没有哪个模型样样精通，硬要假装它样样精通，赔进去的就是你的周末。根据目前的评测：

- **个人助理类工作。**Matt 称它“作为个人助理出奇地糟糕”，社交判断力很差。不要在无人监督的情况下把你的收件箱和日历交给它。
- **敏感数据。**他还说它会过度分享敏感信息。不要让私人文件出现在它能访问的范围里，或者把它们明确标记为“禁止引用”。
- **剪辑实拍素材。**它非常擅长用代码生成的视频。至于剪辑已有素材，他认为 Fable 是“好得多的视频编辑器”。
- **目标模糊的长时间运行。**没有可衡量终点的持久模式，是烧光用量额度最快的方式。
- **可直接定稿的文字。**进步很大，但还做不到放手不管。任何要公开发布的内容，都要预留一轮编辑。

**Matt 自己建议的配置值得了解一下：让 Opus 5.5 管理 6.3 的工人。**一个模型负责规划和评判，另一个负责构建。如果你已经在同时使用两者，就在下一个大任务上试试。

---

**08 - 今晚就开始**

## 你的第一个 Astra 之夜

一个小时。到最后，你会有一个干净的配置、三组前后对比，以及一个在你睡觉时仍在运行的任务。

![第一个晚上的 60 分钟计划：规则审计，用专家简报重跑三个旧任务，做一个带验证环节的视觉任务，加上批评环节，最后排入一次持久运行](images/gpt-63-astra-unlocked-fig-17.jpg)

---

## 要点

GPT-6.3 Astra 是 OpenAI 第一个上限显然由简报而非模型决定的模型。它更擅长遵循指令，所以糟糕的指令代价更高。它能看见自己的输出，所以缺少一个验证步骤就是浪费了一项能力。它能连续运行一天，所以终点线一旦模糊，代价就很昂贵。

**清掉旧规则。给它一个标准、一个受众，以及一种证明自己已经完成的方法。允许它提出异议。这三行就是整个教程。**

如果这篇文章对你有帮助，请转发，让它被某个还在用 6.2 的方式写提示词的人看到。更多这样的拆解会先发在我的 Substack 上。

https://substack.com/@0xMortyx

关注我的 Substack，获取最新的 AI 一手情报：
