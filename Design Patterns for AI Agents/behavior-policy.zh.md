# Behavior Policy：行为策略

> 系列：[AI 智能体设计模式](README.md)｜原文：[Behavior Policy](https://www.aipatterns.io/design-patterns/behavior-policy)｜[英文原文](behavior-policy.en.md)
>
> 作者：[Miodrag Vilotijevic (@Mijuraaa)](https://x.com/Mijuraaa)
>
> 中文译文
>
> 标注：Original（原创）

*一种行为型设计模式：让 AI 智能体随着上下文变化，在运行时切换行为。*

## 意图

把智能体的各项行为定义为相互独立的规则。每条规则描述一种智能体能够识别的情境，以及它可以采取的动作。根据智能体当前的上下文评估这些规则，使同一个智能体在任务过程中可以做出不同的响应。

## 问题

设想两个编码智能体在同一个项目上工作。一个智能体读取文件并准备了一次编辑。在它推理期间，另一个智能体修改了该文件。第一个智能体的目标和待处理的工具调用都没有变，但这次编辑是基于更早的版本准备的。现在它需要重新读取文件，重新考虑这次修改。

给文件工具加一个版本检查并不难。接着又有审查者要求：修改某个特定文件前需要先审批。独自工作的智能体通常可以直接继续；拿着过期编辑的智能体应当重新考虑；正在等待审查的智能体则应当等待。每种行为单独来看都合理。但如果把三者全放进工具里，文件编辑就要为推理和协作层面的决策负责；如果把它们全放进循环里，循环又会背上同样的负担。

怎样才能让智能体获得处理新情境的方式，同时保持智能体运行机制稳定不变？

## 解决方案

把每种行为表示成一条规则，将条件与动作配对。把智能体可用的规则归入一个策略（policy）。每当智能体到达一个决策点，就根据当时可获得的事实评估这个策略。

三个操作构成了这个模式的骨架。

1. 观察情境。捕获对本次决策重要的事实，例如待处理的编辑、智能体读取到的修订版本，以及当前修订版本。
2. 评估规则。用这些事实逐一检验相关条件。当多个行为可能同时适用时，由策略决定如何处理它们之间的重叠。
3. 应用行为。把动作所需的输入交给它。当动作的结果或外部事件改变了情境，就在下一个决策点重新评估。

在一次运行过程中，规则本身可以保持不变。片刻前还可以应用编辑的智能体，现在会因为某个事实发生变化而重新考虑这次编辑。开发者还可以扩展策略，为智能体增加新的行为。

## 结构

![Behavior Policy 模式的类图。智能体结合当前上下文评估策略。策略包含多条行为规则，每条规则引用一个条件、一个输入解析器和一个命令。](images/behavior-policy/class-diagram.png)

这张图展示的是概念模型。Mozaik 把规则表示成一份定义，按名称引用一个条件、一个输入解析器和一个命令。

## 参与者

| 参与者 | 职责 |
| --- | --- |
| **Agent** | 到达决策点，并提供决定如何行动所需的上下文。 |
| **Agent context** | 描述该时刻的情境，可以包含关于智能体自身、其环境和同伴的事实。 |
| **Policy** | 把智能体可用的行为组织在一起，并定义适用的规则如何生效。 |
| **Behavior rule** | 把一种可识别的情境与一个动作关联起来。 |
| **Condition** | 判断某条规则所描述的情境是否成立。 |
| **Input resolver** | 把当前智能体上下文映射为命令所需的输入。 |
| **Command** | 执行响应，或者返回一条由 agent harness 执行的指示。 |

## 协作

智能体遇到一次待处理的文件编辑。它的 harness 把智能体读取到的修订版本和当前工作区中的修订版本一并交给策略。条件检查这些事实。当对应规则适用时，输入解析器从上下文中提取文件路径。命令接收这个路径，并返回一条指示，告诉 harness 接下来怎么处理。

![编辑策略的时序图。agent harness 请求规则引擎应用该策略。规则引擎测试条件、解析编辑输入、调用命令，并返回一条指示。当文件修订版本匹配时，harness 应用编辑；当文件已经变化时，harness 重新读取文件，并再次应用策略。](images/behavior-policy/sequence-diagram.png)

重新考虑一次编辑会创建一个新的决策点。智能体也会检查修改后的编辑，因为同伴可能又改动了文件。

## 实现

下面的 TypeScript 示例使用了 [Mozaik Rule Engine](https://github.com/jigjoy-ai/mozaik-rule-engine) 中的规则定义、条件、解析器、命令和策略评估 API。编辑上下文与指示都是这个示例专用的。

### 1. 为智能体所处的情境建模

```typescript
type EditContext = {
    path: string
    readRevision: string
    currentRevision: string
}

type EditInput = { path: string }
```

当一次编辑处于待处理状态时，harness 会评估这个策略。它已经持有拟议的编辑，所以规则只需要包含可能改变决策的事实。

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

### 3. 解析动作输入

```typescript
@InputResolver({ name: "edit-input" })
class ResolveEditInput implements InputResolverContract<EditContext, EditInput> {
    async resolve(edit: EditContext): Promise<EditInput> {
        return { path: edit.path }
    }
}
```

两个动作都需要文件路径。修订版本的比较属于条件。

### 4. 把行为表示成命令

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

harness 负责处理这些指示。对于第一种，它按照预期的修订版本尝试执行待处理的写入；对于第二种，它丢弃过期的修改提案，读取最新内容，并把内容返回给模型。

### 5. 组合智能体的策略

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

示例中的两个条件互斥。对于那些条件可能重叠的策略，Mozaik 会执行优先级最高的匹配项。另一种实现可以同时应用多个相互兼容的行为，例如记录审查请求并通知审查者。

### 6. 在决策点评估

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

评估过程会找出条件成立的规则，解析该规则的输入，并调用它的命令。缺少输入解析器会被视为错误。没有匹配的规则，或者命令未注册，都表示没有可应用的内容。

## 示例

两个智能体正在把一个函数迁移到新模块。第一个智能体基于修订版本 17，准备修改该函数的调用方。就在它写入之前，第二个智能体移动了函数，并提交了修订版本 18。第一个智能体的策略指示它重新读取文件。它发现计划中的一处修改已经存在，于是准备了一份更小的改动。

到了下一个决策点，智能体已经读取了修订版本 18，而工作区仍然是修订版本 18。同一个策略现在指示它应用那份较小的编辑。整个任务中，它的目标、工具和规则定义都保持不变。

## 影响

### 收益

- 行为可以独立演进。开发者可以通过一个条件和一个动作引入审查要求，同时保持智能体循环不变。
- 同一个智能体能应对更多情境。环境的变化、工具的结果或同伴发来的消息，都可能让另一种响应在同一个任务中变得适用。
- 决策可以直接测试。测试只需提供两个修订版本，就能验证返回的指示，无需运行推理或修改文件。

### 代价

- 上下文必须暴露相关事实。如果智能体只记录文件路径，就无法识别自己拟议的编辑已经过期。
- 规则之间可能相互作用。如果一次编辑既已过期又在等待审批，策略需要说明：智能体应当先重新考虑这次编辑，还是直接为当前提案申请审批。
- 事实可能在评估之后发生变化。对于共享文件，写入操作本身必须校验预期的修订版本。出现冲突时，智能体就得到了一个需要重新评估的新情境。

## 适用场景

如果同一个智能体在同一个决策点需要根据执行过程中发生的事情做出不同响应，就适合使用 Behavior Policy。典型场景包括：编码智能体与同伴协调编辑；研究智能体在证据冲突时寻找另一个来源；客服智能体在客户对拟议解决方案提出异议时请求人工审查。

当这些响应各自有独立的变更理由，而把它们逐一写进循环会让智能体更难扩展时，这个模式就体现了价值。

## 相关模式

- [Gearbox](gearbox.zh.md)。把待处理指令保持在挂起状态，直到当前模式允许它运行。Behavior Policy 可以利用这个暂停点来决定智能体应当如何响应。
- Specification。封装一个条件，例如某个修订版本是否为最新。行为规则把这个条件与一个动作连接起来。
- Command。封装规则调用的动作。当不同情境需要同一种响应时，多条规则可以复用同一个命令。

## 结论

编码智能体可能已经准备了一份有效的编辑，但到真正写入时仍然需要重新考虑。Behavior Policy 让这种改变主意在设计中有了一处明确的位置。开发者定义智能体能识别的情境以及它能采取的动作；随着任务展开，智能体会再次评估这些规则，从而改变自己的行为。

## 参考

实现：[Mozaik Rule Engine](https://github.com/jigjoy-ai/mozaik-rule-engine)——用 TypeScript 实现的规则引擎。

相关模式：[Gearbox](gearbox.zh.md)——智能体在下一条指令运行前可以查询规则的操控点。
