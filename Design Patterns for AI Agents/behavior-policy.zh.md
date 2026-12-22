# Behavior Policy：行为策略

> 系列：[AI 智能体设计模式](README.md)｜原文：[Behavior Policy](https://www.aipatterns.io/design-patterns/behavior-policy)
>
> 作者：[Miodrag Vilotijevic (@Mijuraaa)](https://x.com/Mijuraaa)
>
> 中文译文
>
> 标注：Original（原创）

*这是一种行为型设计模式。任务执行期间，AI 智能体可以根据上下文的变化调整自己的行为。*

## 意图

把智能体的每种行为定义为一条独立的规则，说明遇到什么情况时可以采取什么行动。任务执行期间，智能体反复根据当前的上下文检查这些规则。这样，即使任务目标没变，智能体也能随情况的变化调整做法。

## 问题

设想两个编码智能体在同一个项目上工作。智能体 A 读了一个文件，正在考虑怎么改。与此同时，智能体 B 修改了这个文件。等 A 准备把改动写入文件时，它的目标没变，打算调用的工具和参数也没变，可修改方案依据的已经是旧版文件了。A 得重新读取文件，看看原来的方案是否还适用。

给文件工具加个版本检查并不难。可接着，审查者又提出了一项要求，修改某个特定文件前必须先获得批准。智能体独自工作时通常可以直接写入。如果文件版本变了，它就得重新考虑怎么改。如果还没获得批准，它就得等一等。

这些做法单独看都很合理。可要是把判断逻辑全写进文件工具，工具就得决定什么时候让模型重新思考、什么时候等别人审批。把这些判断都写进智能体循环，循环也得承担同样的职责。

怎样才能让智能体学会应对新的情况，又不必改动它的运行机制？

## 解决方案

将智能体的每种行为定义为一条规则。每条规则都说明**在什么条件下，应该采取什么行动**。把这些规则组织在一起，就形成了行为策略（Behavior Policy）。

每当智能体需要决定下一步做什么时，就用这套策略判断当前该采取哪种行动。

这个过程分为三个步骤。

1. **了解当前情况。** 收集做出决策所需的信息。例如，智能体准备对文件做哪些修改？它最初读取的是哪个版本？文件现在又是哪个版本？
2. **判断哪些规则适用。** 逐一检查当前情况是否满足各条规则的条件。如果多条规则同时成立，就按策略规定的优先级选出一条，或一起执行几项互不冲突的动作。
3. **执行相应的动作。** 从上下文中取出命令需要的数据，调用相应的命令。例如，如果文件版本变了，就把文件路径传给 `reconsider-edit` 命令。这个命令会通知智能体的运行框架（harness）重新读取这个文件。

动作的执行结果或外部事件都可能改变当前情况。下次做决策时，智能体会用同一套规则重新判断。例如，智能体原本可以直接写入准备好的修改。可一旦其他智能体改动了文件，它就得先读一遍最新内容，再判断原来的方案是否还适用。

开发者也可以通过扩展策略，为智能体增加新的行为，而无需修改智能体循环本身。

## 结构

![Behavior Policy 模式的类图。智能体结合当前上下文评估策略。策略包含多条行为规则，每条规则引用一个条件、一个输入解析器和一个命令。](images/behavior-policy/class-diagram.png)

图中展示的是概念模型。在 Mozaik 中，定义一条规则时，要分别指定条件、输入解析器和命令的名称。

## 参与者

| 参与者 | 职责 |
| --- | --- |
| **Agent** | 在决策点提供当前的上下文，供规则引擎判断下一步该做什么。 |
| **Agent context** | 描述智能体当前的处境，可以包含智能体自身、运行环境和其他协作智能体的信息。 |
| **Policy** | 组织智能体可用的规则，规定多条规则同时成立时该如何执行。 |
| **Behavior rule** | 规定在什么情况下采取什么行动。 |
| **Condition** | 判断当前情况是否符合规则的要求。 |
| **Input resolver** | 从当前上下文中提取数据，整理成命令所需的输入。 |
| **Command** | 直接执行动作，或返回一条指示，交给 harness 执行。 |

## 协作

智能体准备写入修改时，harness 会把它最初读取的文件版本号和工作区里当前的版本号一并交给规则引擎。规则引擎比较这两个版本号，找出适用的规则。随后，输入解析器从上下文中取出文件路径，传给这条规则指定的命令。命令返回一条指示，告诉 harness 接下来该写入修改，还是重新读取文件。

![文件修改策略的时序图。harness 请求规则引擎评估策略。引擎检查条件、提取文件路径、调用命令并返回指示。版本一致时，harness 写入修改。版本不一致时，harness 重新读取文件，随后再次评估策略。](images/behavior-policy/sequence-diagram.png)

智能体根据最新内容调整好修改方案后，又到了决定能否写入的时候。此时还得再检查一次版本，因为其他智能体可能又改过这个文件。

> 上述流程可以总结为：
> ![](images/behavior-policy/03.png)

## 实现

下面的 TypeScript 示例使用 [Mozaik Rule Engine](https://github.com/jigjoy-ai/mozaik-rule-engine) 提供的 API 来定义规则、条件、输入解析器和命令，并评估策略。文件修改所需的上下文和命令返回的指示都是为这个示例专门定义的。

### 1. 定义做决策所需的上下文

```typescript
type EditContext = {
    path: string
    readRevision: string
    currentRevision: string
}

type EditInput = { path: string }
```

写入之前，harness 会先评估策略。具体要改哪些内容，harness 已经保存好了。这里只需提供两个版本号供规则引擎比较，再提供文件路径供命令使用。

### 2. 定义条件

```typescript
@Condition({ name: "revision-current" })
class RevisionCurrent extends ConditionContract<EditContext> {
    isSatisfiedBy(edit: EditContext) {
        return edit.readRevision === edit.currentRevision
    }
}

@Condition({ name: "revision-changed" })
class RevisionChanged extends ConditionContract<EditContext> {
    isSatisfiedBy(edit: EditContext) {
        return edit.readRevision !== edit.currentRevision
    }
}
```

### 3. 提取命令所需的参数

```typescript
@InputResolver({ name: "edit-input" })
class ResolveEditInput implements InputResolverContract<EditContext, EditInput> {
    async resolve(edit: EditContext): Promise<EditInput> {
        return { path: edit.path }
    }
}
```

两个命令都只需要文件路径。规则引擎在检查条件时已经比较过版本号了。

### 4. 用命令表示要执行的动作

```typescript
type EditDirective = {
    type: "apply-edit" | "reconsider-edit"
    path: string
}

@Command({ name: "apply-edit" })
class ApplyEdit implements CommandContract<EditInput, EditDirective> {
    invoke({ path }: EditInput): EditDirective {
        return { type: "apply-edit", path }
    }
}

@Command({ name: "reconsider-edit" })
class ReconsiderEdit implements CommandContract<EditInput, EditDirective> {
    invoke({ path }: EditInput): EditDirective {
        return { type: "reconsider-edit", path }
    }
}
```

两个命令都只返回指示，具体的文件操作由 harness 完成。收到 `apply-edit` 时，harness 会检查文件版本是否符合预期，并尝试写入修改。收到 `reconsider-edit` 时，它会放弃基于旧版本拟定的方案，重新读取文件，把最新内容交给模型。

### 5. 把规则组合成策略

```typescript
const editPolicy: PolicyDefinition = {
    rules: [
        {
            condition: "revision-current",
            inputResolver: "edit-input",
            command: "apply-edit",
        },
        {
            condition: "revision-changed",
            inputResolver: "edit-input",
            command: "reconsider-edit",
        },
    ],
}
```

示例中的两个版本号要么相同，要么不同，因此两条规则只会有一条成立。如果一项策略中有多条规则同时成立，Mozaik 只执行优先级最高的那一条。其他实现也可以同时执行几项互不冲突的动作，例如既记录审查请求，又通知审查者。

### 6. 在决策点评估策略

```typescript
const rule = await this.ruleEvaluator.findMatchingRule(policy, state)
if (!rule) {
    return undefined
}

const inputResolver = this.inputResolverRegistry.get(rule.getInput())
if (!inputResolver) {
    throw new Error(`Input ${rule.getInput()} not found`)
}

const input = await inputResolver.resolve(state)
const command = this.commandRegistry.get(rule.getCommand())
if (!command) {
    return undefined
}
return await command.invoke(input)
```

规则引擎先找出匹配的规则，再用这条规则指定的输入解析器准备参数，最后调用相应的命令。找不到输入解析器时，引擎会抛出异常。如果没有规则匹配，或匹配的规则指定的命令尚未注册，引擎就返回 `undefined`，不执行任何动作。

## 示例

两个智能体正在把一个函数迁移到新模块。智能体 A 读了文件的第 17 版，准备更新调用这个函数的代码。就在 A 写入之前，智能体 B 已经把函数移到了新模块，并提交了第 18 版。按照策略，A 重新读取文件，发现自己原本打算改的地方有一处已经改好了，于是只保留了其余改动。

A 再次准备写入时，它读到的和工作区里的都是第 18 版。同一套策略这次允许 A 写入余下的改动。从头到尾，A 的目标、工具和规则都没有变。

## 影响

### 收益

- 各种行为可以分别调整。例如，要增加审批要求，开发者只需为此定义一个条件和一个动作，无须改动智能体循环。
- 同一个智能体能应对更多情况。执行任务时，环境发生变化、工具返回结果，或其他智能体发来消息，都可能让智能体改用另一种做法。
- 可以直接测试决策逻辑。给出两个版本号，就能检查策略返回的指示是否符合预期，无须调用模型或修改文件。

### 代价

- 上下文必须包含做决定所需的信息。只记录文件路径，智能体就无从判断它准备修改的文件是否已经变了。
- 多条规则可能同时成立。比如，修改方案还在等审批，文件却已经被别人改了。智能体应该先调整方案，还是按原方案继续申请审批？策略必须明确规定怎么选。
- 从检查到写入之间，文件仍有可能被改动。因此，写入共享文件时还必须核对版本号。一旦发生冲突，智能体就得根据最新情况重新做决定。

## 适用场景

如果智能体每次执行到同一步时，都需要根据此前发生的事情决定接下来怎么做，就可以考虑使用 Behavior Policy。例如，编码智能体要和其他智能体协调对同一文件的修改，研究智能体遇到相互矛盾的证据时要另找资料来源，客服智能体在客户不接受解决方案时要请人工复核。

这些行为可能各自独立变化。如果每增加一种行为都要改动循环，智能体就会越来越难扩展。这时，把行为单独定义成规则就很有用。

## 相关模式

- [Gearbox](gearbox.zh.md) 决定下一条指令是立即执行还是先等待。等待期间，智能体可以评估行为策略，决定下一步怎么做。
- Specification（规约模式）把一个判断条件封装起来，例如文件版本是否仍为最新。行为规则再把这个条件和相应的动作关联起来。
- Command（命令模式）把规则要执行的动作封装成命令。不同情况下如果要采取同一种行动，多条规则就可以共用一个命令。

## 结论

编码智能体想好怎么改的时候，方案可能完全可行。等到真正写入时，文件却可能已经变了。Behavior Policy 把“什么时候该改变做法”明确写进规则里。开发者定义智能体能识别哪些情况、可以采取哪些行动。随着任务推进，智能体反复对照当前情况检查这些规则，决定是按原计划继续，还是换一种做法。

## 参考

实现：[Mozaik Rule Engine](https://github.com/jigjoy-ai/mozaik-rule-engine)——用 TypeScript 实现的规则引擎。

[Gearbox](gearbox.zh.md) 让智能体有机会在下一条指令执行前检查自己的行为规则。
