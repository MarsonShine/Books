# 读懂注意力机制

**从 Q、K、V 到现代 Transformer 注意力**

Transformer 如何跨 token 组合信息：从第一次点积到下一步解码。

[@techNmak](https://x.com/techNmak) · 《读懂 AI》系列手册第 01 册 · [下一册《读懂 KV 缓存》](understanding-kv-cache-zh.md)

[英文原版 PDF，共 33 页](asserts/understanding-attention/understanding-attention.pdf) · [阅读说明](#page-02) · [目录](#page-03) · [参考文献](#page-33)

> **拓展阅读 01**　[小林点了什么？从两张小票读懂注意力机制](attention-explained.md) 从点单和 C# 字典讲起，一步步算出第 14 页的第二行。

[更多 AI 与技术手册 →](https://thecuriousmak.substack.com/p/my-ai-handbooks) <https://thecuriousmak.substack.com/p/my-ai-handbooks>

---

<a id="page-02"></a>

## 阅读说明

想象模型正在处理一句话的最后一个词。对前面每个位置，它都要做两个决定：这个位置应该分到多少权重？它应该提供什么信息？在 Transformer 中，第一个决定取决于查询和键，第二个决定取决于值。

对于允许所有连接的单个注意力头，这两个决定可以写进同一个表达式。 [[3]](#ref-3)

Attention(Q, K, V) = softmax(QK<sup>⊤</sup> / √d<sub>k</sub>) V.

从里向外读这个式子。QK<sup>⊤</sup> 的每一行都保存了一个查询的分数；缩放让这些分数保持在可控范围内；softmax 把这一行的分数变成权重；再乘以 V，就是用这些权重组合各个值向量。

### 亲手算一行

第 12–14 页会让同样的三个 token 走完一个因果注意力头的每一步。试着自己算出第二行。你应该能说清楚：为什么它的第三个权重是零，前两个权重如何分配全部权重，以及为什么输出有两个坐标。

### 接着看形状

完整的提示词可能有几百行查询。而模型一次只生成一个 token 时，每个头通常只需要一行新查询。第 19–26 页会解释这种变化对运算量、缓存大小和内存流量意味着什么。

第 27–28 页的代码把前面的手算示例接到 PyTorch 上，并检查查询序列短于键序列时的情况。

### 前置知识与范围

阅读前你需要了解点积、矩阵乘法，以及“学习到的线性层”这一概念。本手册先讲清注意力运算，再介绍它的各种变体。手册也会在影响计算的范围内讨论位置处理、缓存和 GPU 执行。至于完整的推理服务系统，还要考虑调度、内存分配等额外问题。

Sources [[3]](#ref-3)　·　[读懂注意力机制 · @techNmak · 第 2 页](asserts/understanding-attention/understanding-attention.pdf#page=2)

---

<a id="page-03"></a>

## 目录

阅读说明　2

**运算本身**

| 节 | 标题 | 页码 |
| ---: | --- | ---: |
| 1 | [为什么会出现注意力机制](#page-04) | 4 |
| 2 | [查询如何组合各个值](#page-05) | 5 |
| 3 | [记号与张量形状](#page-06) | 6 |
| 4 | [Q、K、V 从何而来](#page-07) | 7 |
| 5 | [解读分数矩阵](#page-08) | 8 |
| 6 | [分数为什么需要缩放](#page-09) | 9 |
| 7 | [哪些连接是允许的？](#page-10) | 10 |
| 8 | [Softmax 与值的加权聚合](#page-11) | 11 |

**三个 token 的算例**

| 节 | 标题 | 页码 |
| ---: | --- | ---: |
| 9 | [查询、键与原始分数](#page-12) | 12 |
| 10 | [从掩码后的分数到权重](#page-13) | 13 |
| 11 | [从权重到输出向量](#page-14) | 14 |

**Transformer 内部**

| 节 | 标题 | 页码 |
| ---: | --- | ---: |
| 12 | [自注意力与交叉注意力](#page-15) | 15 |
| 13 | [多头注意力](#page-16) | 16 |
| 14 | [位置信息与旋转嵌入](#page-17) | 17 |
| 15 | [因果语言建模](#page-18) | 18 |
| 16 | [训练、预填充与解码](#page-19) | 19 |
| 17 | [KV 缓存](#page-20) | 20 |
| 18 | [跨头共享键和值](#page-21) | 21 |
| 19 | [多头潜在注意力](#page-22) | 22 |

**开销与执行**

| 节 | 标题 | 页码 |
| ---: | --- | ---: |
| 20 | [哪些开销按二次方增长？](#page-23) | 23 |
| 21 | [FlashAttention 如何分块处理一行](#page-24) | 24 |
| 22 | [FlashAttention 的四代演进](#page-25) | 25 |
| 23 | [稀疏注意力与局部注意力](#page-26) | 26 |

**实现与解释**

| 节 | 标题 | 页码 |
| ---: | --- | ---: |
| 24 | [PyTorch 参考实现](#page-27) | 27 |
| 25 | [PyTorch SDPA 与带缓存的解码](#page-28) | 28 |
| 26 | [排查实现错误](#page-29) | 29 |
| 27 | [常见误解](#page-30) | 30 |
| 28 | [注意力权重能解释什么](#page-31) | 31 |
| 29 | [追踪一个 token 穿过网络层](#page-32) | 32 |

[参考文献与延伸阅读](#page-33)　33

[读懂注意力机制 · @techNmak · 第 3 页](asserts/understanding-attention/understanding-attention.pdf#page=3)

---

<a id="page-04"></a>

## 1　为什么会出现注意力机制

考虑翻译一个长句。解码器在生成译文的某一部分时，可能需要开头几个词里的人名；生成另一部分时，又可能需要句末附近的动词。编码器到底该把什么交给解码器？

早期的序列到序列系统通常把整个源句压成一个向量交给解码器。所有后续步骤需要的信息，都必须保留在这一个向量里。

### 每一步使用不同的上下文

Bahdanau、Cho 和 Bengio 让解码器可以重新查看一组编码器状态。在第 t 个输出步，解码器为每个源状态 h<sub>j</sub> 分配一个权重 α<sub>tj</sub>。它的上下文为

c<sub>t</sub> = ∑<sub>j=1</sub><sup>S</sup> α<sub>tj</sub>h<sub>j</sub>,　∑<sub>j=1</sub><sup>S</sup> α<sub>tj</sub> = 1.

解码器状态一步步变化，同一组源状态上的权重分布也可以随之改变。这样，解码器每生成一个输出词，都能取出不同的混合结果。 [[1]](#ref-1)

![四个编码器状态 h₁–h₄ 汇入上下文 cₜ，对应权重分别为 0.2、0.6、0.1 和 0.1。](asserts/understanding-attention/encoder-states.png)

在这个例子中，第二个状态承担了 60% 的权重。到了第 t + 1 步，四个状态仍然都可用，即使此时解码器主要需要的是第四个状态。

### 从翻译走向自注意力

Luong 等人研究了解码器如何使用完整源句，或只关注局部区域。 [[2]](#ref-2) Transformer 还在每个序列内部使用注意力：编码器位置可以直接利用相邻位置的表示，解码器位置也可以利用自己的历史。 [[3]](#ref-3)

本手册介绍缩放点积注意力，也就是原始 Transformer 使用的打分规则。更早的翻译系统使用过其他打分函数。

Sources [[1]](#ref-1) [[2]](#ref-2) [[3]](#ref-3)　·　[读懂注意力机制 · @techNmak · 第 4 页](asserts/understanding-attention/understanding-attention.pdf#page=4)

---

<a id="page-05"></a>

## 2　查询如何组合各个值

先从一个查询和两个可用位置开始。每个位置提供一个键和一个值。键参与同查询的比较；值则是这个位置可以贡献给结果的向量。 [[3]](#ref-3)[[15]](#ref-15)

假设比较得到的权重是 0.75 和 0.25。如果两个值分别为 v<sub>1</sub> = (4, 0) 和 v<sub>2</sub> = (0, 8)，那么输出为 o = 0.75(4, 0) + 0.25(0, 8) = (3, 2)。

即使权重不变，改动任意一个值，结果也会改变。即使两个值都不变，改动查询也可能改变权重。

### 权重从哪里来？

对查询 q 和键 k<sub>j</sub>（各有 d<sub>k</sub> 个坐标），先为每个允许的位置 j 计算一个缩放后的分数。记这些位置组成的非空集合为 J。

z<sub>j</sub> = q<sup>⊤</sup>k<sub>j</sub> / √d<sub>k</sub>　比较查询与键 j，

a<sub>j</sub> = exp(z<sub>j</sub>) / ∑<sub>r∈J</sub> exp(z<sub>r</sub>)　在允许的键之间归一化，

o = ∑<sub>j∈J</sub> a<sub>j</sub>v<sub>j</sub>　组合对应的值。

这里 q、k<sub>j</sub>、v<sub>j</sub> 都是列向量。在下面的矩阵写法中，每个向量转置后占一行。输出的坐标数与一个值向量的坐标数相同。

### 一次计算多个查询

把查询、键和值分别堆叠成矩阵 Q、K、V。当所有位置都可用时，同样的三步写成

Z = QK<sup>⊤</sup> / √d<sub>k</sub>,　A = softmax(Z),　O = AV.

Softmax 分别作用于每一行。因此，两个查询可以从完全相同的一组值里取出不同的混合结果。

**一个有用的验证。** 如果所有可用的值都等于同一个向量 v，那么无论注意力权重怎样分布，输出都是 v——因为权重之和为 1。

Sources [[3]](#ref-3) [[15]](#ref-15)　·　[读懂注意力机制 · @techNmak · 第 5 页](asserts/understanding-attention/understanding-attention.pdf#page=5)

---

<a id="page-06"></a>

## 3　记号与张量形状

用 L 表示查询数，用 S 表示源位置数。每个源位置提供一个键和与之对应的值。这两个长度可以不同。 [[17]](#ref-17)

| 对象 | 形状（单个头） | 每一行保存什么 |
| --- | --- | --- |
| Q | L × d<sub>k</sub> | 某个输出位置上的查询 |
| K | S × d<sub>k</sub> | 某个源位置上的键 |
| V | S × d<sub>v</sub> | 该源位置上的值 |
| QK<sup>⊤</sup> | L × S | 每个键对应一个分数 |
| A | L × S | 对应的归一化权重 |
| O = AV | L × d<sub>v</sub> | 值向量混合后的结果 |

### 为什么维度能够对上

点积在共享的坐标维度 d<sub>k</sub> 上求和；随后的加权和在源位置维度 S 上求和。

(L × d<sub>k</sub>)(d<sub>k</sub> × S) → L × S,　(L × S)(S × d<sub>v</sub>) → L × d<sub>v</sub>.

前一个乘法完成打分计算，后一个乘法完成值的聚合。值的宽度 d<sub>v</sub> 可以和 d<sub>k</sub> 不同：模型可以用一种宽度比较位置，用另一种宽度把信息继续向后传。

### 批次轴与头轴

一种常见的张量布局中，一批 B 个样本具有以下形状：

Q: (B, H<sub>q</sub>, L, d<sub>k</sub>),

K: (B, H<sub>kv</sub>, S, d<sub>k</sub>),　V: (B, H<sub>kv</sub>, S, d<sub>v</sub>),

O: (B, H<sub>q</sub>, L, d<sub>v</sub>).

这里 H<sub>q</sub> 是查询头的数量，H<sub>kv</sub> 是键/值头的数量。在标准多头注意力中，两者相等。采用共享设计时，每个查询头会使用分配给它的 KV 头。 [[4]](#ref-4)[[9]](#ref-9)

**一个长方形例子。** 两个查询、五个源位置时，A 有十个元素。如果每个值有 64 个坐标，那么 O 的形状是 2 × 64。

Sources [[4]](#ref-4) [[9]](#ref-9) [[17]](#ref-17)　·　[读懂注意力机制 · @techNmak · 第 6 页](asserts/understanding-attention/understanding-attention.pdf#page=6)

---

<a id="page-07"></a>

## 4　Q、K、V 从何而来

一个 token 以隐藏特征向量的形式进入 Transformer 层。设有 n 个位置、模型宽度为 d<sub>model</sub>，该层接收的输入为 X ∈ ℝ<sup>n×d<sub>model</sub></sup>。自注意力头会对这个输入施加三个可学习的投影。为了清楚起见，这里省略偏置。 [[3]](#ref-3)

![输入 X 经投影得到用于比较的 Q 和 K，以及用于组合的 V。Q 和 K 的宽度为 dₖ，V 的宽度为 dᵥ。](asserts/understanding-attention/qkv-projections.png)

X (n × d<sub>model</sub>) → Q = XW<sub>Q</sub> (n × d<sub>k</sub>)　用于比较

X (n × d<sub>model</sub>) → K = XW<sub>K</sub> (n × d<sub>k</sub>)　用于比较

X (n × d<sub>model</sub>) → V = XW<sub>V</sub> (n × d<sub>v</sub>)　用于组合

对单个头，投影矩阵的形状为

W<sub>Q</sub>, W<sub>K</sub> ∈ ℝ<sup>d<sub>model</sub>×d<sub>k</sub></sup>,　W<sub>V</sub> ∈ ℝ<sup>d<sub>model</sub>×d<sub>v</sub></sup>.

每个矩阵都在各个位置之间共享。三个投影彼此不同，因为它们使用不同的可学习参数。

### 这种比较能学到什么

把隐藏状态 x<sub>i</sub> 和 x<sub>j</sub> 写成列向量。在缩放或任何依赖位置的变换之前，比较式为

q<sub>i</sub><sup>⊤</sup>k<sub>j</sub> = (W<sub>Q</sub><sup>⊤</sup>x<sub>i</sub>)<sup>⊤</sup>(W<sub>K</sub><sup>⊤</sup>x<sub>j</sub>) = x<sub>i</sub><sup>⊤</sup>W<sub>Q</sub>W<sub>K</sub><sup>⊤</sup>x<sub>j</sub>.

乘积 W<sub>Q</sub>W<sub>K</sub><sup>⊤</sup> 决定了哪些特征组合会提高或降低分数。把两个位置对调，这个分数通常也会改变。因此，这里的分数不必像对称的相似度度量那样表现。

### 投影在实现中怎样计算

一层可以把各个投影矩阵拼接起来，做一次更宽的矩阵乘法，再把输出拆成查询、键和值三段，就分别得到三个投影的结果。再经过一次形状重排，就能把头这一维显式地分出来。

模型之所以能在不同层学到不同的比较方式，是因为投影权重和输入的隐藏状态都可能变化。

Sources [[3]](#ref-3)　·　[读懂注意力机制 · @techNmak · 第 7 页](asserts/understanding-attention/understanding-attention.pdf#page=7)

---

<a id="page-08"></a>

## 5　解读分数矩阵

一次点积给出一个原始分数。第 i 行、第 j 列的项比较查询 i 与键 j。写出几个元素，就能看清转置的作用。

QK<sup>⊤</sup> 的第一行是 q<sub>1</sub><sup>⊤</sup>k<sub>1</sub> … q<sub>1</sub><sup>⊤</sup>k<sub>S</sub>，第二行是 q<sub>2</sub><sup>⊤</sup>k<sub>1</sub> … q<sub>2</sub><sup>⊤</sup>k<sub>S</sub>，依此类推，直到第 L 行的 q<sub>L</sub><sup>⊤</sup>k<sub>1</sub> … q<sub>L</sub><sup>⊤</sup>k<sub>S</sub>。

转置 K 后，每个键变成一列，两个坐标维度就被摆到相邻位置，可以直接做矩阵乘法。

### 两个查询、四个键

假设依次给出四个键：(1, 0)、(0, 1)、(1, 1) 和 (−1, 0)。使用查询 q<sub>1</sub> = (2, 1)<sup>⊤</sup> 和 q<sub>2</sub> = (0, 3)<sup>⊤</sup>。

![两行四列的分数矩阵：第一个查询的得分为 2、1、3、−2，第二个查询的得分为 0、3、3、0。旁边列出了点积的计算过程。](asserts/understanding-attention/score-matrix.png)

第一个查询给 k<sub>3</sub> 的分数最高。第二个查询只对第二个坐标有反应，所以它给 k<sub>2</sub> 和 k<sub>3</sub> 的分数并列。两个查询看到的是同一组键。

### 负分能告诉我们什么？

−2 在一个查询行里可能是最低分，在另一个查询行里却可能是最高分。要把一行变成权重，还需要这一行里的其他分数、缩放系数以及允许使用的位置。单个原始分数无法告诉我们：某个值最终会有多大比例进入输出。

**竖着看一列。** 第 j 列展示的是不同查询如何给同一个键打分。每个查询都会拿自己的其他候选分数来做归一化。

[读懂注意力机制 · @techNmak · 第 8 页](asserts/understanding-attention/understanding-attention.pdf#page=8)

---

<a id="page-09"></a>

## 6　分数为什么需要缩放

点积要把 d<sub>k</sub> 个乘积相加。即使每个乘积的方差不大，随着头变宽，它们的和也可能大幅波动。原始 Transformer 用一个简单的统计模型来说明缩放的必要性。 [[3]](#ref-3)

### 方差推导

假设 q 和 k 的全部 2d<sub>k</sub> 个坐标彼此独立，每个坐标的期望为 0、方差为 1。对单个乘积 u<sub>r</sub> = q<sub>r</sub>k<sub>r</sub>，由独立性可得

E[u<sub>r</sub>] = E[q<sub>r</sub>] E[k<sub>r</sub>] = 0,　E[u<sub>r</sub><sup>2</sup>] = E[q<sub>r</sub><sup>2</sup>] E[k<sub>r</sub><sup>2</sup>] = 1.

所以 Var(u<sub>r</sub>) = 1。在这些假设下，不同坐标算出的乘积彼此独立，方差可以直接相加。

Var(q<sup>⊤</sup>k) = Var(∑<sub>r=1</sub><sup>d<sub>k</sub></sup> u<sub>r</sub>) = ∑<sub>r=1</sub><sup>d<sub>k</sub></sup> Var(u<sub>r</sub>) = d<sub>k</sub>.

把点积除以它的标准差，就得到

Var(q<sup>⊤</sup>k / √d<sub>k</sub>) = (1/d<sub>k</sub>) Var(q<sup>⊤</sup>k) = 1.

### Softmax 这里发生了什么？

考虑宽度为 64 的头，两个原始分数为 8 和 0。缩放系数是 1/8。对第一个键，归一化后的两个概率分别为 e<sup>8</sup>/(e<sup>8</sup> + 1) ≈ 0.9997 和 e<sup>1</sup>/(e<sup>1</sup> + 1) ≈ 0.7311。

对只含两个分数的 softmax，第一个概率 p 对自身 logit（归一化前的分数）的导数是 p(1 − p)。当 p 接近 1 时，这个导数趋近于 0。缩放可以让分布对分数的变化保持敏感。

**推导的边界。** 训练好的层可以学到彼此相关、方差也不相等的坐标。上述计算只是解释了为什么习惯上要除以 √d<sub>k</sub>，并不能预测每个训练好的头究竟有多大的方差。

Sources [[3]](#ref-3)　·　[读懂注意力机制 · @techNmak · 第 9 页](asserts/understanding-attention/understanding-attention.pdf#page=9)

---

<a id="page-10"></a>

## 7　哪些连接是允许的？

因果自注意力使用一条位置规则：如果查询和键指向同一个序列，且顺序一致，那么查询 i 可以使用满足 j ≤ i 的键 j。在 softmax 之前，给缩放后的分数加上掩码。 [[3]](#ref-3)

M<sub>ij</sub> = 0（若 j ≤ i），　M<sub>ij</sub> = −∞（若 j > i），　Z = QK<sup>⊤</sup> / √d<sub>k</sub> + M.

被排除的项在分子和分母中都贡献 e<sup>−∞</sup> = 0。每个有效查询至少需要一个允许的键，否则普通的 softmax 公式无法定义。

![四乘四的因果掩码：第 1 行只允许 k₁；第 3 行允许 k₁ 到 k₃；第 4 行允许整个前缀。](asserts/understanding-attention/causal-mask.png)

### 其他掩码与偏置

填充掩码会去掉那些仅仅为了让一批样本长度相同而存在的位置。局部掩码把可见范围限制在某个邻域内。有限的加性偏置可以偏向某些位置，同时仍让所有位置都保持可用。

### 查询数少于前缀长度时

设想只有一个新查询，位于绝对位置 4，键位于位置 1 到 4。四个键都合法。如果把这个 1 × 4 的数组按左上角对齐的三角掩码处理，就只会保留第一个键。

设最后 L 个查询构成后缀，结束于 S 个键中的最后一个，且 L ≤ S。此时第 i 个查询行的绝对位置是 S − L + i，正确的条件是 j ≤ S − L + i。第 28 页显式实现了这种情况。 [[17]](#ref-17)

Sources [[3]](#ref-3) [[17]](#ref-17)　·　[读懂注意力机制 · @techNmak · 第 10 页](asserts/understanding-attention/understanding-attention.pdf#page=10)

---

<a id="page-11"></a>

## 8　Softmax 与值的加权聚合

每个查询把自己的一单位权重分配给允许的键。对于掩码后的某一行 logit Z<sub>i:</sub>，softmax 给出

A<sub>ij</sub> = exp(Z<sub>ij</sub>) / ∑<sub>r=1</sub><sup>S</sup> exp(Z<sub>ir</sub>),　A<sub>ij</sub> ≥ 0,　∑<sub>j=1</sub><sup>S</sup> A<sub>ij</sub> = 1.

分母沿着键这一轴求和。如果改为沿列归一化，就会让不同查询互相争抢同一个键的权重。

### 更安全地计算同一组权重

设 m<sub>i</sub> 为有效行中最大的有限分数。分子分母同乘 e<sup>−m<sub>i</sub></sup>，就得到等价且更便于计算的形式

A<sub>ij</sub> = exp(Z<sub>ij</sub> − m<sub>i</sub>) / ∑<sub>r=1</sub><sup>S</sup> exp(Z<sub>ir</sub> − m<sub>i</sub>).

现在最大的指数变成了零。例如，logit (1000, 999) 与 (0, −1) 产生相同的权重，约为 (0.7311, 0.2689)。这种平移后的写法避免了直接计算 e<sup>1000</sup>。

### 输出位于值向量所在的空间

A 的每一行有 S 个元素，与各个源位置一一对应。用这一行乘以值矩阵，就按下面的方式得到 d<sub>v</sub> 个输出坐标：

o<sub>i</sub> = ∑<sub>j=1</sub><sup>S</sup> A<sub>ij</sub>v<sub>j</sub>,　O = AV.

如果权重行是 (0.7, 0.2, 0.1)，输出就是 0.7v<sub>1</sub> + 0.2v<sub>2</sub> + 0.1v<sub>3</sub>。这三个系数会同时作用在相应值向量的每一个坐标上。

**一个几何层面的验证。** 在 dropout 和输出投影之前，每个头的输出都落在其可用值向量的凸包内。只有两个值时，结果必定落在这两点连成的线段上。

[读懂注意力机制 · @techNmak · 第 11 页](asserts/understanding-attention/understanding-attention.pdf#page=11)

---

<a id="page-12"></a>

## 9　查询、键与原始分数

下面计算一个包含三个位置的因果注意力头。键宽和值宽都为 2。投影已经算好。在这个例子里，查询和键恰好相同。

Q = K = [[1, 0], [0, 1], [1, 1]],　V = [[1, 0], [0, 2], [3, 1]].

### 算出全部九个点积

第二行 (0, 1) 会选出每个键的第二个坐标。第三行 (1, 1) 会把两个坐标相加。完整的乘积为

QK<sup>⊤</sup> = [[1, 0, 1], [0, 1, 1], [1, 1, 2]].

矩阵对称是因为我们取了 Q = K。独立学习出来的查询投影和键投影，通常不会得到对称矩阵。

### 除以键宽的平方根

记 a = 1/√2 ≈ 0.707107。保留符号 a，只在最后一步取近似值。

QK<sup>⊤</sup> / √2 = [[a, 0, a], [0, a, a], [a, a, 2a]].

### 施加因果掩码

第一行只能看到位置 1，第二行能看到位置 1 和 2，第三行能看到全部三个位置。

Z = [[a, −∞, −∞], [0, a, −∞], [a, a, 2a]].

注意，掩码之前前两行里有两个零；掩码之后，只有第 2 行第 1 列的那个零保留了下来。它会在下一步计算中贡献 e<sup>0</sup> = 1。

[读懂注意力机制 · @techNmak · 第 12 页](asserts/understanding-attention/understanding-attention.pdf#page=12)

---

<a id="page-13"></a>

## 10　从掩码后的分数到权重

对 Z 的三行分别做 softmax。仍有 a = 1/√2，所以 e<sup>a</sup> ≈ 2.028115。掩码改变了每个分母里包含哪些项。

### 位置 1

这里只有一个合法的键，它的指数项与分母相消。

A<sub>1:</sub> = (1/e<sup>a</sup>)(e<sup>a</sup>, 0, 0) = (1, 0, 0).

### 位置 2

前两个 logit 是 0 和 a。分数为 0 的那个键仍会获得正权重。

A<sub>2:</sub> = (1/(1 + e<sup>a</sup>))(1, e<sup>a</sup>, 0) ≈ (0.33024, 0.66976, 0).

### 位置 3

把三个 logit 都减去 a，这会把 (a, a, 2a) 变成 (0, 0, a)，而概率不变。

A<sub>3:</sub> = (1/(2 + e<sup>a</sup>))(1, 1, e<sup>a</sup>) ≈ (0.24826, 0.24826, 0.50349).

![三行权重：查询 1 把全部权重放在 k₁ 上；查询 2 在 k₁ 和 k₂ 之间分配；查询 3 在 k₁、k₂、k₃ 之间分配，其中 k₃ 略多于一半。](asserts/understanding-attention/attention-weight-bars.png)

每个条块代表一单位权重。最后一个条块中，键 3 分到略多于一半，键 1 和键 2 因为 logit 相同而平分其余部分。由于四舍五入，显示出来的小数相加后可能比 1 相差一个末位单位。

[读懂注意力机制 · @techNmak · 第 13 页](asserts/understanding-attention/understanding-attention.pdf#page=13)

---

<a id="page-14"></a>

## 11　从权重到输出向量

现在用三行权重乘以原来的值矩阵。结果中不再保留长度为 3 的源位置维度。

O = AV ≈ [[1, 0, 0], [0.33024, 0.66976, 0], [0.24826, 0.24826, 0.50349]] × [[1, 0], [0, 2], [3, 1]].

### 追踪第二行

查询 2 看不到第三个值。令 w = e<sup>a</sup>/(1 + e<sup>a</sup>)，其中 a = 1/√2。于是

o<sub>2</sub> = (1 − w)(1, 0) + w(0, 2)

= (1 − w, 2w) ≈ (0.33024, 1.33952).

尽管每个权重都不超过 1，第二个坐标还是大于 1。值向量的坐标本身可以取任意大小。

### 追踪第三行

令 b = 1/(2 + e<sup>a</sup>)。前两个权重都是 b，第三个是 1 − 2b。由此得到

o<sub>3</sub> = b(1, 0) + b(0, 2) + (1 − 2b)(3, 1)

= (3 − 5b, 1) ≈ (1.75872, 1).

特别地，第二个坐标恰好是 2b + (1 − 2b) = 1。

### 汇总三个输出

全程使用未舍入的权重，得到

O ≈ [[1, 0], [0.33024, 1.33952], [1.75872, 1.00000]].

每个输入位置现在都会得到一个含两个坐标的输出。你可以用第 27 页的示例复现整个计算过程。

[读懂注意力机制 · @techNmak · 第 14 页](asserts/understanding-attention/understanding-attention.pdf#page=14)

---

<a id="page-15"></a>

## 12　自注意力与交叉注意力

判断一层用的是哪一种注意力，要看它的投影接收哪些输入；判断它允许哪些连接，要看掩码。这是两个独立的问题。 [[3]](#ref-3)

### 自注意力

所有投影都来自同一个序列 X。对 n 个 token 做一次完整处理时，

Q = XW<sub>Q</sub>, K = XW<sub>K</sub>, V = XW<sub>V</sub>,　A ∈ ℝ<sup>n×n</sup>.

双向编码器可以允许每个 token 使用其他所有 token。因果解码器则把每个 token 限制在自己的前缀内。两者使用的都是自注意力。

### 交叉注意力

在编码器–解码器翻译模型中，输出位置需要源句的信息。用 Y 表示解码器状态，X 表示编码器输出，则

Q = YW<sub>Q</sub>, K = XW<sub>K</sub>, V = XW<sub>V</sub>.

对于两个目标位置和四个源位置，分数矩阵有两行四列。每一行都可以从同样的四个源值中选出不同的混合。

![交叉注意力：解码器状态 Y 提供查询，编码器状态 X 提供键和值，注意力模块产生输出 O。](asserts/understanding-attention/cross-attention.png)

| 运算 | 查询来自哪里 | 可以读取哪里 |
| --- | --- | --- |
| 编码器自注意力 | 源序列 | 未加掩码的源 token |
| 因果自注意力 | 目标序列 | 当前及更早的目标 token |
| 解码器交叉注意力 | 目标序列 | 未加掩码的编码器输出 |

仅凭一个长方形的分数矩阵，无法判断它就是交叉注意力。带缓存的解码器在关注自身序列时，同样会产生长方形矩阵。

Sources [[3]](#ref-3)　·　[读懂注意力机制 · @techNmak · 第 15 页](asserts/understanding-attention/understanding-attention.pdf#page=15)

---

<a id="page-16"></a>

## 13　多头注意力

一个头用一组权重混合其值向量的全部坐标。多头则允许同一位置并行形成多种混合。每个头都能学习自己的投影，并关注不同的位置模式。 [[3]](#ref-3)

对于有 H 个头的普通多头自注意力，输入为 X，定义

O<sub>h</sub> = Attention(XW<sub>Q</sub><sup>(h)</sup>, XW<sub>K</sub><sup>(h)</sup>, XW<sub>V</sub><sup>(h)</sup>).

输出投影 W<sub>O</sub> 把拼接后的各头输出映射回模型宽度。最终的多头注意力层计算

MHA(X) = Concat(O<sub>1</sub>, …, O<sub>H</sub>)W<sub>O</sub>,　W<sub>O</sub> ∈ ℝ<sup>Hd<sub>v</sub>×d<sub>model</sub></sup>.

![多头注意力：输入 X 送入三个头，输出 O₁–O₃ 拼接后再由 W_O 混合。](asserts/understanding-attention/multi-head-attention.png)

### 宽度预算

如果 d<sub>model</sub> = 768，常见的选择是 H = 12、d<sub>k</sub> = d<sub>v</sub> = 64。每个头为每个 token 返回 64 个坐标，12 个头拼接后是 12 × 64 = 768 个坐标，正好是 W<sub>O</sub> 之前的模型宽度。

把乘法与加法分别计数时，对长度为 n 的序列，所有头的分数乘积大约需要 2Hn<sup>2</sup>d<sub>k</sub> 次浮点运算。在 Hd<sub>k</sub> 固定时，拆成更多更窄的头不会改变这个主导项。但 softmax 的行数，以及显式存储注意力图时所需的空间，仍然取决于 H。

**如何理解一个头。** 一个头可能同时承担多种功能，同一个行为也可能由多个头共同完成。想给每个头贴一个清晰的标签，只能算是一种需要实验验证的假设。

Sources [[3]](#ref-3)　·　[读懂注意力机制 · @techNmak · 第 16 页](asserts/understanding-attention/understanding-attention.pdf#page=16)

---

<a id="page-17"></a>

## 14　位置信息与旋转嵌入

考虑一个未加掩码的自注意力层：各位置共享投影，也没有任何位置信号。用置换矩阵 P 重排输入的 token，查询、键和值的行也会一起重排。得到的分数矩阵变为 P(QK<sup>⊤</sup>)P<sup>⊤</sup>。逐行 softmax 会保留这种重排关系，输出则变成 PO。

这个性质称为置换等变性。这样的层无法知道哪个 token 排在前面。原始 Transformer 把位置向量加到 token 嵌入上。因果掩码也通过限制哪些位置可以交互，引入了顺序信息。 [[3]](#ref-3)

### 头内部的旋转

旋转位置嵌入（RoPE）在点积之前改变查询和键向量。对一对坐标，设 ω 为角频率，m 为 token 的位置，定义

R<sub>m</sub> = [[cos(mω), −sin(mω)], [sin(mω), cos(mω)]].

若用 q̃<sub>m</sub>、k̃<sub>n</sub> 表示旋转前已投影的向量，那么得到的分数使用

q<sub>m</sub><sup>⊤</sup>k<sub>n</sub> = (R<sub>m</sub>q̃<sub>m</sub>)<sup>⊤</sup>(R<sub>n</sub>k̃<sub>n</sub>)

= q̃<sub>m</sub><sup>⊤</sup>R<sub>m</sub><sup>⊤</sup>R<sub>n</sub>k̃<sub>n</sub>

= q̃<sub>m</sub><sup>⊤</sup>R<sub>n−m</sub>k̃<sub>n</sub>.

最后一个等号是因为转置相当于反向旋转，两个旋转合起来就是一个角度为 (n − m)ω 的旋转。标准 RoPE 会在多个频率上使用这种构造，而值向量不做旋转。 [[7]](#ref-7)

### 两个 token 同时移动时会怎样？

对固定频率，位置 2、5 与位置 12、15 给出相同的相对旋转。如果保持内容向量不变，分数也相同。但在真实提示词里移动一段文字，会改变前面各层建立的隐藏状态，所以实际分数仍可能不同。

一个公式在很大的位置上仍然可计算，并不保证模型在那里能可靠预测。训练时使用的长度和模型的位置配置也同样重要。

Sources [[3]](#ref-3) [[7]](#ref-7)　·　[读懂注意力机制 · @techNmak · 第 17 页](asserts/understanding-attention/understanding-attention.pdf#page=17)

---

<a id="page-18"></a>

## 15　因果语言建模

自回归语言模型把整个序列的概率分解为乘积

p(x<sub>1</sub>, …, x<sub>T</sub>) = ∏<sub>t=1</sub><sup>T</sup> p(x<sub>t</sub> | x<sub>1</sub>, …, x<sub>t−1</sub>).

刚刚处理完 x<sub>t</sub> 的解码器状态，通常用来预测 x<sub>t+1</sub>。正是这个错开一位的对应关系，让查询可以关注自身，却不会泄露下一个目标 token。 [[3]](#ref-3)

### 每个位置预测什么？

在这个例子中，把下面每个词都看作一个 token。每一列表示一个训练位置，阴影配对把上方的输入与下方的目标对应起来。

![输入 token The、cat、sat、down 分别预测 cat、sat、down 和句号，每个位置向后看一个 token。](asserts/understanding-attention/next-token-pairs.png)

在第二个位置，模型已经看到 “The cat”，必须预测 “sat”。第三个输入确实也出现在同一条训练数据的别处，但掩码阻止第二个位置读取它。

### 为什么训练可以并行

训练样本中的所有输入 token 都是已知的。每一层可以同时计算许多查询行，并给每一行施加正确的前缀限制。只要网络的其他部分也遵守这种依赖关系，来自未来 token 的信息同样无法通过更深的层传到前面的位置。

### 生成时有什么不同

新序列一开始并没有填好下一个 token。模型先给出一个分布，解码规则从中选出一个 token，这个 token 才成为下一步可用的输入。普通的自回归解码会在每一步重复这种依赖。

Sources [[3]](#ref-3)　·　[读懂注意力机制 · @techNmak · 第 18 页](asserts/understanding-attention/understanding-attention.pdf#page=18)

---

<a id="page-19"></a>

## 16　训练、预填充与解码

同一个因果注意力层，会因已知 token 的不同而呈现不同形状。考虑一个包含 T 个 token 的提示词，后面跟着一个新生成的 token。 [[3]](#ref-3)[[4]](#ref-4)

### 训练

对于长度为 T 的训练序列，许多查询行都会参与损失计算。每一层里，T 个查询分别关注各自允许的前缀。训练还需要梯度，因此实现必须保留中间量，或者在反向传播时重新计算它们。

### 预填充

推理时，对提示词做一次完整前向计算，就会在各层建立键和值的存储。对于标准解码器，最后一个提示位置的输出已经给出了第一个生成 token 的分布。从空缓存开始完整预填充时，L = S = T。

### 一次解码步

选出第一个生成 token 后，把它送回模型。每一层都会为对应的头计算一个新查询和一个新的键/值对。新查询可以使用提示词的 T 个位置以及自己的位置，因此权重行长度为 T + 1。

| 过程 | 查询数 | 源位置数 | 每个头允许的配对 |
| --- | ---: | ---: | ---: |
| 完整因果训练 | T | T | T(T + 1)/2 |
| 完整因果预填充 | T | T | T(T + 1)/2 |
| 一个新 token | 1 | T + 1 | T + 1 |

当 T = 1024 时，提示词在每个头中有 524,800 个合法配对，下一步只有 1,025 个。这些计数描述的是依赖模式。实际内核也可能对被掩码的项或未填满的分块执行运算。

**为什么可以复用旧结果。** 只要参数固定、位置规则稳定，并且采用因果方式计算，延长前缀就不会改变前面各位置的状态。这一性质让我们能够以适合注意力的形式把它们缓存起来。

Sources [[3]](#ref-3) [[4]](#ref-4)　·　[读懂注意力机制 · @techNmak · 第 19 页](asserts/understanding-attention/understanding-attention.pdf#page=19)

---

<a id="page-20"></a>

## 17　KV 缓存

新查询需要旧的键来计算分数，也需要旧的值来组合输出。至于之前那些查询，一旦它们已经产生各自的输出，新查询就不再需要它们。因此，普通解码器会在每个注意力层保留键和值。 [[4]](#ref-4)[[9]](#ref-9)

![五个位置的 k₁–k₅ 和 v₁–v₅：前四个位置复用前缀中的结果，第五个位置是新计算出的。键 5 与 q₅ 比较，值 5 混入 o₅。](asserts/understanding-attention/kv-cache.png)

### 计算存储的元素数量

设有 N 层、一条序列有 T 个 token、每层有 H<sub>kv</sub> 个 KV 头，键与值的宽度均为 d，每个元素占 b 字节。理想的张量数据占用为

M<sub>KV</sub> = 2NTH<sub>kv</sub>db.

系数 2 分别计入键和值。若二者宽度不同，把 2d 换成 d<sub>k</sub> + d<sub>v</sub>。对于长度不同且相互独立的序列，把 T 换成所有序列已存储位置的总数。

### 保持查询头数不变

取 N = 32、H<sub>q</sub> = 32、d = 128、b = 2，只改变 KV 头的数量。 [[4]](#ref-4)[[9]](#ref-9)

| 设计 | H<sub>kv</sub> | 每个 token | 8,192 个 token 时 |
| --- | ---: | ---: | ---: |
| MHA | 32 | 512 KiB | 4 GiB |
| GQA | 8 | 128 KiB | 1 GiB |
| MQA | 1 | 16 KiB | 0.125 GiB |

以表格中间一行为例，每个 token 占用 2 × 32 × 8 × 128 × 2 = 131,072 字节。再乘以 8,192，得到 2<sup>30</sup> 字节，即 1 GiB。

这里统计的是实际存储的向量。真实的内存分配还可能包含对齐填充、元数据和预留但未使用的容量。在稠密注意力中，新查询仍然要与全部可用历史交互。

Sources [[4]](#ref-4) [[9]](#ref-9)　·　[读懂注意力机制 · @techNmak · 第 20 页](asserts/understanding-attention/understanding-attention.pdf#page=20)

---

<a id="page-21"></a>

## 18　跨头共享键和值

注意力层可以让每个查询头各自计算一套分布，同时让若干查询头共享一部分所读取的键和值。KV 头的数量会影响解码器要保存的数据量，也会影响读取时可能要访问的数据量。 [[4]](#ref-4)[[9]](#ref-9)

![八个查询头下的三种布局：MHA 使用八个 KV 头，GQA 使用两组 KV 头，MQA 让全部八个查询共享一个 KV 头。](asserts/understanding-attention/shared-kv-heads.png)

每个阴影条代表一个 KV 头，供其正上方的查询头使用。这个例子中查询头总数固定为 8。

**多头注意力（MHA）。** 每个查询头都有自己独立投影出的键和值。因此最上面一行每个 token 存储 8 个 KV 头。 [[3]](#ref-3)

**分组查询注意力（GQA）。** 中间一行里，头 1–4 共用一个 KV 头，头 5–8 共用另一个。即便在同一个组内，不同查询仍然可以给相同的键分配不同权重。Ainslie 等人研究了这种共享方式对生成质量和推理速度的影响。 [[9]](#ref-9)

**多查询注意力（MQA）。** 八个查询全部使用同一组键和值。Shazeer 提出这种设计，是为了减少增量解码时需要读取的数据量。 [[4]](#ref-4)

### 这个例子里变了什么？

在头宽固定时，中间方案只使用 MHA 缓存数据的四分之一，最下面方案只用八分之一。三者仍然都要在可用位置上计算八套分布。字节数的减少，并不能直接等同于延迟的下降。

Sources [[3]](#ref-3) [[4]](#ref-4) [[9]](#ref-9)　·　[读懂注意力机制 · @techNmak · 第 21 页](asserts/understanding-attention/understanding-attention.pdf#page=21)

---

<a id="page-22"></a>

## 19　多头潜在注意力

分组查询注意力减少了不同 KV 头的数量。DeepSeek-V2 采用了另一条路线。它的多头潜在注意力（MLA）只存储一个压缩向量，层可以从中恢复出多个头需要的内容。 [[11]](#ref-11)

### 压缩当前 token

用列向量记法，设位置 t 的隐藏状态为 h<sub>t</sub>。一个可学习的下投影产生潜向量 c<sub>t</sub>。在简化视角下，再经过两个针对具体头的上投影，就得到

c<sub>t</sub> = W<sub>D</sub>h<sub>t</sub>,　k<sub>t,h</sub><sup>C</sup> = U<sub>K,h</sub>c<sub>t</sub>,　v<sub>t,h</sub> = U<sub>V,h</sub>c<sub>t</sub>.

这些式子描述的是内容通路。完整架构还有一条独立的位置通路。

### 为什么这一层可以直接读取压缩状态

对于某个头的内容查询 q<sup>C</sup>，重新组合点积中的因子，就能把投影移到查询一侧：

(q<sup>C</sup>)<sup>⊤</sup>(U<sub>K,h</sub>c<sub>t</sub>) = (U<sub>K,h</sub><sup>⊤</sup>q<sup>C</sup>)<sup>⊤</sup>c<sub>t</sub>.

变换后的查询可以沿着所有缓存位置复用。在值这一侧，同一个线性映射作用于每个位置，因此可以先对加权和做一次映射：

∑<sub>t</sub> a<sub>t</sub>U<sub>V,h</sub>c<sub>t</sub> = U<sub>V,h</sub>(∑<sub>t</sub> a<sub>t</sub>c<sub>t</sub>).

这些恒等式说明，实现可以直接基于压缩后的历史计算，不必在内存里为每个头重建完整的键和值。

### 位置分量

如果查询和 U<sub>K,h</sub> 之间夹着一个依赖位置的旋转 R<sub>t</sub>，那么等价的查询侧变换也会依赖 t。DeepSeek-V2 把旋转键分量 k<sub>t</sub><sup>R</sup> 从压缩内容中分离出来。因此，缓存中同时保存 c<sub>t</sub> 和这个位置分量。 [[11]](#ref-11)

**比较缓存大小时。** 要按模型实际存储的张量来算。直接把更少的头数代入普通 KV 公式，会漏掉这种 MLA 设计里单独存放的位置状态。

Sources [[11]](#ref-11)　·　[读懂注意力机制 · @techNmak · 第 22 页](asserts/understanding-attention/understanding-attention.pdf#page=22)

---

<a id="page-23"></a>

## 20　哪些开销按二次方增长？

对单个头，有 L 行查询和 S 个键时，稠密分数矩阵有 LS 个元素。在头维度固定时，比较查询与键、混合值这两步的主要计算量都由这个乘积决定。 [[3]](#ref-3)[[8]](#ref-8)

| 运算 | 主要运算量 | 结果形状 |
| --- | ---: | --- |
| 计算 QK<sup>⊤</sup> | 2LSd<sub>k</sub> FLOPs | L × S |
| 缩放与归一化 | O(LS) | L × S |
| 计算 AV | 2LSd<sub>v</sub> FLOPs | L × d<sub>v</sub> |

表中把一个融合乘加算作两次浮点运算。它假设做完整的矩形计算，且不包含输入和输出投影。对于因果方阵，如果内核跳过被掩码的一半，就能减小常数因子。

### 完整序列与单个新 token

完整处理一次时取 L = S = n。n 翻倍，分数矩阵的元素数就变为四倍。单 token 解码时 L = 1，此时可用历史翻倍，只有这一行的元素数翻倍。但把许多解码步中不断增长的行长度累加起来，总工作量仍可能按二次方增长。

### 一个存储矩阵有多大

当 n = 8192 时，一个元素占两字节的方阵需要

8192<sup>2</sup> × 2 = 134,217,728 字节 = 128 MiB。

这只是一个头里一整个矩阵的存储量，前提是整个矩阵同时存在于内存中。分块内核可以算出一块分数，随即处理掉这一块。

### 内存流量与耗时

把庞大的中间结果写入 GPU 内存，之后再读回来，数据会被搬运两次。实际流量还取决于缓存和分块方式。运算次数、峰值存储和传输字节数，回答的是不同的性能问题。要测实际耗时，必须指定具体的工作负载和设备。

Sources [[3]](#ref-3) [[8]](#ref-8)　·　[读懂注意力机制 · @techNmak · 第 23 页](asserts/understanding-attention/understanding-attention.pdf#page=23)

---

<a id="page-24"></a>

## 21　FlashAttention 如何分块处理一行

一次性处理所有键时，softmax 的分母很容易算。按块处理键就带来一个难题：如果后面的块里可能出现大得多的分数，前面的块怎么能先贡献正确的量？

FlashAttention 为每个查询行维护一份很小的摘要，并随着新块到来对它重新缩放。这种分块算法减少了与高带宽内存（HBM）之间的数据搬运。 [[8]](#ref-8)[[16]](#ref-16)

### 可以增量更新的摘要

对于一组非空的允许 logit z<sub>j</sub>，摘要包含三个量。最大值 m 为标量分母 ℓ 和向量分子 u 设定缩放基准。

m = max<sub>j</sub> z<sub>j</sub>,　ℓ = ∑<sub>j</sub> e<sup>z<sub>j</sub>−m</sup>,　u = ∑<sub>j</sub> e<sup>z<sub>j</sub>−m</sup>v<sub>j</sub>.

输出为 u/ℓ。假设另一个块的摘要为 (m<sub>b</sub>, ℓ<sub>b</sub>, u<sub>b</sub>)。令 m′ = max(m, m<sub>b</sub>)，α = e<sup>m−m′</sup>，β = e<sup>m<sub>b</sub>−m′</sup>。先把两个块都缩放到共同的最大值再相加，得到

ℓ′ = αℓ + βℓ<sub>b</sub>,　u′ = αu + βu<sub>b</sub>.

如果某个块对这一行没有任何允许的项，可以直接跳过。

### 两个块的计算示例

取两个分数 0、0，对应的标量值为 2、4，它们的摘要是 (0, 2, 6)。第二个块只有一个分数 ln 2，对应的值为 9，所以它的摘要是 (ln 2, 1, 9)。

α = 1/2,　β = 1,　ℓ′ = (1/2)(2) + 1 = 2,　u′ = (1/2)(6) + 9 = 12.

结果为 12/2 = 6。一次性使用三个分数，得到权重 (1/4, 1/4, 1/2)，结果相同。

### 内核得到了什么

内核可以在片上更新一批查询行的状态，并在用完后丢弃每个分数块。训练时，它还能利用保存下来的行统计量，在反向传播中重新计算局部量。这是用少量额外运算换取更少的内存传输。除浮点舍入造成的误差外，稠密注意力在数学上的结果保持不变。 [[8]](#ref-8)

Sources [[8]](#ref-8) [[16]](#ref-16)　·　[读懂注意力机制 · @techNmak · 第 24 页](asserts/understanding-attention/understanding-attention.pdf#page=24)

---

<a id="page-25"></a>

## 22　FlashAttention 的四代演进

怎样安排计算最好，取决于硬件做矩阵乘法、搬运数据以及计算指数等运算的速度。FlashAttention 系列论文记录了这些成本在不同代 GPU 上的变化。

### FlashAttention

第一篇论文主要关注高带宽内存与更小、更快的片上存储之间的数据传输。它把注意力切成块，并合并各块的局部 softmax 结果。这样，稠密计算无需把完整概率矩阵写入 HBM。 [[8]](#ref-8)

### FlashAttention-2

第二版把工作重新分配到线程块和线程束（warp，即一起执行的一组线程）之间。它发掘出序列维度上的并行任务，并减少了矩阵乘法周围的一些标量运算。这些改动让 GPU 把更多时间花在最快的运算上。 [[10]](#ref-10)

### FlashAttention-3

在 Hopper GPU 上，异步指令让数据搬运与计算有更多重叠。Shah 等人还把 softmax 计算的一部分与矩阵乘法安排在一起。论文另外探索了低精度执行，并分析了它在数值上的取舍。 [[18]](#ref-18)

### FlashAttention-4

在 Blackwell GPU 上，矩阵吞吐的提升快于周围某些运算。Zadouri 等人调整了流水线，也改动了内核处理指数、softmax 重缩放和片上数据移动的方式。论文中的性能数据只适用于该研究使用的硬件、精度和基线。 [[12]](#ref-12)

**怎样看基准测试。** 要核对 GPU 型号、批大小、查询和键的长度、头维度、数值精度以及掩码。用成千上万个查询做预填充得到的基准结果，只能有限地说明单个解码行的开销。

Sources [[8]](#ref-8) [[10]](#ref-10) [[12]](#ref-12) [[18]](#ref-18)　·　[读懂注意力机制 · @techNmak · 第 25 页](asserts/understanding-attention/understanding-attention.pdf#page=25)

---

<a id="page-26"></a>

## 23　稀疏注意力与局部注意力

稠密注意力头让每个查询都能看到所有允许的键。稀疏设计则有意限制参与计算的配对。若窗口包含当前 token 在内共 w 个位置，因果查询 i 只使用从 max(1, i − w + 1) 到 i 的键。

![八个 token 的完整因果掩码与局部因果掩码对比。行是查询，列是键，深色格子表示允许。](asserts/understanding-attention/causal-vs-local.png)

行表示查询，列表示键，深色格子表示允许。

对八个 token，完整因果模式有 1 + 2 + ··· + 8 = 36 个允许配对。若 w = 3，数量降为 1 + 2 + 6 × 3 = 21。固定窗口在 n 个 token 上最多产生 nw 个配对。

### 超出窗口范围

Longformer 把局部注意力与选定的全局位置结合起来。BigBird 在局部和全局连接之外，又加入了随机连接。当每个普通 token 的连接数有界、全局位置数量固定时，配对总数随序列长度线性增长。 [[5]](#ref-5)[[6]](#ref-6)

### 掩码什么时候能省下计算？

稠密实现可能仍然先算出全部 n<sup>2</sup> 个分数，再掩掉其中大部分——可那些点积已经算过，代价仍然要付。稀疏内核必须真正利用稀疏模式来跳过计算。分块对两种设计都有帮助。FlashAttention 的稠密形式保留了全部允许的配对，改变的是计算如何使用内存。 [[8]](#ref-8)

Sources [[5]](#ref-5) [[6]](#ref-6) [[8]](#ref-8)　·　[读懂注意力机制 · @techNmak · 第 26 页](asserts/understanding-attention/understanding-attention.pdf#page=26)

---

<a id="page-27"></a>

## 24　PyTorch 参考实现

下面是第 12–14 页的三 token 示例。每个张量有两个轴：位置和特征。示例使用方形因果掩码和单个头。假定 Q、K、V 已经包含投影后的向量。

```python
import torch

q = torch.tensor([[1., 0.], [0., 1.], [1., 1.]])
k = q.clone()
v = torch.tensor([[1., 0.], [0., 2.], [3., 1.]])

positions = torch.arange(len(q))
keep = positions[:, None] >= positions[None, :]

logits = (q @ k.T) / (q.shape[1] ** 0.5)
logits = logits.masked_fill(~keep, -torch.inf)
weights = logits.softmax(dim=1)
output = weights @ v

torch.testing.assert_close(weights.sum(1), torch.ones(3))
assert (weights[~keep] == 0).all()
print(output)
```

### 预期输出

按默认显示精度，结果为

[[1.0000, 0.0000], [0.3302, 1.3395], [1.7587, 1.0000]].

第一行只能通过 v<sub>1</sub>。第二行是 v<sub>1</sub> 和 v<sub>2</sub> 的混合。最后一行依赖全部三个值。

### 检查掩码

这里的比较把一列查询下标广播到一行键下标上。keep 中为 True 的项表示允许的配对。运算符 ~ 会对这个布尔张量取反，因此 masked_fill 只会改动被禁止的 logit。

这个实现保存了完整的分数矩阵，是为了让中间步骤清楚可见。输入较大时，PyTorch 可以通过缩放点积注意力接口选择融合实现。 [[17]](#ref-17)

Sources [[17]](#ref-17)　·　[读懂注意力机制 · @techNmak · 第 27 页](asserts/understanding-attention/understanding-attention.pdf#page=27)

---

<a id="page-28"></a>

## 25　PyTorch SDPA 与带缓存的解码

接着上一页继续。PyTorch 的缩放点积注意力（SDPA）函数分别接收查询、键和值各一个张量。我们加上两个轴，用来表示单个批次项和单个头。 [[17]](#ref-17)

```python
from torch.nn.functional import scaled_dot_product_attention as sdpa

Q, K, V = (x[None, None] for x in (q, k, v))
full = sdpa(Q, K, V, is_causal=True, dropout_p=0.0)
torch.testing.assert_close(full[0, 0], output)

# The last two queries see keys from all three positions.
tail = Q[:, :, -2:, :]
L, S = tail.size(-2), K.size(-2)
query_pos = torch.arange(S - L, S, device=Q.device)
key_pos = torch.arange(S, device=Q.device)
allowed = query_pos[:, None] >= key_pos[None, :]

part = sdpa(tail, K, V, attn_mask=allowed, dropout_p=0.0)
torch.testing.assert_close(part, full[:, :, -2:, :])
```

### 两种不同的对齐方式

按照 SDPA 接口文档的约定，is_causal=True 会把长方形掩码对齐到左上角。而我们的两个查询占据的是最后两个位置。用 1 表示允许的项，得到

![左上对齐的掩码是 [[1, 1, 0], [1, 1, 0]]；上面实际使用的后缀掩码是 [[1, 1, 1], [1, 1, 1]]。](asserts/understanding-attention/mask-alignment.png)

第二次调用只传入显式掩码。对于右对齐的后缀，这种构造假设位置连续且没有填充。换成其他布局时，应使用各 token 的真实位置。

### 放进模型之前

在 SDPA 中，布尔值为 True 的项表示允许一对查询和键。而在 MultiheadAttention 的 key padding mask 中，True 表示排除该键。评估时把 dropout 设为 0。使用分组查询时，先确认后端支持以及头数限制，再启用 enable_gqa。内核的选择会随设备、数据类型和形状而变化。 [[17]](#ref-17)

Sources [[17]](#ref-17)　·　[读懂注意力机制 · @techNmak · 第 28 页](asserts/understanding-attention/understanding-attention.pdf#page=28)

---

<a id="page-29"></a>

## 26　排查实现错误

先用一个小的确定性输入，关闭 dropout，并保留中间张量的副本。一个好的测试只隔离计算中的某一个性质。

1. **权重沿着错误的轴归一化。** 每个查询都应当沿源位置维度求和。试一个长方形例子，例如 L = 2、S = 5；当两个长度不同时，沿查询维度归一化的问题更容易暴露。

2. **分数被缩放了两次。** 手写实现时，把原始点积除以 √d<sub>k</sub> 一次即可。PyTorch SDPA 默认已经包含这个缩放。若传入的查询事先已经除以 √d<sub>k</sub>，分数分布就会被改变。 [[17]](#ref-17)

3. **被掩码的值泄露到了输出。** 大幅改动最后一个值向量，检查前面因果位置的输出是否保持不变。同时检查权重。如果在 softmax 之后把部分项置零，却没有重新归一化，允许的键上分到的总权重就会小于 1。

4. **一次解码步与完整计算不一致。** 在采样之前比较最终输出行。检查新查询的绝对位置、缓存长度、掩码如何对齐，以及每个键是否恰好接受了预期的一次位置变换。

5. **缓存意外地偏大。** 比较 H<sub>q</sub> 和 H<sub>kv</sub>。在分组查询注意力中，如果把重复使用的键和值按每个查询头分别展开存储，缓存节省就会消失。

6. **某些行没有任何可用的键。** 如果所有 logit 都是 −∞，所有指数项都为 0，softmax 就会除以零。要明确填充查询应该怎样处理，并测试所选的后端。不要依赖某个后端对空行采用的特定回退处理。

7. **正确实现之间也会有细微差异。** 浮点加法与求和顺序有关，融合内核也可能以不同方式组合运算。应与更高精度的结果比较，并按数据类型、数值范围和实际应用设定合理的容差。

**最后检查形状。** 取 d<sub>v</sub> ≠ S。如果误把 A 当作 AV 返回，宽度不匹配就会立刻显现出来。

[读懂注意力机制 · @techNmak · 第 29 页](asserts/understanding-attention/understanding-attention.pdf#page=29)

---

<a id="page-30"></a>

## 27　常见误解

日常讨论里，有好几个不同的量都被叫作“注意力”。把它们分开，才更容易看清一个计算究竟支持哪一种说法。

| 常见说法 | 计算实际说明的问题 |
| --- | --- |
| 答案就在键里。 | 键参与比较；与之匹配的值才提供进入加权和的向量。 |
| 点积大，说明两个词的意思相近。 | 投影是为任务学习出来的。即使输入的是同两个 token，改变比较方向也可能改变分数。 |
| 注意力图就是头的输出。 | 注意力图保存的是 L × S 个权重；把它作用到值上，才得到 L × d<sub>v</sub> 个输出坐标。 |
| 自注意力总是因果的。 | 自注意力只说明查询、键、值都从同一个序列投影而来；是否能看到后面的位置，由掩码决定。 |
| 有了 KV 缓存，每一步的开销都一样。 | 在稠密注意力中，随着前缀增长，新查询要读取的键和值也会增多；缓存只是复用了之前的状态。 |
| 共享键会减少查询头。 | 多个查询头可以读取同一个 KV 头，但每个查询头仍然各自计算自己的权重。 |
| FlashAttention 把稠密注意力变成了关于序列长度的线性计算。 | 密集内核减少的是中间存储和数据搬运；一次完整计算中的查询–键交互数仍按二次方增长。 |
| RoPE 支持任意上下文长度。 | 即使模型从未学会使用那么远位置的信息，旋转仍然可以在新位置上计算出来。 |

### 快速定位分歧

写下输入、允许的配对，以及正在衡量的对象。比如，两位工程师报出的内存数字可能都正确：一位量的是临时的分数矩阵，另一位量的是在解码步之间持续保留的 KV 张量。

[读懂注意力机制 · @techNmak · 第 30 页](asserts/understanding-attention/understanding-attention.pdf#page=30)

---

<a id="page-31"></a>

## 28　注意力权重能解释什么

注意力图告诉我们：这一层在某个头里如何给可用的值分配权重。可这对最终预测究竟能说明多少？下面这个小例子会展示，答案取决于我们还知道什么。

### 不同的权重可以得到相同的输出

取三个标量值 v<sub>1</sub> = 0、v<sub>2</sub> = 1、v<sub>3</sub> = 2。比较两组权重向量：

A = (0.1, 0.8, 0.1),　A′ = (0.45, 0.1, 0.45).

第一组把大部分权重放在中间，第二组更偏向两端。然而

AV = 0.8 + 0.2 = 1,　A′V = 0.1 + 0.9 = 1.

![值 0、1、2 上的两行权重：A 行的权重是 0.10、0.80、0.10，A′ 行是 0.45、0.10、0.45；两者输出都是 1。](asserts/understanding-attention/weight-output.png)

这个例子说明，这种情况确实可能发生。要评估一个训练好的模型，我们还需要知道它实际会产生哪些分布、值里包含什么信息，以及后面的层如何使用这个结果。

### 现有证据能支持什么

Jain 和 Wallace 研究了若干 NLP 模型，发现换用其他注意力分布时，有时仍能保持预测不变。他们还报告说，注意力权重与某些基于梯度的重要性度量之间只有较弱的一致性。 [[13]](#ref-13)

Wiegreffe 和 Pinter 主张，应先明确要提出的解释性主张，再用合适的基线来检验它。究竟该用哪种检验，取决于我们是想描述计算过程，还是想确定预测的成因。 [[14]](#ref-14)

对 Transformer 来说，有价值的考察会沿着加权后的值继续追踪，经过输出投影和残差路径。单看一张热力图，会漏掉这些步骤。

Sources [[13]](#ref-13) [[14]](#ref-14)　·　[读懂注意力机制 · @techNmak · 第 31 页](asserts/understanding-attention/understanding-attention.pdf#page=31)

---

<a id="page-32"></a>

## 29　追踪一个 token 穿过网络层

回到前面算例中的第二个 token。它的查询是 (0, 1)<sup>⊤</sup>，三个原始分数为 0、1、1。第二个键和第三个键同分，为什么只有一个键对输出有贡献？

### 完整计算

因果性排除了第三个位置。注意力头把剩余两个分数乘以 1/√2，再做 softmax。第二个值得到的权重约为 0.66976。由于该值是 (0, 2)<sup>⊤</sup>，它给第二个坐标贡献约 1.33952。第一个坐标则由第一个值提供。合起来得到

o<sub>2</sub> ≈ (0.33024, 1.33952)<sup>⊤</sup>.

对完整序列，同样的步骤可以写成

O = softmax<sub>row</sub>(QK<sup>⊤</sup> / √d<sub>k</sub> + M) V,

其中每个查询计算一行权重。这里 M 是加性掩码。这个公式描述的是单个头在 dropout 和输出投影之前的计算。

### 模型变大后，还要追问哪些问题？

| 设计选择 | 需要追问计算过程的哪个问题？ |
| --- | --- |
| 自注意力或交叉注意力 | 查询、键和值分别来自哪些状态？ |
| RoPE | 位置如何变换查询和键？ |
| 因果掩码或局部掩码 | 哪些配对被允许接收权重？ |
| 多头注意力 | 要计算并组合多少种混合？ |
| MQA、GQA 或 MLA | 哪些表示被共享或压缩？ |
| KV 缓存 | 哪些早先的结果在下一步仍然有效？ |
| FlashAttention | 哪些中间结果可以留在片上？ |

想检查自己是否真的理解，可以只改动第 27 页示例中的第三个值。此时应当只有最后一行输出发生变化。接着去掉因果掩码再试一次，前两行现在都能使用被改动的值。

[读懂注意力机制 · @techNmak · 第 32 页](asserts/understanding-attention/understanding-attention.pdf#page=32)

---

<a id="page-33"></a>

## 参考文献与延伸阅读

点击标题可打开论文、课程材料或文档。

<a id="ref-1"></a>**[1]** D. Bahdanau, K. Cho and Y. Bengio. [*Neural Machine Translation by Jointly Learning to Align and Translate*](https://arxiv.org/abs/1409.0473). ICLR, 2015. arXiv:1409.0473.

<a id="ref-2"></a>**[2]** M.-T. Luong, H. Pham and C. D. Manning. [*Effective Approaches to Attention-based Neural Machine Translation*](https://arxiv.org/abs/1508.04025). EMNLP, 2015. arXiv:1508.04025.

<a id="ref-3"></a>**[3]** A. Vaswani et al. [*Attention Is All You Need*](https://arxiv.org/abs/1706.03762). NeurIPS, 2017. arXiv:1706.03762.

<a id="ref-4"></a>**[4]** N. Shazeer. [*Fast Transformer Decoding: One Write-Head Is All You Need*](https://arxiv.org/abs/1911.02150). 2019. arXiv:1911.02150.

<a id="ref-5"></a>**[5]** I. Beltagy, M. E. Peters and A. Cohan. [*Longformer: The Long-Document Transformer*](https://arxiv.org/abs/2004.05150). 2020. arXiv:2004.05150.

<a id="ref-6"></a>**[6]** M. Zaheer et al. [*Big Bird: Transformers for Longer Sequences*](https://arxiv.org/abs/2007.14062). NeurIPS, 2020. arXiv:2007.14062.

<a id="ref-7"></a>**[7]** J. Su et al. [*RoFormer: Enhanced Transformer with Rotary Position Embedding*](https://arxiv.org/abs/2104.09864). 2021. arXiv:2104.09864.

<a id="ref-8"></a>**[8]** T. Dao, D. Y. Fu, S. Ermon, A. Rudra and C. Ré. [*FlashAttention: Fast and Memory-Efficient Exact Attention with IO-Awareness*](https://arxiv.org/abs/2205.14135). NeurIPS, 2022. arXiv:2205.14135.

<a id="ref-9"></a>**[9]** J. Ainslie et al. [*GQA: Training Generalized Multi-Query Transformer Models from Multi-Head Checkpoints*](https://arxiv.org/abs/2305.13245). EMNLP, 2023. arXiv:2305.13245.

<a id="ref-10"></a>**[10]** T. Dao. [*FlashAttention-2: Faster Attention with Better Parallelism and Work Partitioning*](https://arxiv.org/abs/2307.08691). 2023. arXiv:2307.08691.

<a id="ref-11"></a>**[11]** DeepSeek-AI et al. [*DeepSeek-V2: A Strong, Economical, and Efficient Mixture-of-Experts Language Model*](https://arxiv.org/abs/2405.04434). 2024. arXiv:2405.04434.

<a id="ref-12"></a>**[12]** T. Zadouri et al. [*FlashAttention-4: Algorithm and Kernel Pipelining Co-Design for Asymmetric Hardware Scaling*](https://arxiv.org/abs/2603.05451). 2026. arXiv:2603.05451.

<a id="ref-13"></a>**[13]** S. Jain and B. C. Wallace. [*Attention Is Not Explanation*](https://arxiv.org/abs/1902.10186). NAACL-HLT, 2019. arXiv:1902.10186.

<a id="ref-14"></a>**[14]** S. Wiegreffe and Y. Pinter. [*Attention Is Not Not Explanation*](https://arxiv.org/abs/1908.04626). EMNLP-IJCNLP, 2019. arXiv:1908.04626.

<a id="ref-15"></a>**[15]** Stanford CS224N. *Self-Attention and Transformers*. Assignment 3, Winter 2026. Section 1.

<a id="ref-16"></a>**[16]** Stanford CS336. *Assignment 2: Systems and Parallelism*. Spring 2026. FlashAttention implementation exercises.

<a id="ref-17"></a>**[17]** PyTorch. [*Scaled dot product attention*](https://pytorch.org/docs/stable/generated/torch.nn.functional.scaled_dot_product_attention.html). Functional API documentation, including mask alignment, dropout and grouped queries. Accessed December 2026.

<a id="ref-18"></a>**[18]** J. Shah et al. [*FlashAttention-3: Fast and Accurate Attention with Asynchrony and Low-precision*](https://arxiv.org/abs/2407.08608). 2024. arXiv:2407.08608.

[读懂注意力机制 · @techNmak · 第 33 页](asserts/understanding-attention/understanding-attention.pdf#page=33)
