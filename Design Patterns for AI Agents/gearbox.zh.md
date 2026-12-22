# Gearbox：AI Harness 模式

> 系列：[AI 智能体设计模式](README.md)｜原文：[Gearbox](https://www.aipatterns.io/design-patterns/gearbox)
>
> 作者：[Miodrag Vilotijevic (@Mijuraaa)](https://x.com/Mijuraaa)
>
> 中文译文
>
> 标注：Original（原创）

![带有 Manual、Cruise 和 Conditional 三个挡位的 Gearbox 操控着一个智能体循环。循环保存着进行中的指令，并在推理与工具调用之间循环。](images/gearbox/thumbnail.png)

*一种行为型设计模式，用于在智能体循环运行期间改变其推进方式。*

## 意图

把推进循环的规则封装为可以相互替换的模式。在运行时切换模式，同时保留循环的状态和待处理的指令。

## 问题

两个智能体同时在一个项目上工作。一个负责构建 API 端点，另一个负责构建调用该端点的界面。

到了某个时刻，前端智能体需要用到这个端点，但它还没有准备好。前端智能体必须等待后端智能体，然后从停下的地方继续。之后，两个智能体继续同时工作。

怎样才能让智能体暂停自己的循环，稍后再继续，同时又不丢失它原本即将执行的那一步？

## 解决方案

把下一条指令留在 Loop 上，由 Gearbox 控制它何时运行。Loop 来自 [Backlog](backlog.zh.md) 模式，这个模式会把循环的指令作为数据保存下来。

Gearbox 有两个操作：用 `shift()` 选择一个模式，用 `steer()` 决定循环如何响应命令或事件。

一个模式定义了循环如何响应一次操控输入（steering input）。设想一下：当一次推理结束、有一个工具调用待处理时，会出现哪三种可能的响应。

| 模式 | 待处理的工具调用如何处理？ |
| --- | --- |
| **Manual** | 等待显式的推进命令。 |
| **Cruise Control** | 立即执行该调用。 |
| **Conditional** | 在继续前检查条件。例如，如果该调用会修改配置文件，就暂停。 |

这些模式用来说明这套设计。harness 可以通过同一个接口引入其他模式。切换模式后，对下一条输入的解读方式也会改变，而待处理的指令依然留在原地。

## 结构

![Gearbox 模式的类图。Gearbox 读取 Loop，并持有当前激活的 GearboxMode。CruiseControlMode、ManualMode 和 ConditionalMode 实现 GearboxMode 接口。](images/gearbox/class-diagram.png)

## 参与者

| 参与者 | 职责 |
| --- | --- |
| **Loop** | 保存进行中的指令（例如一次推理请求或一次工具调用），以及已经完成的指令。 |
| **Gearbox** | 检查是否有可用的指令，并把决定委托给当前模式。 |
| **GearboxMode** | 决定如何响应输入，并且可以检查待处理的指令。 |
| **CruiseControlMode** | 每条指令完成后自动继续。 |
| **ManualMode** | 每条指令都需要显式推进。 |
| **ConditionalMode** | 按条件检查待处理指令。该条件可以由 Specification（规约）独立于模式来表达。 |

## 协作

记录结果之后，harness 把下一条指令放到 Loop 上。完成事件到达时，Gearbox 会询问当前激活的模式，由它决定下一步该怎么做。

![一次操控决策的时序图。harness 开始处理下一条指令，并请求 Gearbox 进行操控。Gearbox 读取进行中的指令，请当前激活的模式作出决定，然后返回一个 Loop 指示。harness 要么运行该指令并完成它，要么继续把它留在进行中状态。](images/gearbox/sequence-diagram.png)

如果循环选择等待，控制器可以在发出下一条命令之前选择另一个模式。随后，harness 便能按照新规则重新评估同一条指令。

## 实现

下面的 [TypeScript 代码](https://www.aipatterns.io/design-patterns/gearbox#implementation)取自一个可运行的示例。[^gearbox]

这里的 Loop 就是一个 [Backlog](backlog.zh.md)：它保存着进行中的指令和已经完成的指令。

```typescript
abstract class Instruction<Params = unknown, Result = unknown> {
  readonly parameters: Params
  result?: Result

  constructor(parameters: Params) {
    this.parameters = parameters
  }

  abstract run(): Promise<Result>
}

class Inference extends Instruction<InferenceParams, InferenceResult> { /* calls the model */ }
class ToolCall extends Instruction<ToolCallParams, ToolCallResult> { /* calls a tool */ }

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

每个模式只回答一个问题：现在执行待处理的指令，还是等待？

```typescript
type SteeringInput = "advance" | "instruction_completed"
type LoopDirective = "execute" | "wait"
type GearboxMode = (input: SteeringInput, next: Instruction) => LoopDirective

// Always run the next instruction
const CruiseControlMode: GearboxMode = () => "execute"

// Run only when someone says advance
const ManualMode: GearboxMode = input =>
  input === "advance" ? "execute" : "wait"

const editsAFile = (instruction: Instruction) =>
  instruction instanceof ToolCall && instruction.parameters.name === "edit_file"

// Run automatically, but stop before a tool call that edits a file
const ConditionalMode: GearboxMode = (input, next) =>
  input === "advance" || !editsAFile(next) ? "execute" : "wait"
```

Gearbox 保存着当前模式：`shift()` 用来替换它，`steer()` 用来向它询问下一步该怎么做。

```typescript
class Gearbox {
  readonly mode: GearboxMode

  constructor(mode: GearboxMode) {
    this.mode = mode
  }

  shift(mode: GearboxMode) {
    return new Gearbox(mode)
  }

  steer(loop: Loop, input: SteeringInput): LoopDirective {
    const next = loop.inProgress
    return next ? this.mode(input, next) : "wait"
  }
}
```

## 示例

智能体从 Cruise Control 模式开始，按照自己的节奏运行。

```typescript
let gearbox = new Gearbox(CruiseControlMode)

gearbox.steer(loop, "advance") // "execute"

// ▶ inference  "The test fails. Let me read it."
// ▶ tool_call  read_file(test/orders.test.ts)
// ▶ inference  "The timeout in config.json is too short."
```

切换到 Manual。进行中的步骤会先执行完，随后智能体进入等待；此时下一条指令已成为进行中的指令，停在那里等待下一次推进。

```typescript
gearbox = gearbox.shift(ManualMode)

loop.startWorking(editConfig)
gearbox.steer(loop, "instruction_completed") // "wait"

// ⏸ waiting  tool_call  edit_file(config.json)
```

每次推进只执行一条指令。

```typescript
gearbox.steer(loop, "advance") // "execute"

// ▶ tool_call  edit_file(config.json)
// ⏸ waiting  inference  "Let me run the tests again."
```

切回 Cruise Control 并推进一次。智能体会执行刚才停在等待状态的那条指令，再把后面所有指令一并执行完。

```typescript
gearbox = gearbox.shift(CruiseControlMode)
gearbox.steer(loop, "advance") // "execute"

// ▶ inference  "Let me run the tests again."
// ▶ tool_call  run_tests(npm test)
// ▶ inference  "Tests pass. Done."
```

## 影响

同一个循环可以从自主执行切换到单步执行，无需把产生待处理工具调用的那次推理再跑一遍。新模式也可以复用同一个执行器。

现在，harness 必须在恢复过程中保留当前激活的模式、暂停状态以及任何断点确认信息。如果某个 harness 始终连续运行，也没有操控方面的需求，那么一个简单的执行循环可能就足够了。

## 适用场景

当同一个循环在任务执行过程中需要不同的推进规则时，就使用 Gearbox。这些规则可能取决于控制器的命令、待处理工作的类型，或任务当前所处的阶段。

一个有效的检验方法是：保持待处理的指令不变，然后问自己：换一个模式，接下来发生的事情是否应该有所不同。如果答案是肯定的，Gearbox 就为这些规则提供了一个落脚点。如果一个循环总是以同样的方式推进，那么它从中获益甚微。

## 相关模式

- [Backlog](backlog.zh.md)。把循环的指令作为数据保存：哪一条正在进行中，哪些已经完成。Backlog 让下一条指令有地方等待，Gearbox 则决定它何时运行。两者成对配合，[Mozaik Agent](https://github.com/jigjoy-ai/mozaik-agent) 同时使用了它们。
- Strategy。提供了一种让模式可以相互替换的实现方式。每个模式封装一种不同的推进规则，Gearbox 则把具体工作委托给选中的策略。
- Human-in-the-Loop（HITL）。让人可以在推进之前审阅或修改待处理的指令。
- Loop Handoff。把循环的控制权交给另一个参与者，后者可以保留或更改它的模式。
- Automatic Gearbox。通过工具或 MCP 服务器对外提供操控能力，使运行中的系统能够自行选择模式。

## 结论

智能体循环不必只有一种固定的前进方式。有时它应该自主运行，有时它应该等待另一个智能体或一个人，有时它应该一步一步地前进。

Gearbox 让你能在智能体运行时切换这几种方式。智能体原本即将迈出的那一步会留在原地，因此当它获准继续时，会从这一步接着往前走，而不是重新开始。正是这一点，让两个智能体能够同时工作、在必要时互相等待，然后再继续执行。

## 参考

[Mozaik Agent](https://github.com/jigjoy-ai/mozaik-agent) 和 [Mozaik Network](https://github.com/jigjoy-ai/mozaik-network) 启发了这个模式。Mozaik Network 把各个智能体连接起来，让它们能够并发工作；Gearbox 则源自一个想法：让一个智能体在等待另一个智能体时，不丢失自己当前的位置。文中的代码片段不依赖框架 API，也能说明这套设计。

[^gearbox]: （译注）原文引用的示例仓库 `Mijura/gearbox-pattern` 目前无法公开访问。可在[原文的示例部分](https://www.aipatterns.io/design-patterns/gearbox#example)查看运行过程，也可参考 [Mozaik Agent 的 Gearbox 实现](https://github.com/jigjoy-ai/mozaik-agent/tree/24c38d71acfeb74c4de04d78e320462abb37eed1/src/domain/gearbox)。后者的接口与文中示例略有不同。
