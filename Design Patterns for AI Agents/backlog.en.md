# Backlog

> [Design Patterns for AI Agents](README.md) · Source: [Backlog](https://www.aipatterns.io/design-patterns/backlog)
>
> Author: [Miodrag Vilotijevic (@Mijuraaa)](https://x.com/Mijuraaa) · Badge: Original
>
> [中文译文](backlog.zh.md)

![An agent loop of inference and tool calls starts working on an instruction. The Loop Backlog shows the edit_file tool call in progress and the finished instructions under done.](images/backlog/thumbnail.png)

*Also known as Loop Backlog. A behavioral design pattern that keeps an agent's instructions in a backlog, so the loop can be seen and steered while it runs.*

## Intent

Keep the agent's instructions in a backlog: the one in progress and the ones that are done. The loop becomes data the rest of the system can read, hold or hand off, separate from the code that runs each instruction.

## Problem

In most agents the loop is just a `while` loop. The model answers, the tool runs, the model answers again. The loop exists only while that code is running.

So there is nothing to point at. A person can't look at the tool call the agent is about to make. Another agent can't take over halfway. If the process stops, the step the model already chose is gone.

How can the loop exist as something the system can see and work with, not only as code that runs?

## Solution

Give the loop a backlog, like a team keeps for its work. The Loop holds the instruction in progress and the list of instructions that are done, each with its result.

Each instruction moves through the backlog:

- Start working. The instruction becomes the one in progress. Nothing runs yet.
- Run. The instruction runs itself: an inference calls the model, a tool call calls a tool.
- Finish. Record the result and move the instruction to done.

![The agent starts working on an instruction. The instruction in progress then runs as an inference or a tool call.](images/backlog/in-progress.png)

Between starting and running, the instruction in progress just sits there as data. That gap is where loop engineering happens: a person can approve it, another agent can take the loop over, or a [Gearbox](gearbox.en.md) can decide whether it runs now or waits.

The backlog can grow. A todo list would let the agent keep the instructions it plans to run next, the same way a team plans its work.

## Structure

![Class diagram of the Backlog pattern. Harness reads and writes Loop and runs Instruction. Loop has inProgress and done, with startWorking(instruction) and finish(result), and contains Instruction. Instruction holds its parameters and result and has run(). Inference and ToolCall extend Instruction.](images/backlog/class-diagram.png)

## Participants

| Participant | Responsibility |
| --- | --- |
| **Loop** | Keeps the backlog: the instruction in progress and the instructions that are done. Allows only one instruction in progress at a time. |
| **Instruction** | One instruction: its parameters and, once it has run, its result. It knows how to run itself through run(). |
| **Inference, ToolCall** | The two kinds of instruction. Inference calls the model and ToolCall calls a tool. |
| **Harness** | Moves each instruction through start working, run and finish. |

## Collaborations

The harness starts working on the next instruction. Until it runs, anyone can read it. When it runs, the harness finishes it with the result.

![Sequence diagram of one step. The harness starts working on an instruction. Before anything runs, anyone can read, hold or hand off the instruction in progress. The harness then runs the instruction and finishes it with the result.](images/backlog/sequence-diagram.png)

## Implementation

An instruction holds its parameters and its result, and knows how to run.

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

The Loop keeps the backlog.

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

## Example

The model asks to edit `config.json`. The harness starts working on that tool call.

```typescript
const editConfig = new ToolCall({ name: "edit_file", args: { path: "config.json" } })

loop.startWorking(editConfig)

// Nothing has run yet. Anyone can read it:
loop.inProgress // the edit_file call
```

When it is time, the harness runs it and finishes it.

```typescript
const result = await editConfig.run()

loop.finish(result)
loop.done.at(-1) // the edit_file call, with its result
```

## Consequences

The loop becomes something you can look at and pass around. Approvals, handoffs, pausing and stepping can be built on top of the backlog without touching the code that calls the model or the tools.

The harness must keep the backlog consistent: one instruction in progress at a time, and a plan for an instruction that started but never finished. If two parties can work on the same Loop, they need to agree on who goes next.

## Applicability

Use Backlog when something other than the loop itself needs to see or steer it: a person approving instructions, a debugger, another agent taking over, or a process that must resume after a restart. A short agent that always runs straight through doesn't need it.

## Related patterns

- Human-in-the-Loop (HITL). A person reviews the instruction in progress and approves or changes it before it runs.
- Loop Handoff. Another agent or a person takes over the Loop. The backlog shows them what is in progress and what is already done.
- [Gearbox](gearbox.en.md). Builds on the backlog. Backlog holds the instruction in progress, and Gearbox decides when it runs. The two work as a pair, and [Mozaik Agent](https://github.com/jigjoy-ai/mozaik-agent) uses both.

## Conclusion

An agent loop usually lives only inside the code that runs it. Backlog gives it a place, like a team's backlog: what is in progress now and what is already done.

Once the loop can be seen, it can be shared. A person can check the next instruction, another agent can take over, and a Gearbox can decide when the loop moves. All of it works without changing how the model or the tools are called.

## References

[Mozaik Agent](https://github.com/jigjoy-ai/mozaik-agent) models the loop this way. Backlog was first published on this site as the Loop Breakpoint pattern.
