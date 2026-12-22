# LLM Gateway：大模型网关

> 系列：[AI 智能体设计模式](README.md)｜原文：[LLM Gateway](https://www.aipatterns.io/design-patterns/llm-gateway)
>
> 作者：[Miodrag Vilotijevic (@Mijuraaa)](https://x.com/Mijuraaa)
>
> 中文译文

![客户端把推理请求发送给 LLM 网关，由网关将其路由到 OpenAI、Anthropic 或 Gemini。](images/llm-gateway/thumbnail.png)

*这是一种集成模式，让应用通过同一个接口调用不同提供商的语言模型。*

## 意图

让应用通过统一接口调用不同提供商的语言模型。网关负责处理各家协议的差异，同时让应用能明确知道每个模型支持哪些功能。

## 适用场景

遇到以下需求时，可以考虑使用大模型网关。

- 智能体的运行框架要接入多家模型提供商，业务代码又不能依赖各家的 SDK 和消息格式。
- 不同的推理请求可能需要使用不同的模型。
- 需要用统一的格式表示上下文、工具定义和推理结果。
- 如果所选模型不支持请求中的某些选项或选项组合，必须在调用模型前拒绝该请求。

应用需要一套稳定的接口，可同一种操作在不同提供商那里，含义可能并不相同。网关要统一常用操作的调用方式，也要让调用方清楚模型之间有哪些差异。即使调用方式相同，换个模型，工具调用的方式和输出质量也可能随之改变。

## 结构

下图用 Mozaik 中的类名标出各个角色，省略了各家提供商的 SDK 和映射器的具体实现。

![LLM 网关的类图。DefaultInferenceRunner 实现 InferenceRunner，选择 GenerativeModel 实例，并通过 InferenceRequestValidator 校验请求。每个 GenerativeModel 对应一个 InferenceEndpoint。OpenAIResponses 和 AnthropicMessages 实现 InferenceEndpoint，而 InferenceEndpoint 把格式转换委托给 InferenceEndpointMapper。](images/llm-gateway/class-diagram.png)

## 参与者

| 参与者 | 职责 |
| --- | --- |
| **Client** | 通过统一接口提交推理请求。 |
| **Gateway**<br>`DefaultInferenceRunner` | 根据请求中的名称查找模型，校验请求，再调用该模型对应的推理端点。 |
| **Model Descriptor**<br>`GenerativeModel` | 记录模型支持哪些功能，以及调用该模型要用哪个端点。 |
| **Request Validator**<br>`InferenceRequestValidator` | 检查所选模型是否支持请求中的各项设置。 |
| **Provider Adapter**<br>`InferenceEndpoint` | 对外提供统一的推理接口，内部调用相应提供商的 SDK。 |
| **Mapper**<br>`InferenceEndpointMapper` | 把请求转换成提供商要求的格式，再把提供商返回的响应转换成统一的结果格式。 |

客户端和网关约定用 `InferenceRequest` 表示推理请求，用 `InferenceResult` 表示推理结果。

## 实现

在 Mozaik 中，`DefaultInferenceRunner` 充当网关。它的 `run` 方法先根据请求中的模型名称找到对应的 `GenerativeModel`，再根据该模型声明的能力校验请求。校验通过后，就调用模型对应的端点。

下面的代码只展示这个过程，省略了构造函数所需的依赖和流式处理逻辑。

```typescript
async run(input: InferenceRequest): Promise<InferenceResult> {
  const model = this.supportedModels.find(
    candidate => candidate.specification.name === input.model,
  );

  if (!model) {
    throw new Error(`Unsupported model: ${input.model}`);
  }

  this.requestValidator.validate(input, model.specification);
  return model.endpoint.infer(input);
}
```

以 `OpenAIResponses` 和 `AnthropicMessages` 为例，端点先通过映射器转换请求格式，再调用提供商的 SDK。收到完整响应后，端点再通过映射器把它转换成 `InferenceResult`。要接入一家新的提供商，只需实现相应的端点和格式映射，并为它的模型添加描述符。网关分发请求的逻辑可以保持不变。

校验时，网关会根据模型的能力声明，检查它是否支持请求中用到的工具调用、结构化输出、推理强度设置、流式传输以及各种类型的上下文数据。模型支持的功能发生变化时，也要及时更新能力声明。

对于流式请求，网关仍按同样的方式选择模型、校验请求。以本文分析的 OpenAI 和 Anthropic 适配器为例，推理过程中的事件保留了各自的格式，只有最后的 `inference.output` 事件采用统一格式。客户端可以用同一套代码处理最终结果。如果还要在推理过程中逐个处理事件，就得分别了解两家提供商如何定义这些事件、用什么格式传递数据。

自动回退、重试和按成本选择路由需要另行制定策略。网关的请求分发机制本身不提供这些功能。

## 影响

### 收益

- 降低耦合。智能体只依赖统一的推理接口，无须直接调用各家提供商的 SDK。
- 缩小改动范围。提供商修改协议时，改动主要集中在对应的端点和映射器里。
- 提前发现兼容性问题。网关在发出请求前就能发现哪些选项不受所选模型支持。
- 便于扩展和测试。新增的端点和测试替身都可以实现同一个接口。

### 代价

- 模型不能随意互换。即使接口相同，不同模型的行为、调用工具的方式和输出质量也可能不同。
- 格式转换并不总是简单。某家提供商支持的上下文数据或功能，在另一家可能找不到完全对应的形式。开发者得逐项决定如何处理这些差异。
- 需要持续维护。提供商的接口或模型能力发生变化时，适配器和能力声明也要随之更新。
- 客户端可能仍会依赖某家提供商。比如，客户端一旦直接处理这家提供商特有的错误、原始响应或流式事件，换用其他提供商时就可能需要改代码。
- 调用链多了一层。查找模型、校验请求和转换格式都需要额外的组件，测试和排查故障时也要考虑这些组件。

## 相关模式

- Adapter（适配器模式）。端点把各家提供商的 API 封装成统一的推理接口，格式转换则由映射器单独负责。
- Facade（外观模式）。客户端只需调用网关这一个入口，就能完成模型查找、请求校验和对提供商的调用。
- Strategy（策略模式）。不同端点实现了不同的推理调用方式。网关通过模型描述符选择相应的端点。
- Bridge（桥接模式）。把模型描述符和推理端点分开，多个模型就可以共用同一套协议实现。这种分工与桥接模式的思路相近，但结构上并不完全符合 GoF 对桥接模式的定义。
- Decorator（装饰器模式）。可以在推理接口外再包一层，加入日志记录、用量统计、重试或缓存功能，无须改动提供商的适配器。

## 来源

实现参考：Mozaik [v4.1.0](https://github.com/jigjoy-ai/mozaik/tree/v4.1.0)
