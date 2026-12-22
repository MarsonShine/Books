# LLM Gateway：大模型网关

> 系列：[AI 智能体设计模式](README.md)｜原文：[LLM Gateway](https://www.aipatterns.io/design-patterns/llm-gateway)｜[英文原文](llm-gateway.en.md)
>
> 作者：[Miodrag Vilotijevic (@Mijuraaa)](https://x.com/Mijuraaa)
>
> 中文译文

![客户端把推理请求发送给 LLM 网关，由网关将其路由到 OpenAI、Anthropic 或 Gemini。](images/llm-gateway/thumbnail.png)

*一种集成模式，为调用不同提供商的语言模型提供统一接口。*

## 意图

为调用不同提供商的语言模型提供统一接口，同时隔离各提供商特有的协议，并明确保留模型能力上的差异。

## 适用场景

在以下情况下使用这个模式：

- 智能体运行时需要支持多个 LLM 提供商，同时又不想把各家 SDK 和消息格式写进智能体逻辑。
- 模型选择必须能随每次推理请求而不同。
- 上下文、工具定义和推理结果需要一种统一的表示方式。
- 模型能力与请求选项中不受支持的组合，必须在调用前被拒绝。

核心设计张力来自稳定的应用接口与各提供商各异语义之间的矛盾。抽象层应当统一通用操作，但不应暗示所有模型在行为上都可以相互替换。

## 结构

下图使用 Mozaik 的实现类名展示主要角色。图中省略了各提供商的 SDK 和具体的映射器类。

![LLM 网关的类图。DefaultInferenceRunner 实现 InferenceRunner，选择 GenerativeModel 实例，并通过 InferenceRequestValidator 校验请求。每个 GenerativeModel 对应一个 InferenceEndpoint。OpenAIResponses 和 AnthropicMessages 实现 InferenceEndpoint，而 InferenceEndpoint 把格式转换委托给 InferenceEndpointMapper。](images/llm-gateway/class-diagram.png)

## 参与者

| 参与者 | 职责 |
| --- | --- |
| **Client** | 通过统一接口提交推理请求。 |
| **Gateway**<br>`DefaultInferenceRunner` | 解析请求的模型，校验请求，并把推理委派给对应的端点。 |
| **Model Descriptor**<br>`GenerativeModel` | 把模型的能力规格与一个端点实现关联起来。 |
| **Request Validator**<br>`InferenceRequestValidator` | 对照所选模型声明的能力检查请求选项。 |
| **Provider Adapter**<br>`InferenceEndpoint` | 把提供商 SDK 的调用封装在统一的推理操作之后。 |
| **Mapper**<br>`InferenceEndpointMapper` | 把统一请求转换为提供商格式，并把提供商响应转换为统一结果。 |

`InferenceRequest` 和 `InferenceResult` 构成客户端与网关之间的共享数据契约。

## 实现

Mozaik 用 `DefaultInferenceRunner` 实现网关。它的 `run` 操作按请求中的模型名称选择 `GenerativeModel`，依据模型规格校验请求，并调用关联的端点。

下面的代码展示了核心协作过程。这是一个精简片段，省略了构造函数依赖和流式传输。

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

`OpenAIResponses` 和 `AnthropicMessages` 这样的端点会把格式转换委托给映射器，调用提供商 SDK，并把完整响应映射为 `InferenceResult`。新增一个提供商只需要提供端点、合适的映射和模型描述符；网关的分发算法保持不变。

校验范围包括模型声明支持的特性，例如工具调用、结构化输出、推理力度、流式传输以及上下文项类型。随着模型演进，能力声明必须持续维护。

流式传输也走同一套选择和校验流程。在检查过的 OpenAI 和 Anthropic 适配器中，中间事件仍保留各提供商特有的形式，最后才是一个统一的 `inference.output` 事件。因此，最终结果可移植，并不意味着流式语义也统一。

自动回退、重试和基于成本的路由属于另外的策略，不由这套分发机制提供。

## 影响

### 收益

- 降低耦合。智能体逻辑依赖推理契约，而不是各家提供商的 SDK。
- 变化局部化。提供商协议的变更集中在端点和映射器中。
- 兼容性明确。能力校验会在调用提供商之前识别不受支持的请求。
- 易于扩展和测试。新增端点或测试替身都可以实现同一个接口。

### 代价

- 可替换性不完整。统一接口无法保证模型行为、工具语义或输出质量等价。
- 转换复杂度高。上下文项和提供商特性可能没有完全对等的概念，映射时需要有意处理这些差异。
- 维护负担。适配器和能力规格必须跟进提供商的变化。
- 抽象泄漏。原始错误、未加工的响应数据和流式事件，可能再次把对提供商的依赖带进客户端。
- 额外的间接层。模型解析、校验和映射增加了需要测试和诊断的组件。

## 相关模式

- Adapter。每个端点把某个提供商的 API 适配到统一的推理契约；映射器负责隔离数据转换。
- Facade。网关为模型查找、校验和提供商调用提供单一入口。
- Strategy。端点实现提供可以相互替换的推理机制，并通过模型描述符选择。
- Bridge。把模型描述符与端点分离，可以让多个模型共用同一套协议实现；这是一种相关的关注点分离，而不是严格意义上的 GoF Bridge 结构。
- Decorator。日志、计量、重试或缓存都可以包装推理接口，而不改动提供商的适配器。

## 来源

实现参考：Mozaik [v4.1.0](https://github.com/jigjoy-ai/mozaik/tree/v4.1.0)
