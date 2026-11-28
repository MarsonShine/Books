# 集合表达式参数：在 `[...]` 里指定比较器与容量

集合表达式从 C# 12 起就能写 `string[] names = ["a", "b"];`、`List<int> prices = [1, 2, 3];`，但它只能写元素。想指定比较器或容量，就得退回构造函数，或者分两步写。C# 15 补上了这个缺口：在集合表达式开头放一个 `with(...)`。

## 旧写法：三步并两步

以 `knowledge_graph` 的 AI 检索范围为例，需要把“模型选出的来源页”和“本批目标页”合并成一个大小写敏感的集合，再检查是否超过上限。C# 15 之前：

```csharp
var previous = selectedIds.Concat(target).ToHashSet(StringComparer.Ordinal);
```

或者：

```csharp
var scope = new HashSet<string>(StringComparer.Ordinal);
scope.UnionWith(selectedIds);
scope.UnionWith(target);
```

第一种写法把“合并”和“建集合”连在一起，比较器藏在 `ToHashSet` 的参数里；第二种要先声明再灌数据。如果还想预留容量，只能：

```csharp
var scope = new HashSet<string>(selectedIds.Length + target.Length, StringComparer.Ordinal);
scope.UnionWith(selectedIds);
scope.UnionWith(target);
```

同一件事，三种写法，语义都在构造函数与后续调用之间分散着。

## C# 15 的 `with(...)`

```csharp
HashSet<string> scope = [with(StringComparer.Ordinal), .. selectedIds, .. target];
```

`with(...)` 必须是集合表达式的第一个元素，参数会传给目标类型的构造函数（或集合构建器方法）。于是“范围集合”在一行里表达完：比较器、来源、目标，谁看都清楚。

规则不多，但每条都踩过：

| 规则 | 说明 |
| --- | --- |
| 必须在第一个 | 写在元素后面是 `error CS9354`：“`with(...)` 元素必须是第一个元素” |
| 参数可以是任意表达式 | 但不能是 `dynamic` |
| 数组与 span 不支持 | `Span<T>`、`ReadOnlySpan<T>`、数组目标都没有构造参数可传 |
| 不影响外层重载决议 | 参数只参与目标确定后该构造函数的决议，见下文两个坑 |

### 参数去哪里

- **目标是类或 struct，且实现了 `IEnumerable`**：参数进入构造函数，由重载决议挑选。`List<T>` 有 `(int capacity)`，`HashSet<T>` 有 `(IEqualityComparer<T>)`。
- **目标带 `[CollectionBuilder]`**：参数进入构建器的 `Create` 方法，位置在 `ReadOnlySpan<T>` 之前；元素集合永远是最后一个参数。
- **目标是接口**：只支持下表这些构造形态。

| 接口目标 | 支持的 `with(...)` |
| --- | --- |
| `IEnumerable<T>`、`IReadOnlyCollection<T>`、`IReadOnlyList<T>` | 仅 `()` |
| `ICollection<T>`、`IList<T>` | `()`、`(int capacity)`（编译器用 `List<T>` 实现） |

### 求值顺序

参数先于元素求值，元素从左到右各求值一次。展开（`.. GetItems()`）分两步：**调用** `GetItems()` 在它所在位置求值，**枚举**可能被推迟到后面的元素表达式之后。也就是说，不要依赖“展开的枚举副作用发生在后续元素之前”。

## 项目里的用法

`knowledge_graph` 的检索回调里（`AiQuestionUnderstandingProvider.cs`）：

```csharp
var selectedIds = sources.Select(x => x.GetString()!).ToArray();
if (selectedIds.Distinct(StringComparer.Ordinal).Count() != selectedIds.Length)
    throw new InvalidDataException("AI 来源检索包含重复页面。");
HashSet<string> scope = [with(StringComparer.Ordinal), .. selectedIds, .. target];
if (scope.Count > options.MaxRelatedPages) throw new InvalidDataException("AI 来源检索范围超过页面限制。");
```

三个决定各有理由：

