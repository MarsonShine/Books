# Backlog：Loop 待办队列

> 系列：[AI 智能体设计模式](README.md)｜原文：[Backlog](https://www.aipatterns.io/design-patterns/backlog)｜[英文原文](backlog.en.md)
>
> 作者：[Miodrag Vilotijevic (@Mijuraaa)](https://x.com/Mijuraaa)
>
> 中文译文
>
> 标注：Original（原创）

![由推理与工具调用组成的智能体循环开始处理一条指令。Loop Backlog 中，edit_file 工具调用处于进行中，已完成的指令列在 done 下。](images/backlog/thumbnail.png)

*又称 Loop Backlog。一种行为型设计模式：把智能体的指令放进待办队列，使循环在运行时可被观察、可被操控。*

## 意图

把智能体的指令放进一个待办队列：正在处理的一条，以及已经完成的若干条。这样，循环就变成了数据，系统其他部分可以读取、暂存或转交它，而不必依赖执行每条指令的那段代码。

## 问题

在大多数智能体里，循环不过是一个 `while` 循环。模型给出回答，工具运行，模型再次回答。循环只在这段代码运行时才存在。

于是，循环没有一个可以指着看的具体对象。人看不到智能体即将发起的工具调用；另一个智能体也无法在中途接手。如果进程停止，模型已经选好的那一步就消失了。

怎样让循环不仅是一段运行中的代码，而是系统中看得见、可操作的对象？

## 解决方案

给循环配一份待办队列，就像团队为工作维护待办清单一样。Loop 保存着进行中的指令，以及已完成指令的列表，每条完成的指令都带着结果。

每条指令都会在队列中经历以下流程：

- 开始处理（Start working）。这条指令成为进行中的指令，但此时还没有运行任何东西。
- 运行（Run）。指令自行运行：推理调用模型，工具调用调用工具。
- 完成（Finish）。记录结果，并把指令移到已完成（done）列表。

![智能体开始处理一条指令。进行中的指令随后作为推理或工具调用运行。](images/backlog/in-progress.png)

在开始处理和真正运行之间，进行中的指令只是作为数据停在那里。循环工程就发生在这段间隙里：人可以批准它，另一个智能体可以接管这个循环，或者由 Gearbox 决定它现在就运行还是继续等待。

队列还可以扩展。如果再加入一份待办列表，智能体就能保存接下来计划运行的指令，就像团队规划工作一样。

## 结构

![Backlog 模式的类图。Harness 读写 Loop 并运行 Instruction。Loop 包含 inProgress 与 done，提供 startWorking(instruction) 和 finish(result)，并包含 Instruction。Instruction 保存 parameters 与 result，并提供 run()。Inference 与 ToolCall 继承 Instruction。](images/backlog/class-diagram.png)

## 参与者

| 参与者 | 职责 |
| --- | --- |
| **Loop** | 维护待办队列：保存进行中的指令和已完成的指令。同一时间只允许一条指令处于进行中。 |
| **Instruction** | 一条指令：包含参数，以及运行完成后的结果。它通过 run() 知道如何运行自己。 |
| **Inference、ToolCall** | 两类指令。Inference 调用模型，ToolCall 调用工具。 |
| **Harness** | 推动每条指令依次经过开始处理、运行和完成三个阶段。 |

## 协作

harness 开始处理下一条指令。在指令真正运行之前，任何人都可以读取它；运行结束后，harness 用结果将其标记为完成。

![单步执行的时序图。harness 开始处理一条指令。在运行任何内容之前，任何人都可以读取、暂存或转交进行中的指令。随后 harness 运行该指令，并用结果将其标记为完成。](images/backlog/sequence-diagram.png)

## 实现

指令保存自己的参数和结果，并知道如何运行。

```typescript
abstract class Instruction<Params = unknown, Result = unknown> {
  readonly parameters: Params
  result?: Result

  constructor(parameters: Params) {
    this.parameters = parameters
  }

  abstract run(): Promise<Result>
}

class Inference extends Instruction<InferenceParams, InferenceResult> {
  async run() { /* calls the model */ }
}

class ToolCall extends Instruction<ToolCallParams, ToolCallResult> {
  async run() { /* calls a tool */ }
}
```

Loop 负责维护待办队列。

```typescript
class Loop {
  inProgress?: Instruction
  done: Instruction[] = []

  startWorking(instruction: Instruction) {
    if (this.inProgress) throw new Error("Another instruction is in progress")
    this.inProgress = instruction
  }

  finish(result: unknown) {
    const instruction = this.inProgress
    if (!instruction) throw new Error("No instruction is in progress")
    instruction.result = result
    this.done.push(instruction)
    this.inProgress = undefined
  }
}
```

## 示例

模型请求编辑 `config.json`。harness 开始处理这次工具调用。

```typescript
const editConfig = new ToolCall({ name: "edit_file", args: { path: "config.json" } })

loop.startWorking(editConfig)

// Nothing has run yet. Anyone can read it:
loop.inProgress // the edit_file call
```

到了该运行时，harness 执行这次调用并完成记录。

```typescript
const result = await editConfig.run()

loop.finish(result)
loop.done.at(-1) // the edit_file call, with its result
```

## 影响

循环变成了可以查看、可以传递的对象。审批、交接、暂停和单步推进都可以建立在待办队列之上，而不必改动调用模型或工具的代码。

harness 必须保持待办队列一致：同一时间只有一条进行中的指令，并且要为已经开始却始终没有完成的指令准备处理方案。如果可能有两方同时操作同一个 Loop，他们需要就下一步由谁执行达成一致。

## 适用场景

如果除循环本身之外，还有其他对象需要查看或操控它——例如批准指令的人、调试器、接手的另一个智能体，或者必须在重启后恢复的进程——就适合使用 Backlog。一个总是直接跑到底的短流程智能体不需要它。

## 相关模式

- Human-in-the-Loop（HITL）。人审阅进行中的指令，在它运行前予以批准或修改。
- Loop Handoff。另一个智能体或人接管 Loop。待办队列会向他们展示哪些正在进行中、哪些已经完成。
- [Gearbox](gearbox.zh.md)。建立在待办队列之上。Backlog 保存进行中的指令，Gearbox 决定它何时运行。两者成对配合，[Mozaik Agent](https://github.com/jigjoy-ai/mozaik-agent) 同时使用了它们。

## 结论

智能体循环通常只存在于执行它的代码内部。Backlog 给了它一个具体的位置，就像团队的待办清单：现在正在进行什么，已经完成了什么。

一旦循环可见，它就可以被共享。人可以检查下一条指令，另一个智能体可以接手，Gearbox 可以决定循环何时推进。这一切都无需改变调用模型或工具的方式。

## 参考

[Mozaik Agent](https://github.com/jigjoy-ai/mozaik-agent) 就是用这种方式对循环建模的。Backlog 最初以 Loop Breakpoint 模式之名发布于本站。
