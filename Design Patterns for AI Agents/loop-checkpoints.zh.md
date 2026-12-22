# Loop Checkpoints：循环检查点

> 系列：[AI 智能体设计模式](README.md)｜原文：[Loop Checkpoints](https://www.aipatterns.io/design-patterns/loop-checkpoints)｜[英文原文](loop-checkpoints.en.md)
>
> 作者：[Miodrag Vilotijevic (@Mijuraaa)](https://x.com/Mijuraaa)
>
> 中文译文
>
> 标注：Original（原创）

![编码智能体的检查点历史。它读取 issue、规划修复方案；对 login.ts 的一次失败编辑被置灰，随后第二次尝试改为编辑 session.ts，测试通过，并创建了拉取请求。](images/loop-checkpoints/thumbnail.png)

*一种行为型设计模式，为 AI 智能体的执行过程提供版本控制。*

## 意图

把每次推理和每次工具调用都记录为智能体上的一个检查点，并维护一个游标，使执行过程能够回到更早的检查点，而智能体无需理解那一步的载荷（payload）。

## 问题

智能体循环会不断累积上下文。每次推理都会加入模型的响应，每次工具调用都会加入它的参数和结果。下一次推理会读取前面步骤留下的内容。

工作进行顺利时，这份记录就是智能体的记忆；一旦某一步出错，同一份记录就变成了负担。一次失败的编辑、一个被否决的计划，或者一条与当前任务无关的工具结果，都会留在执行记录里。后续推理仍然要基于这些内容展开，上下文也就变得比任务实际需要的更长。

重新开始会丢掉原本正确的工作。正确的步骤会跟着出错的那一步一起被抛弃。

裁剪或摘要执行记录，会用一个近似状态替换掉精确状态。记录开头可能保存着目标；而摘要只是近似还原智能体继续执行所需的上下文。

重放循环会重复产生副作用：同样的文件被再次写入，同样的消息被再次发送，同样的付费调用被再次发起。

这就是面向 AI 智能体的版本控制。每次推理和每次工具调用都可以保存，任何一次更早的保存都可以成为当前上下文。

Hronika 会把每次推理和工具调用都保存为检查点。如果智能体的上下文变得混乱或过长，你可以回退到更早的检查点。

设计要解决的问题是：如何保留这些修订版本，又不让历史记录来决定上下文的结构。

## 动机

设想一个编码智能体接到修复 bug 的任务。它读取 issue，规划修改方案，编辑文件并运行测试。测试失败了。此时上下文里既有失败的编辑，也有失败的结果。下一次推理就会被引向修补这次尝试，哪怕更好的做法是回到计划，改另一个文件。

页面顶部那张图展示的就是这份记录。每一行是一个检查点。被标记的一行是游标，也就是智能体当前所在的步骤。失败的编辑仍留在列表中，但它已经不是当前步骤了。

回退需要做的是移动这个游标。它不必知道某个检查点里存的是一组消息、一个工具的实参，还是模型的回复。这些载荷各不相同，但移动游标的操作对它们完全一样。

智能体本来就拥有这份列表和游标。它既能记录步骤，也能让更早的步骤重新成为当前步骤。

## 解决方案

Loop Checkpoints 模式把每次推理和每次工具调用都记录为智能体上的一个检查点，并用一个游标指向当前检查点。

一个检查点代表一个步骤。请求携带参数，结果携带结果值。智能体按顺序保存它们。游标是智能体当前所在步骤的索引。

这个模式引入三个操作：

- 追加（Append）。在游标处记录一个检查点，并把游标前移到这个检查点上。
- 撤销（Undo）。把游标向后移动一个检查点。
- 重做（Redo）。把游标向前移动一个检查点。

撤销和重做都不会移动检查点本身，只改变游标。在撤销之后执行追加，会替换游标之后的所有检查点。那一段尾部就是重做路径，新的尝试会取而代之。

核心原则是：每次推理和每次工具调用都是一个检查点，游标指向智能体即将继续执行的检查点。

这就是 Memento（备忘录）模式。智能体把某一步外部化为一个检查点，之后可以恢复该步骤。检查点是备忘录（memento），检查点历史是负责人（caretaker）：它保存检查点和游标，但不解释 `parameters` 或 `result`。

## 结构

这个模式有三类参与者：智能体（Agent）、检查点（Checkpoint）和检查点历史（CheckpointHistory）。

![Loop Checkpoints 模式的类图。Agent 创建检查点，也可以恢复某个检查点。CheckpointHistory 包含 checkpoints 和 cursor，并提供 append、undo、redo 与读取当前检查点的能力。Checkpoint 包含 id、type，以及 parameters 或 result。](images/loop-checkpoints/class-diagram.png)

## 参与者

| 参与者 | 职责 |
| --- | --- |
| **Agent**<br>`Agent · originator` | 通过 `createCheckpoint()` 为一个步骤创建检查点；当某个步骤重新成为当前步骤时，通过 `restore(checkpoint)` 再次读取该检查点。它理解载荷的内容。 |
| **Checkpoint**<br>`Checkpoint · memento` | 一条被记录的步骤。`inference_request` 和 `tool_call_request` 携带 `parameters`；`inference_result` 和 `tool_call_result` 携带 `result`。 |
| **Checkpoint history**<br>`CheckpointHistory · caretaker` | 保存 `checkpoints` 和 `cursor`。通过 `append(checkpoint)` 记录步骤，通过 `undo()` 和 `redo()` 移动游标，并通过 `getCheckpoint()` 返回当前步骤。它不解释载荷的内容。在服务实现中，这个参与者对应 `Agent` 类。 |

## 协作

在一次推理或工具调用即将运行或已经返回时，都会追加该步骤对应的检查点。游标随之前移到新检查点上。此时 `getCheckpoint` 返回的就是这个步骤。

撤销把游标向后移动一个检查点；只要游标之后的检查点还在，重做就能把游标向前移动。载荷不会被重写。当前步骤之所以改变，只是因为索引变了。

如果在撤销之后追加新的检查点，游标之后的检查点会被替换。被丢弃的那段尾部原本是重做路径。新的尝试从游标处继续。

移动游标改变的是哪一步成为当前步骤。智能体已经写入的文件仍然留在磁盘上，已经发送的消息也仍然处于已发送状态。把工作区本身恢复到更早的状态，是另一项独立操作。这个模式进行版本管理的，是智能体走过的步骤。

## 实现

下面的实现来自 Hronika 检查点服务的领域模型。智能体保存自己的检查点和游标。一个检查点对应一次请求或一次结果。服务还会保存智能体的所有者和项目信息。这里省略了这些字段，因为它们不影响检查点如何记录，也不影响游标如何移动。

### 1. 把单个步骤记录为检查点

检查点要么是请求，要么是结果。请求携带参数，结果携带结果值。智能体把这两种载荷都当作普通值来保存和返回。

```typescript
export type Checkpoint =
  | {
      readonly id: string
      readonly type: "inference_request"
      readonly parameters: unknown
    }
  | {
      readonly id: string
      readonly type: "tool_call_request"
      readonly parameters: unknown
    }
  | {
      readonly id: string
      readonly type: "inference_result"
      readonly result: unknown
    }
  | {
      readonly id: string
      readonly type: "tool_call_result"
      readonly result: unknown
    }
```

这四种类型就是被记录的步骤。`parameters` 和 `result` 都是 `unknown`，因为检查点历史并不依赖它们的具体结构。对提示词、工具参数或模型回复的修改，都封装在检查点内部。

### 2. 在历史对象中保存检查点与游标

负责人就是检查点历史。游标是当前检查点的索引。新建的历史对象从一个空列表开始，游标为 `-1`，表示还没有任何步骤。在服务中，这份历史由 `Agent` 持有。

```typescript
export class Agent {
  private checkpoints: Checkpoint[]
  private cursor: number

  getCheckpoint(): Checkpoint | undefined {
    return this.checkpoints[this.cursor]
  }

  append(checkpoint: Checkpoint): void {
    // Starting new work after undo replaces the redo path.
    this.checkpoints.splice(this.cursor + 1, Infinity, checkpoint)
    this.cursor++
  }

  undo(): Checkpoint {
    if (this.cursor >= 0) this.cursor--
    return this.checkpoints[this.cursor]
  }

  redo(): Checkpoint {
    if (this.cursor + 1 < this.checkpoints.length) this.cursor++
    return this.checkpoints[this.cursor]
  }
}
```

`append` 把新检查点写到游标之后的位置，并丢弃后面原有的内容。随后游标前移到刚写入的这个检查点上。

`undo` 和 `redo` 移动游标，并返回游标最终停留的那个检查点。它们不会修改任何检查点。从第一个检查点继续撤销，游标会移到所有步骤之前，此时没有当前检查点。在最后一个检查点上执行重做，游标留在原地。负责持久化智能体的应用会拒绝任何没有落在检查点上的游标移动。

### 3. 在步骤之后追加检查点

请求在运行前记录，它的结果在返回时记录。两者都是追加操作。

```typescript
agent.append({
  id: requestId,
  type: "tool_call_request",
  parameters: {
    name: "edit_file",
    path: "src/login.ts",
  },
})

agent.append({
  id: resultId,
  type: "tool_call_result",
  result: {
    exitCode: 1,
  },
})
```

第二次追加之后，`getCheckpoint` 返回的是这次工具调用的结果。请求则是它前面的那个检查点。推理的记录方式相同：先写 `inference_request`，再写 `inference_result`。

### 4. 回退，再前进

回退就是移动游标。检查点保持原位不动，这正是能够重做的前提。

```typescript
const previous = agent.undo()

const again = agent.redo()
```

`previous` 是游标移入的检查点。如果中间没有追加新的检查点，`again` 就是游标刚刚离开的那个检查点。发起撤销或重做的应用会在操作之后持久化智能体。它只选择一个方向，不需要读取 `parameters` 或 `result` 来移动游标。

## 示例

回到图里的那个编码智能体。

智能体先为读取 issue 追加一个检查点，再为修复计划追加一个，接着追加编辑 `login.ts` 的工具调用请求，最后追加测试结果。测试失败。游标停在这个结果上，因此下一次推理会从失败处继续。

撤销会一次一个地把游标往回移动。跳过失败结果和那次编辑之后，游标落在计划上。那几个靠后的检查点仍然留在列表中、游标之后，重做可以回到它们那里。但它们已经不是当前步骤了。

第二次尝试追加了一个编辑 `session.ts` 的工具调用。追加操作替换了游标之后的检查点，于是失败的编辑和失败的测试离开了列表。游标前移到这次新尝试上。测试通过，智能体随后追加了创建拉取请求的步骤。游标就停在这个检查点上。

工作区里可能仍然保留着对 `login.ts` 的修改。移动游标只是改变了哪一步是当前步骤。要让文件恢复原样，还需要发起一次新的工具调用，并把它记录成独立的检查点——前提是智能体已经在从计划继续执行。

## 影响

### 收益

- 为智能体的执行提供版本控制。每次推理、每次工具调用都是一个检查点。游标就是智能体当前所在的修订版本，撤销与重做负责移动游标。
- 步骤对存储保持不透明。智能体保存参数和结果时不依赖它们的结构。提示词、工具参数或模型回复都可以变化，而 append、undo、redo 无需改动。
- 撤销之后仍可重做。撤销只移动游标，把靠后的检查点留在原处。在被新的检查点覆盖之前，被放弃的尝试仍然可以回去。
- 所有步骤共用一套操作。推理请求、工具调用请求以及两类结果，都以同样的方式追加和前后移动。

### 代价

- 单个步骤可能很大。参数和结果按记录时的原样保存。一条很长的提示词或一个很大的工具结果，就是这个检查点的大小。移动游标本身不会复制这些内容。
- 外部副作用仍然存在。游标可以退回到某次工具调用结果之前，但现实世界可能已经留下了那次调用的写入、消息和扣费。
- 外部世界可能已经变化。自检查点记录以来，文件、issue 或协作者都可能发生了改动。该步骤保存的仍然是当时记录的参数或结果。
- 撤销一次只退一步。要回到计划处，需要对它之后的每个检查点各撤销一次。之后一旦追加新检查点，重做路径就会被替换，被放弃的尾部不会与新尝试并列保留。
- 游标如何移动属于应用策略。模式只提供追加、撤销和重做。一次要回退几步，以及什么时候必须由人来做选择，仍要由应用自行决定。

## 适用场景

如果智能体的上下文本身也是工作成果的一部分，而且执行过程必须能够回到某个精确的早期状态，就适合使用 Loop Checkpoints。

典型应用包括：

- 编码智能体。把失败的编辑留在身后，从计划处继续。
- 长时任务。在上下文被压缩之前回退，并保留压缩前的状态。
- 调试一次运行。查看某次指定推理或工具调用时的上下文。
- 人工选择。让人挑选智能体应当从哪个修订版本继续。

对于一次请求结束后就丢弃上下文的短循环，以及不允许保留先前状态的环境，这个模式的价值不大。

## 相关模式

- [Backlog](backlog.zh.md)。保存进行中的指令和已完成指令的列表。检查点让智能体可以在该列表中前后移动。
- [Gearbox](gearbox.zh.md)。决定待处理指令是立即运行还是等待。检查点记录请求或结果。循环可以让指令停留在等待挡位，等结果已知或执行完成后再追加检查点。
- Command。封装一个操作，并且可以提供撤销该操作效果的方式。移动游标只是让智能体回到更早的步骤；撤销写入、消息或扣费属于命令的职责。当步骤和工作区都需要回到更早的状态时，两个模式就会配合使用。

## 结论

只能向前走的智能体拥有的是一份执行记录；能够回到已保存状态的智能体，则对自己的执行有了版本控制。

智能体保存每次请求和每个结果，游标选出当前那一个。撤销和重做移动游标。追加记录下一步，而在撤销之后追加会替换重做路径。

每次推理、每次工具调用都可以成为检查点，任何更早的检查点也都能成为智能体继续执行时的上下文。

## Hronika

[Hronika](https://hronika.io) 是这个模式的一个实现：面向 AI 智能体的版本控制。

Hronika 会把每次推理和工具调用都保存为检查点。如果智能体的上下文变得混乱或过长，你可以回退到更早的检查点。

撤销把游标向后移动一个检查点，同时保留后面的检查点，因此这次尝试之后仍可重做。追加下一步则会替换那条重做路径，并从游标处继续。

调用方通过 Hronika API 记录步骤、撤销上一步。`save` 追加检查点，`undo` 移动游标：

```typescript
import { createHronika } from "hronika"

const hronika = createHronika()

await hronika.save({
  agentId: "coding-agent",
  type: "inference_request",
  parameters: { model, messages },
})

await hronika.undo("coding-agent")
```

`save` 中的检查点，就是智能体所保存的那个步骤：一个类型，以及参数或结果。`undo` 则是游标向后移动。本页顶部的插图展示的正是这份列表，游标停在当前步骤上。

你可以在 [hronika.io](https://hronika.io) 试用。
