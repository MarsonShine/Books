# LLM Gateway 校对记录

- 原文：<https://www.aipatterns.io/design-patterns/llm-gateway>
- 英文：`Design Patterns for AI Agents/llm-gateway.en.md`
- 中文：`Design Patterns for AI Agents/llm-gateway.zh.md`
- 日期：2026-12-22

## 第一轮：对照英文原文

- 核对 Intent、Applicability、Structure、Participants、Implementation、Consequences（Benefits/Liabilities）、Related patterns、Sources 全部小节；1 张参与者表、1 段代码、2 张图片与 1 个外链均对应。
- 检查 GoF 模式名保留英文：Adapter、Facade、Strategy、Bridge、Decorator，避免与中文正文混淆。
- 修订：
  - `Model selection must vary between inference requests` 原译「每次……都可能需要」弱化了约束，改为「模型选择必须能随每次推理请求而不同」。
  - 将「核心设计张力，在于……」改为「核心设计张力来自……之间的矛盾」，并改「统一共同操作」为「统一通用操作」。
  - 将遗漏的 `streaming` 译名统一为「流式传输」，与「流式处理」混用处一并修正。

## 第二轮：中文通读与术语核对

- 通读全篇，确认 `Gateway`、`Model Descriptor`、`Request Validator`、`Provider Adapter`、`Mapper` 与表格中的实现类名对应；`DefaultInferenceRunner`、`InferenceEndpoint`、`InferenceEndpointMapper` 等保持代码格式。
- 复核「原生错误 / 未加工的响应数据 / 流式事件」三项抽象泄漏来源，与 `native errors, raw response data, and streaming events` 一一对应。
- 确认 `InferenceRequest`、`InferenceResult`、`inference.output`、`run` 等代码标识原样；代码注释未翻译。
- 确认两处本地图片路径和外链 `v4.1.0` 有效。