**为什么必须传 `Ordinal`。** 页面 ID 是大小写敏感的字符串，`P1` 与 `p1` 是两页。默认的 `HashSet<string>` 用 `EqualityComparer<string>.Default`，它是区分大小写的序数比较，其实也能工作；但“默认就这样”和“显式要求这样”在评审时是两件事——显式写出比较器，读者不用再去查默认行为，后续若有人改动全局比较规则也不会被牵连。

**为什么只传比较器，不传容量。** 容量上界可以估算：两边长度之和。但来源页与目标页会重叠，重叠越多，预留越浪费。仓库的设计说明里写得很清楚：`selectedIds.Length + target.Count` 只是唯一元素数的上界，重复多时会多占内存；而先调 `Count()` 估算容量，对可能是 LINQ 序列的输入还会多枚举一次。这里的数据量是“一批题目页”，不值得为省几次扩容引入额外枚举，所以只传比较器。

**为什么用 `..` 展开而不是 `Concat`。** `Concat` 会创建一个中间迭代器，`ToHashSet` 再枚举它；集合表达式直接把两个序列的元素逐个加进目标集合，没有中间对象。两者都是 O(n)，但前者多一次分配与一层调用。

顺带一提，同一个文件里还有几处 `ToHashSet(StringComparer.Ordinal)`（例如 `questionBlocks`、`scopedAssets`），它们没有改成集合表达式，因为那些位置要么是纯 LINQ 链的末端，要么后续还要继续链式调用。集合表达式适合“一次性构造并赋给明确类型”的位置，不适合嵌在长查询中间。

## 三种写法对照

| 写法 | 适用场景 | 代价 |
| --- | --- | --- |
| `a.Concat(b).ToHashSet(comparer)` | 已在 LINQ 链中，需要延迟组合 | 多一个迭代器对象；比较器藏在参数里 |
| `[with(comparer), .. a, .. b]` | 明确要构造集合，且要指定比较规则 | 目标类型必须写在左边；不能用于 `var`（无目标类型） |
| `[with(capacity, comparer), .. a, .. b]` | 输入规模大、重复少、容量易得 | 容量估高会浪费内存；估算本身可能有成本 |

实测两种形态都符合预期：

```text
hashset count: 2; list capacity/count: 8/3
```

`["P1", "p1", "P1"]` 在 `Ordinal` 下去重成 2 个；`[with(capacity: 8), 10, 20, 30]` 的 `Capacity` 是 8、`Count` 是 3——容量是“预备的空间”，不是元素个数。

## 两个必须知道的坑

**`with(...)` 不参与外层重载决议（`CS0121`）。**

```csharp
static void Print(List<string> values) { }
static void Print(HashSet<string> values) { }

Print([with(StringComparer.OrdinalIgnoreCase), "one", "ONE"]);
```

看起来比较器只对 `HashSet<string>` 有意义，编译器应该选它——实际报 `CS0121` 调用歧义。原因：`with(...)` 的参数不参与“集合表达式能否转换成候选目标类型”的判断，只有 `with(...)` 存在与否参与。改法是把表达式先赋给 `HashSet<string>` 变量，再传给方法。

**`with(...)` 不提供泛型类型推断（`CS0411`）。**

```csharp
static void Use<T>(List<T> values) { }
Use([with(10)]);
```

容量参数推不出 `T`，集合里又没有元素可推，于是 `CS0411`。显式写 `Use<int>([with(10)])` 即可。

这两个坑的共同原因是同一条设计：参数只在**目标类型确定之后**参与构造函数选择，不参与“目标类型是什么”的推断。把它当成“构造参数”，而不是“类型提示”，就不会用错。

## 什么时候值得用

- 目标类型明确、需要比较器/容量/自定义构造参数：用，一行替代三行。
- 纯 LINQ 链的中间步骤：不要硬套，`ToHashSet(comparer)` 更自然。
- 目标是数组或 `Span<T>`：用不了，保持原写法。
- 想把 `with(...)` 当类型推断的提示：不行，显式写类型参数。

