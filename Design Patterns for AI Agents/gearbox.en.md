# Gearbox

> [Design Patterns for AI Agents](README.md) · Source: [Gearbox](https://www.aipatterns.io/design-patterns/gearbox)
>
> Author: [Miodrag Vilotijevic (@Mijuraaa)](https://x.com/Mijuraaa) · Badge: Original
>
> [中文译文](gearbox.zh.md)

![A gearbox with Manual, Cruise and Conditional slots steers an agent loop. The loop holds the instruction in progress and cycles between inference and tool calls.](images/gearbox/thumbnail.png)

*A behavioral design pattern for changing how an agent loop advances while it is running.*

## Intent

Encapsulate the rules for advancing a loop in interchangeable modes. Switch modes at runtime while preserving the loop's state and pending instruction.

## Problem

Two agents work on the same project at the same time. One builds an API endpoint. The other builds the screen that uses it.

At some point the frontend agent needs the endpoint, but it isn't ready yet. The agent has to wait for the backend agent and then continue where it left off. After that, both agents keep working at the same time.

How can an agent pause its loop and continue later without losing the step it was about to take?

## Solution

Keep the next instruction on the Loop and give a Gearbox control over when it runs. The Loop comes from the [Backlog](backlog.en.md) pattern, which keeps the loop's instructions as data.

The Gearbox has two operations. Use `shift()` to select a mode and `steer()` to decide how the loop responds to a command or event.

A mode defines how the loop responds to a steering input. Consider three possible responses when an inference finishes and a tool call is pending.

| Mode | What happens to the pending tool call? |
| --- | --- |
| **Manual** | Wait for an explicit advance command. |
| **Cruise Control** | Execute the call immediately. |
| **Conditional** | Check a condition before proceeding. For example, pause if the call would modify a configuration file. |

These modes illustrate the design. A harness can introduce other modes through the same interface. Shifting changes how the next input is interpreted. The pending instruction stays in place.

## Structure

![Class diagram of the Gearbox pattern. Gearbox reads Loop and holds an active GearboxMode. CruiseControlMode, ManualMode and ConditionalMode implement the GearboxMode interface.](images/gearbox/class-diagram.png)

## Participants

| Participant | Responsibility |
| --- | --- |
| **Loop** | Holds the instruction in progress, such as an inference request or a tool call, and the instructions that are done. |
| **Gearbox** | Checks that an instruction is available and delegates the decision to its current mode. |
| **GearboxMode** | Decides how to respond to an input and can inspect the pending instruction. |
| **CruiseControlMode** | Continues automatically after each completed instruction. |
| **ManualMode** | Requires an explicit advance for each instruction. |
| **ConditionalMode** | Tests the pending instruction against a condition. A Specification can express that condition independently of the mode. |

## Collaborations

After recording a result, the harness places the next instruction on the Loop. The Gearbox consults whichever mode is active when the completion event arrives.

![Sequence diagram of one steering decision. The harness starts working on the next instruction and asks the Gearbox to steer. The Gearbox reads the instruction in progress, asks the active mode to decide, and returns a loop directive. The harness either runs the instruction and finishes it, or holds it in progress.](images/gearbox/sequence-diagram.png)

If the loop waits, a controller can select another mode before issuing the next command. The harness can then reconsider the same instruction under the new rules.

## Implementation

The code below comes from a [runnable example](https://github.com/Mijura/gearbox-pattern) in TypeScript. The Loop is a [Backlog](backlog.en.md): it holds the instruction in progress and the ones that are done.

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

Each mode answers one question: run the pending instruction now, or wait?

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

The Gearbox holds the current mode. `shift()` swaps it and `steer()` asks it.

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

## Example

The agent starts in Cruise Control and runs at its own tempo.

```typescript
let gearbox = new Gearbox(CruiseControlMode)

gearbox.steer(loop, "advance") // "execute"

// ▶ inference  "The test fails. Let me read it."
// ▶ tool_call  read_file(test/orders.test.ts)
// ▶ inference  "The timeout in config.json is too short."
```

Shift to Manual. The step in progress finishes, and the agent waits with the next instruction in progress.

```typescript
gearbox = gearbox.shift(ManualMode)

loop.startWorking(editConfig)
gearbox.steer(loop, "instruction_completed") // "wait"

// ⏸ waiting  tool_call  edit_file(config.json)
```

Each advance runs exactly one instruction.

```typescript
gearbox.steer(loop, "advance") // "execute"

// ▶ tool_call  edit_file(config.json)
// ⏸ waiting  inference  "Let me run the tests again."
```

Shift back to Cruise Control and advance once. The agent runs the instruction it was holding, then everything after it.

```typescript
gearbox = gearbox.shift(CruiseControlMode)
gearbox.steer(loop, "advance") // "execute"

// ▶ inference  "Let me run the tests again."
// ▶ tool_call  run_tests(npm test)
// ▶ inference  "Tests pass. Done."
```

## Consequences

The same loop can move from autonomous execution to single stepping without replaying the inference that produced the pending tool call. New modes can reuse the same executor.

The harness must now preserve the active mode, pause state and any breakpoint acknowledgment across recovery. If a harness always runs continuously and has no steering requirements, a simple execution loop may be sufficient.

## Applicability

Use Gearbox when the same loop needs different rules for advancement over the course of a task. The rules might depend on a controller's commands, the kind of work pending or the current phase of the task.

A useful test is to hold the pending instruction fixed and ask whether changing the mode should change what happens next. If the answer is yes, Gearbox gives those rules a place to live. A loop that always advances the same way gains little from it.

## Related patterns

- [Backlog](backlog.en.md). Keeps the loop's instructions as data: the one in progress and the ones that are done. Backlog gives the next instruction a place to wait, and Gearbox decides when it runs. The two work as a pair, and [Mozaik Agent](https://github.com/jigjoy-ai/mozaik-agent) uses both.
- Strategy. Provides a way to implement interchangeable modes. Each mode encapsulates a different rule for advancement, and the Gearbox delegates to the selected strategy.
- Human-in-the-Loop (HITL). Lets a person review or revise a pending instruction before advancing.
- Loop Handoff. Transfers control of a loop to another participant, who can keep or change its mode.
- Automatic Gearbox. Exposes steering through a tool or MCP server so the running system can select its own mode.

## Conclusion

An agent loop doesn't need one fixed way of moving forward. Sometimes it should run on its own. Sometimes it should wait for another agent or a person. Sometimes it should go one step at a time.

The Gearbox lets you switch between these while the agent is running. The step the agent was about to take stays where it is, so when the agent is allowed to continue, it picks up from that step instead of starting again. That is what lets two agents work at the same time, wait for each other when they have to, and then carry on.

## References

[Mozaik Agent](https://github.com/jigjoy-ai/mozaik-agent) and [Mozaik Network](https://github.com/jigjoy-ai/mozaik-network) inspired this pattern. Mozaik Network connects agents so they can work concurrently, and Gearbox came from letting one agent wait for another without losing its place. The snippets illustrate the design independently of the framework API.
