# Gearbox：AI Harness 模式

> 系列：[AI 智能体设计模式](README.md)｜原文：[Gearbox](https://www.aipatterns.io/design-patterns/gearbox)
>
> 作者：[Miodrag Vilotijevic (@Mijuraaa)](https://x.com/Mijuraaa)
>
> 中文译文
>
> 标注：Original（原创）

![Gearbox 有 Manual、Cruise 和 Conditional 三个挡位，用来控制智能体循环。循环在模型推理和工具调用之间交替进行，并记录当前正在处理的指令。](images/gearbox/thumbnail.png)

*这是一种行为型设计模式。智能体运行时，可以随时切换模式，决定下一步是自动执行，还是先停下来等候指令。*

## 意图

把控制循环何时继续执行的规则封装成几种可以切换的模式。切换时，循环的当前状态和下一条待执行的指令都会保留下来。

## 问题

两个智能体正在合作开发一个项目。一个负责实现后端 API，另一个负责开发调用这个 API 的前端界面。

前端智能体写到需要调用 API 的地方时，后端智能体还没把接口做好。前端智能体得先停下来，等接口就绪后从刚才停下的地方继续。之后，两个智能体又可以并行工作了。

怎样才能让智能体暂停循环，稍后恢复时还记得接下来该做什么？

## 解决方案

让 Loop 保存下一条指令，由 Gearbox 决定何时执行。这里的 Loop 沿用了 [Backlog](backlog.zh.md) 模式的做法，把循环中的指令当作数据保存下来。

Gearbox 提供两个操作。用 `shift()` 切换模式，用 `steer()` 根据当前模式决定循环收到命令或事件后该怎么做。

传给 `steer()` 的命令和事件统称为控制输入（steering input）。同样的输入，在不同模式下可能触发不同的动作。比如，模型刚完成一次推理，下一步要调用工具。收到推理完成的通知后，三种模式会怎么做？

| 模式 | 何时调用工具？ |
| --- | --- |
| **Manual（手动）** | 等收到明确的“继续”命令后再调用。 |
| **Cruise Control（自动巡航）** | 立即调用。 |
| **Conditional（条件控制）** | 先检查条件，再决定是否调用。例如，如果这次调用会修改配置文件，就先暂停。 |

这三种模式只是示例。智能体的运行框架（harness）还可以通过同一接口添加其他模式。切换模式时，待执行的指令依然保存在 Loop 中。下一次收到命令或事件时，Gearbox 就会按新模式做决定。

## 结构

![Gearbox 模式的类图。Gearbox 读取 Loop 的状态，记录当前使用的 GearboxMode。CruiseControlMode、ManualMode 和 ConditionalMode 都实现了 GearboxMode 接口。](images/gearbox/class-diagram.png)

## 参与者

| 参与者 | 职责 |
| --- | --- |
| **Loop** | 保存当前正在处理的指令（例如推理请求或工具调用），以及所有已完成的指令。 |
| **Gearbox** | 检查 Loop 中有没有待执行的指令。如果有，就交给当前模式决定是否执行。 |
| **GearboxMode** | 根据收到的命令或事件决定是执行还是等待，必要时还可以检查待执行的指令。 |
| **CruiseControlMode** | 每条指令完成后自动继续。 |
| **ManualMode** | 每收到一次“继续”命令，就执行一条指令。 |
| **ConditionalMode** | 检查待执行的指令是否满足指定条件。可以用 Specification（规约模式）单独定义条件，让它独立于模式本身。 |

## 协作

harness 记录上一条指令的执行结果后，会把下一条指令存入 Loop。Gearbox 收到上一条指令已完成的通知时，就按当时生效的模式决定是否执行下一条指令。

![Gearbox 决定是否执行下一条指令的时序图。harness 将下一条指令标记为处理中，再调用 Gearbox。Gearbox 读出这条指令，按当前模式返回执行或等待的指示。harness 据此执行指令并记录结果，或保留这条指令继续等待。](images/gearbox/sequence-diagram.png)

如果循环暂停了，控制器可以先切换模式，再发出下一条命令。这样，harness 就能按新规则重新判断是否执行同一条指令。

## 实现

下面的 [TypeScript 代码](https://www.aipatterns.io/design-patterns/gearbox#implementation)取自一个可运行的示例。[^gearbox]

这里的 Loop 就是一个 [Backlog](backlog.zh.md)。它用 `inProgress` 保存当前正在处理的指令，用 `done` 保存已完成的指令。指令一旦放入 `inProgress`，就算进入了处理流程，但此时可能还没开始执行。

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

下一条指令是现在执行，还是先等一等？每种模式只需回答这个问题。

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

Gearbox 记录当前模式。调用 `shift()` 会返回一个使用新模式的 Gearbox。调用 `steer()` 时，如果 Loop 中有待执行的指令，就由当前模式决定是否执行，否则返回 `"wait"`。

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

智能体一开始采用自动巡航模式（Cruise Control）。它会自行分析测试失败的原因、读取测试文件，接着发现 `config.json` 中的超时时间太短。

```typescript
let gearbox = new Gearbox(CruiseControlMode)

gearbox.steer(loop, "advance") // "execute"

// ▶ inference  "The test fails. Let me read it."
// ▶ tool_call  read_file(test/orders.test.ts)
// ▶ inference  "The timeout in config.json is too short."
```

这时切换到手动模式（Manual）。智能体会先做完手头这一步，再停下来。下一步要执行的工具调用 `edit_file(config.json)` 已经存入 `loop.inProgress`，但文件还没改。

```typescript
gearbox = gearbox.shift(ManualMode)

loop.startWorking(editConfig)
gearbox.steer(loop, "instruction_completed") // "wait"

// ⏸ waiting  tool_call  edit_file(config.json)
```

在手动模式下，每发出一次 `advance` 命令，智能体就执行一条指令。这一次，它改完配置文件就停下来，等下一次命令才会继续推理。

```typescript
gearbox.steer(loop, "advance") // "execute"

// ▶ tool_call  edit_file(config.json)
// ⏸ waiting  inference  "Let me run the tests again."
```

切回自动巡航模式，再发一次 `advance` 命令。智能体就会继续推理，决定再跑一次测试。接下来，它会自动运行测试并确认任务是否完成。

```typescript
gearbox = gearbox.shift(CruiseControlMode)
gearbox.steer(loop, "advance") // "execute"

// ▶ inference  "Let me run the tests again."
// ▶ tool_call  run_tests(npm test)
// ▶ inference  "Tests pass. Done."
```

## 影响

同一个循环可以从自动运行切换到单步执行。下一次工具调用已经保存在 Loop 中，恢复时无须让模型再推理一遍。增加新模式时，也可以沿用原来的执行器。

代价是，harness 在恢复运行时，必须记得之前用的是哪种模式、循环是否暂停，以及哪些断点已经确认。如果智能体始终连续运行，无须在途中干预，一个简单的执行循环可能就够了。

## 适用场景

如果同一个任务有时需要自动执行，有时需要停下来等待，就可以考虑使用 Gearbox。具体何时继续，可能取决于控制器发出的命令、下一步要做的事，或任务所处的阶段。

假设待执行的指令不变，只切换模式，循环接下来的行为应该跟着变吗？如果应该，就可以把这些不同的执行规则交给 Gearbox 管理。如果循环始终按同一种方式运行，引入 Gearbox 的好处就不大。

## 相关模式

- [Backlog](backlog.zh.md) 把指令当作数据保存，记录哪一条正在处理、哪些已经完成。下一条指令可以留在 Backlog 里等待，由 Gearbox 决定何时执行。[Mozaik Agent](https://github.com/jigjoy-ai/mozaik-agent) 就把这两种模式配合起来使用。
- Strategy（策略模式）可以用来实现这些可切换的模式。每种模式封装一套执行规则，Gearbox 把决定权交给当前选中的策略。
- Human-in-the-Loop（HITL）让人有机会在指令执行前审阅或修改它。
- Loop Handoff 把循环的控制权交给另一个参与者。接手的一方可以沿用当前模式，也可以切换模式。
- Automatic Gearbox 通过工具或 MCP 服务器提供控制接口，让系统在运行时自行选择模式。

## 结论

智能体有时可以自主运行，有时得等另一个智能体或人做完手头的事，有时又需要一次只执行一步。

有了 Gearbox，智能体可以在运行中随时切换这几种模式。暂停时，Loop 会保留下一条指令。等到可以继续时，智能体就从那条指令接着执行。这样，两个智能体平时可以并行工作，需要配合时可以停下来等对方，等条件具备了再继续。

## 参考

[Mozaik Agent](https://github.com/jigjoy-ai/mozaik-agent) 和 [Mozaik Network](https://github.com/jigjoy-ai/mozaik-network) 启发了这个模式。Mozaik Network 把多个智能体连接起来，让它们能并行工作。设计 Gearbox 的初衷，是让一个智能体在等待另一个智能体时，仍然记得自己做到了哪一步。文中的代码片段不依赖具体框架的 API。

[^gearbox]: （译注）原文引用的示例仓库 `Mijura/gearbox-pattern` 目前无法公开访问。可在[原文的示例部分](https://www.aipatterns.io/design-patterns/gearbox#example)查看运行过程，也可参考 [Mozaik Agent 的 Gearbox 实现](https://github.com/jigjoy-ai/mozaik-agent/tree/24c38d71acfeb74c4de04d78e320462abb37eed1/src/domain/gearbox)。后者的接口与文中示例略有不同。
