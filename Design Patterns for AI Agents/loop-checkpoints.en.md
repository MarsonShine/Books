# Loop Checkpoints

> [Design Patterns for AI Agents](README.md) · Source: [Loop Checkpoints](https://www.aipatterns.io/design-patterns/loop-checkpoints)
>
> Author: [Miodrag Vilotijevic (@Mijuraaa)](https://x.com/Mijuraaa) · Badge: Original
>
> [中文译文](loop-checkpoints.zh.md)

![A checkpoint history for a coding agent. It read an issue, planned a fix, a failed edit of login.ts is dimmed, then a second attempt edited session.ts, tests passed, and a pull request was opened.](images/loop-checkpoints/thumbnail.png)

*A behavioral design pattern that gives AI agents version control over their execution.*

## Intent

Record each inference and each tool call as a checkpoint on an agent, and keep a cursor so execution can return to an earlier checkpoint without the agent interpreting the payload of that step.

## Problem

An agent loop accumulates context. Each inference adds the model's response. Each tool call adds its parameters and its result. The next inference reads what the earlier steps left behind.

While the work is going well, that record is the agent's memory. When a step is wrong, the same record becomes a burden. A failed edit, a rejected plan, or a tool result that does not belong to the task stays in the transcript. Later inferences reason over it, and the context grows longer than the task requires.

Starting again drops sound work. The steps that were right leave with the step that was wrong.

Cutting or summarizing the transcript replaces a precise state. The front of the transcript may hold the goal. A summary is an approximation of the context the agent would need in order to continue.

Replaying the loop repeats effects. The same files are written again, the same messages are sent, and the same paid calls are made.

This is version control for AI agents. Every inference and every tool call can be saved, and an earlier save can become the current context.

Hronika saves every inference and tool call as a checkpoint. If your agent's context gets messy or too long, you can step back to an earlier checkpoint.

The design question is how to keep those revisions without making the history responsible for the shape of the context.

## Motivation

Consider a coding agent asked to fix a bug. It reads the issue, plans a change, edits a file, and runs the tests. The tests fail. The context now contains the failed edit and the failure. The following inference is drawn toward repairing that attempt, even when the better course is to return to the plan and change a different file.

The figure at the top is that record. Each row is a checkpoint. The marked row is the cursor, the step the agent is on. The failed edit is still in the list, and it is no longer the current step.

Stepping back has to move that cursor. It does not have to know whether a checkpoint holds a list of messages, a tool's arguments, or a model's reply. Those payloads differ. The operation that moves the cursor is the same for all of them.

The agent already owns the list and the cursor. It is the object that can record a step and the object that can make an earlier step current.

## Solution

The Loop Checkpoint pattern records every inference and every tool call as a checkpoint on an agent, and keeps a cursor on the current one.

A checkpoint is one step. A request carries its parameters. A result carries its result. The agent stores them in order. The cursor is the index of the step the agent is on.

The pattern introduces three operations:

- Append. Record a checkpoint at the cursor and advance the cursor onto it.
- Undo. Move the cursor back one checkpoint.
- Redo. Move the cursor forward one checkpoint.

Undo and redo leave the checkpoints in place and change only the cursor. Append after an undo replaces the checkpoints after the cursor. That tail is the redo path, and a new attempt takes its place.

The central principle is: every inference and every tool call is a checkpoint, and the cursor is the checkpoint the agent continues from.

This is the Memento pattern. The agent externalizes one step as a checkpoint and can restore that step later. The checkpoint is the memento. The checkpoint history is the caretaker: it keeps the checkpoints and the cursor, and it does not interpret `parameters` or `result`.

## Structure

The pattern has three participants: an agent, a checkpoint, and a checkpoint history.

![Class diagram of the Loop Checkpoint pattern. The agent creates a checkpoint and can restore one. CheckpointHistory contains checkpoints and a cursor, and can append, undo, redo, and read the current checkpoint. A checkpoint has an id, a type, and parameters or a result.](images/loop-checkpoints/class-diagram.png)

## Participants

| Participant | Responsibility |
| --- | --- |
| **Agent**<br>`Agent · originator` | Creates a checkpoint for a step through `createCheckpoint()`, and reads a checkpoint again through `restore(checkpoint)` when that step becomes current. It understands the payload. |
| **Checkpoint**<br>`Checkpoint · memento` | One recorded step. `inference_request` and `tool_call_request` carry `parameters`. `inference_result` and `tool_call_result` carry `result`. |
| **Checkpoint history**<br>`CheckpointHistory · caretaker` | Keeps `checkpoints` and the `cursor`. Records a step through `append(checkpoint)`, moves the cursor through `undo()` and `redo()`, and returns the current step through `getCheckpoint()`. It does not interpret the payload. In the service this participant is the `Agent` class. |

## Collaborations

When an inference or a tool call is about to run, or when it has returned, that step is appended. The cursor advances onto the new checkpoint. `getCheckpoint` is then that step.

Undo moves the cursor back one checkpoint. Redo moves it forward, as long as the checkpoints after the cursor are still there. The payloads are not rewritten. The current step changes because the index changes.

If a new checkpoint is appended after an undo, the checkpoints after the cursor are replaced. The abandoned tail was the redo path. The new attempt continues from the cursor.

Moving the cursor changes which step is current. A file the agent already wrote stays written, and a message it already sent stays sent. Returning the workspace itself to an earlier point is a separate operation. The pattern versions the steps the agent took.

## Implementation

The following implementation is the domain model in Hronika's checkpoints service. An agent keeps its checkpoints and a cursor. A checkpoint is one request or one result. The service also keeps the agent's owner and project. Those fields are omitted here. They do not change how a checkpoint is recorded or how the cursor moves.

### 1. Record one step as a checkpoint

A checkpoint is a request or a result. Requests carry parameters. Results carry a result. The agent treats both payloads as values it stores and returns.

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

These four types are the recorded steps. `parameters` and `result` are `unknown` because the checkpoint history does not depend on their shape. A change to a prompt, a tool argument, or a model reply stays inside the checkpoint.

### 2. Keep the checkpoints and the cursor on the history

The caretaker is the checkpoint history. The cursor is the index of the current checkpoint. A new history starts with an empty list and a cursor of `-1`, before any step. In the service this history is kept by `Agent`.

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

`append` writes the new checkpoint at the position after the cursor and drops whatever followed. The cursor then advances onto the checkpoint just written.

`undo` and `redo` move the cursor and return the checkpoint it lands on. They do not change a checkpoint. Undo from the first checkpoint moves the cursor to before any step, and there is then no current checkpoint. Redo on the last checkpoint leaves the cursor where it is. The application that persists the agent refuses a move that does not land on a checkpoint.

### 3. Append a checkpoint after the step

A request is recorded before it runs. Its result is recorded when it returns. Both are appends.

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

After the second append, `getCheckpoint` returns the tool-call result. The request is the checkpoint before it. An inference is recorded the same way, as `inference_request` and then `inference_result`.

### 4. Step back, and step forward again

Stepping back is moving the cursor. The checkpoints stay where they are, which is what makes redo possible.

```typescript
const previous = agent.undo()

const again = agent.redo()
```

`previous` is the checkpoint the cursor moved onto. `again` is the one it left, if no new checkpoint was appended in between. The application that asks for undo or redo persists the agent afterward. It chooses a direction. It does not read `parameters` or `result` in order to move the cursor.

## Example

Return to the coding agent in the figure.

The agent appends a checkpoint for reading the issue, then one for the plan, then a tool-call request that edits `login.ts`, then the result of the tests. The tests fail. The cursor is on that result, so the next inference would continue from the failure.

Undo moves the cursor back one checkpoint at a time. After the failed result and the edit have been stepped back over, the cursor is on the plan. Those later checkpoints are still in the list, after the cursor. Redo can return to them. They are not the current step.

The second attempt appends a tool call that edits `session.ts`. Append replaces the checkpoints after the cursor, so the failed edit and the failed tests leave the list. The cursor advances onto the new attempt. The tests pass, and the agent appends the pull request. The cursor is on that checkpoint.

The workspace may still contain the edit to `login.ts`. Moving the cursor changed which step is current. Changing the files back is a further tool call, recorded as its own checkpoint, once the agent is continuing from the plan.

## Consequences

### Benefits

- Version control for the agent's execution. Every inference and every tool call is a checkpoint. The cursor is the revision the agent is on, and undo and redo move it.
- An opaque step. The agent stores parameters and results without depending on their shape. A prompt, a tool argument, and a model reply can change without a change to append, undo, or redo.
- Redo survives an undo. Undo moves the cursor and leaves the later checkpoints in place. The abandoned attempt can be returned to, until a new checkpoint is appended.
- One operation for every step. Inference requests, tool-call requests, and both kinds of result are appended and stepped through in the same way.

### Liabilities

- A step can be large. Parameters and results are stored as they were recorded. A long prompt or a large tool result is the size of that checkpoint. The cursor move itself does not copy them.
- External effects remain. The cursor can leave a tool-call result behind. The world may already contain the writes, messages, and charges of that call.
- The world may have moved. A file, an issue, or a collaborator may have changed since the checkpoint was taken. The step still holds the parameters or the result recorded then.
- Undo moves one step. Returning to the plan takes one undo for each checkpoint after it. A new append then replaces the redo path, so the abandoned tail is not kept beside the new attempt.
- The cursor is the policy. The pattern provides append, undo, and redo. How many steps to step back, and when a person must choose, are decisions the application still has to make.

## Applicability

Use Loop Checkpoints when an agent's context is part of the work product, and execution must be able to return to a precise earlier state.

Typical applications include:

- Coding agents. Leave a failed edit behind and continue from the plan.
- Long-running tasks. Step back before a context is compacted, and keep the state that was compacted from.
- Debugging a run. Inspect the context at a chosen inference or tool call.
- Human choice. Let a person select the revision the agent should continue from.

The pattern earns less in a short loop whose context is discarded at the end of a single request, and in a setting that must not retain prior states.

## Related patterns

- [Backlog](backlog.en.md). Keeps the instruction in progress and the list of instructions that are done. Checkpoints let the agent move back and forth through that list.
- [Gearbox](gearbox.en.md). Decides whether the pending instruction runs now or waits. A checkpoint records the request or the result. A loop can hold an instruction in a waiting gear and, once it is known or has finished, append a checkpoint.
- Command. Encapsulates an operation and can provide a way to undo that operation's effect. Moving the cursor returns the agent to an earlier step. Undoing a write, a message, or a charge is the command's concern. The two patterns meet when both the steps and the workspace should return to an earlier point.

## Conclusion

An agent that can only move forward has a transcript. An agent that can return to a saved state has version control over its execution.

The agent keeps each request and each result, and the cursor selects the current one. Undo and redo move the cursor. Append records the next step, and after an undo it replaces the redo path.

Every inference and every tool call can be a checkpoint, and any earlier checkpoint can become the context the agent continues from.

## Hronika

[Hronika](https://hronika.io) is an implementation of this pattern: version control for AI agents.

Hronika saves every inference and tool call as a checkpoint. If your agent's context gets messy or too long, you can step back to an earlier checkpoint.

Undo moves the cursor back one checkpoint and leaves the later checkpoints in place, so the attempt can be redone. Appending the next step replaces that redo path and continues from the cursor.

A caller records a step, and undoes the last one, through the Hronika API. `save` appends the checkpoint. `undo` moves the cursor:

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

The checkpoint in `save` is the same step the agent stores: a type, and parameters or a result. `undo` is the cursor moving back. The figure at the top of this page is that list, with the cursor on the current step.

You can try it at [hronika.io](https://hronika.io).
