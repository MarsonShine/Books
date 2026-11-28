# 联合类型：把“几种可能”写进类型

一个方法返回“成功的结果”，或者“没找到”，或者“输入已过期”。这三件事在 C# 里怎么表达，决定了调用方会不会漏掉其中一种。在 C# 15 之前，我们只能靠约定把它们塞进一个类型，然后靠人记住哪些组合合法。

## 先看三种旧写法各自漏了什么

### 写法一：枚举 + 可空载荷

`MS.Microservice` 的幂等存储原本这样返回查询结果（`cee8881` 之前）：

```csharp
public enum IdempotencyLookupKind { Missing, Replay, DifferentRequest }

public readonly record struct IdempotencyLookup(IdempotencyLookupKind Kind, IdempotencyResponse? Response);
```

它的合法状态只有三种：

| `Kind` | `Response` | 含义 |
| --- | --- | --- |
| `Missing` | `null` | 没有记录 |
| `Replay` | 非空 | 命中同一请求，可以重放响应 |
| `DifferentRequest` | `null` | 键被另一个请求占用 |

但类型本身有 `3 × 2 = 6` 种组合，另外三种（`Missing` 带响应、`Replay` 不带响应、`DifferentRequest` 带响应）同样能构造出来。调用方写的是：

```csharp
var existing = await store.FindAsync(request, http.RequestAborted);
if (existing.Kind == IdempotencyLookupKind.Replay)
{
    await WriteStoredAsync(http, existing.Response!);
    return false;
}
if (existing.Kind == IdempotencyLookupKind.DifferentRequest) { /* ... */ }
```

`Response!` 那个空宽容断言，就是类型没有表达“`Replay` 时必有响应”的代价。编译器无法检查它，只能靠测试。

### 写法二：可空字段的记录

`knowledge_graph` 的四类导入场景（单词、句子、语篇、句型）原本各自定义了一个带可空行的结果：

```csharp
private sealed record RowValidationResult(ValidatedWordRow? Row, IReadOnlyCollection<string> Errors);
```

`Row != null` 表示成功，否则看 `Errors`。于是四个场景里都出现了同样的投影：

```csharp
var validationErrors = rowValidationResults.SelectMany(p => p.Errors).ToList();
var validRows = rowValidationResults.Where(p => p.Row != null)
    .Select(p => p.Row!)
    .GroupBy(p => p.CatalogueId)
    /* ... */
```

问题不在于写法难看，而在于 `Row == null && Errors.Count == 0` 这种“既没行也没错误”的状态同样是合法值。四个场景各自维护一份同样的判断，改一处忘一处就会静默丢行。

### 写法三：抽象基类

第三种常见做法是给结果建一个抽象基类，让每一种结局继承它：

```csharp
internal abstract record SaveOutcome;
internal sealed record GeneratedOutcome(int Version) : SaveOutcome;
internal sealed record ReusedOutcome(int Version) : SaveOutcome;
```

它能表达“某种结局带某个数据”，但基类是开放的：任何程序集都能再派生一个 `SaveOutcome`。于是每个 `switch` 都得写 `default: throw new InvalidOperationException(...)`，新增结局时编译器也不会提醒你漏了哪个分支——只有跑到那条路径才会炸。

`MS.Microservice` 明确保留了一处这样的设计：Lab 里的订单命令与事件是**公开**抽象类型，外部消费者可以扩展未知事件，所以那里没有改成 `closed`（详见[升级与迁移手册](migration.md#not-adopted)）。

## C# 15 的 union 做了什么

`union` 把“case 类型的封闭列表”直接写进声明：

```csharp
public record Product(string Name, decimal Price);
public record Missing(string Id);

public union Lookup(Product, Missing);
```

编译器把这个声明展开成一个 **struct**：带上 `[Union]` 特性、实现 `IUnion` 接口、为每个 case 类型生成一个公开构造函数、再加一个 `object?` 的 `Value` 属性。调用方拿到的是值类型，写起来却像在用一个抽象类型：

```csharp
Lookup found = new Product("键盘", 120m);   // 隐式 union 转换
Lookup missingValue = new Missing("P-404");
```

模式匹配会直接检查 `Value` 里的内容，`switch` 表达式覆盖全部 case 类型时就是穷举的：

```csharp
static string Describe(Lookup value) => value switch
{
    Product product => $"{product.Name}={product.Price}",
    Missing missing => $"missing:{missing.Id}"
};
```

三件事需要记住：

- union 不定义新数据成员，它只组合已有类型；也不提供相等性、克隆、解构。
- 值类型作 case 时会被装箱存进 `Value`（`object?`）。全引用类型的 case 没有这一步。
- union 声明可以带方法体，但有约束：不能有实例字段、自动属性、字段式事件，也不能自己声明单参数公开构造函数（那是编译器生成的位置）。

项目里的三种用法正好覆盖了简单组合、泛型组合、带行为的组合。

## 用法一：一次查询的三种结局

`MS.Microservice` 用 union 替换了前面那个“枚举 + 可空响应”（提交 `cee8881`，2026-11-16）：

```csharp
/// <summary>No committed record exists for this operation, actor and key.</summary>
public sealed class IdempotencyMissing
{
    internal static IdempotencyMissing Instance { get; } = new();
    private IdempotencyMissing() { }
}

/// <summary>The key belongs to a request with a different representation.</summary>
public sealed class IdempotencyDifferentRequest
{
    internal static IdempotencyDifferentRequest Instance { get; } = new();
    private IdempotencyDifferentRequest() { }
}

/// <summary>A missing key, a replayable response, or a key used for a different request.</summary>
public union IdempotencyLookupResult(IdempotencyMissing, IdempotencyResponse, IdempotencyDifferentRequest)
{
    /// <summary>Maps this result to the original lookup contract.</summary>
    public IdempotencyLookup ToLegacyLookup() => this switch
    {
        IdempotencyMissing => new(IdempotencyLookupKind.Missing, null),
        IdempotencyResponse response => new(IdempotencyLookupKind.Replay, response),
        IdempotencyDifferentRequest => new(IdempotencyLookupKind.DifferentRequest, null),
        null => throw new InvalidOperationException("An uninitialized idempotency lookup has no result.")
    };
}
```

几个设计点值得拆开看。

**两个“没有数据”的结局用单例。** `IdempotencyMissing` 和 `IdempotencyDifferentRequest` 都只有一个私有构造与一个静态 `Instance`。查询未命中时返回同一个对象，不分配。三个 case 又都是引用类型，所以 union 内部只存一个 `object?` 引用，没有任何装箱。

**方法体把“旧契约”留在原地。** `ToLegacyLookup()` 负责把新类型投影回 `IdempotencyLookup`，旧调用方不用改：

```csharp
public async Task<IdempotencyLookup> FindAsync(IdempotencyRequest request,
    CancellationToken cancellationToken = default)
    => (await FindResultAsync(request, cancellationToken)).ToLegacyLookup();
```

**`null` 分支不是多余的。** union 是 struct，`default` 值的内容就是 `null`。没有这一臂，这个 `switch` 表达式会抛 `SwitchExpressionException`；有了它，错误信息能说清是“查询结果未初始化”。仓库里有一条测试专门盯这个行为：

```csharp
[Fact]
public void DefaultTypedLookupCannotBeMistakenForMissing()
{
    IdempotencyLookupResult result = default;
    Assert.Null(result.Value);
    Assert.Throws<InvalidOperationException>(() => result.ToLegacyLookup());
}
```

**调用方从比较枚举值改成按类型分支。** Reference 站点的执行器（`ReferenceHttpIdempotencyExecutor`）在 `cee8881` 里同步改写：

```csharp
var existing = await store.FindResultAsync(request, http.RequestAborted);
switch (existing)
{
    case IdempotencyResponse response:
        await WriteStoredAsync(http, response);
        return false;
    case IdempotencyDifferentRequest:
        await WriteDifferentRequestAsync(http);
        return false;
    case IdempotencyMissing:
        break;
    default:
        throw new InvalidOperationException("The idempotency lookup returned an unknown result.");
}
```

这里的 `default` 是**有意保留**的：它挡的是“`Value` 里出现 case 类型之外的东西”这一不可能状态，属于防御性代码。注意这段是 `switch` 语句，没有 `CS8509` 保护；如果改写成 `switch` 表达式并覆盖三个 case，漏写任何一个都会被编译器点名，那时 `default` 才真正多余。

改动之后，`469a76a` 又对同一个方法做了性能重构（编译查询、缓存键、指纹比较），返回类型没有变：

```csharp
public async Task<IdempotencyLookupResult> FindResultAsync(IdempotencyRequest request,
    CancellationToken cancellationToken = default)
{
    ArgumentNullException.ThrowIfNull(request);
    EnsureModel();
    // Use the host provider's cache and its model/options key, just as ordinary LINQ queries do.
    var key = context.GetService<ICompiledQueryCacheKeyGenerator>().GenerateCacheKey(Lookup, async: true);
    var query = context.GetService<IMemoryCache>().GetOrCreate((typeof(StoredResponse), key), static entry =>
    {
        entry.SetSize(10); // EF's default cache accounts for a compiled query as 10 units.
        return EF.CompileAsyncQuery(Lookup);
    })!;
    var record = await query(context, request.ScopeHash, request.KeyHash, request.RequestHash, cancellationToken);
    if (record is null) return IdempotencyMissing.Instance;
    if (!string.Equals(record.RequestHash, request.RequestHash, StringComparison.Ordinal))
        return IdempotencyDifferentRequest.Instance;
    /* ... */
}
```

这说明 union 不是“重对象”：把返回类型换成 union 之后，热路径仍然只返回已有对象的引用，没有因为这层包装新增分配，性能优化照样落得下去。

## 用法二：一个泛型 union 统一四类导入校验

`knowledge_graph` 的四个导入场景原本各写一份 `RowValidationResult`，`0501785` 之后合并成一个泛型 union（`src/Fz.ChatGPT.Web/AppServices/ImportPipeline/Scenarios/ImportRowValidation.cs`）：

```csharp
internal sealed record RowValidationErrors(IReadOnlyList<string> Messages);

internal union RowValidationResult<TRow>(TRow, RowValidationErrors) where TRow : class;

internal static class ImportRowValidation
{
    internal static (List<TRow> Rows, List<string> Errors) Partition<TRow>(
        IEnumerable<RowValidationResult<TRow>> results) where TRow : class
    {
        List<TRow> rows = [];
        List<string> errors = [];

        foreach (var result in results)
        {
            switch (result)
            {
                case RowValidationErrors invalid:
                    errors.AddRange(invalid.Messages);
                    break;
                case TRow row:
                    rows.Add(row);
                    break;
                case null:
                    throw new InvalidOperationException("导入行缺少验证结果。");
            }
        }

        return (rows, errors);
    }
}
```

四个场景（单词、句子、语篇、句型）的校验方法现在都返回 `RowValidationResult<ValidatedXxxRow>`，成功时直接 `return new ValidatedWordRow(...)`，失败时 `return new RowValidationErrors(errors)`，由隐式转换进入 union。原来那四段 `Where(p => p.Row != null).Select(p => p.Row!)` 全部消失，只剩一行：

```csharp
var (validatedRows, validationErrors) = ImportRowValidation.Partition(rowValidationResults);
```

这里有几个容易忽略的细节。

**`switch` 语句既没有穷举检查，落空时也不会报错。** 上面的 `Partition` 用的是 `switch` 语句而不是表达式。穷举分析（`CS8509`）只作用于 `switch` 表达式；写成语句时，编译器不会因为你漏了一个 case 而报警，运行时也只是“没有模式匹配、什么也不做”。因此这里的三臂是运行时约定，`case null` 是实打实的防御：没有它，未初始化的 union 会被静默跳过——行既不进 `rows` 也不进 `errors`，导入结果悄悄少一行。仓库里那条 `Uninitialized_result_is_rejected` 测试，测的正是这一臂。

`case RowValidationErrors` 放在 `case TRow row` 之前属于防御性排序。约束只要求 `TRow : class`，如果某次调用把 `TRow` 指定成 `RowValidationErrors`，两个模式都能匹配；先写具体类型，才不会把错误结果当成行数据。

**`case null` 让它能挡住未初始化值。** 测试里直接构造了这种输入：

```csharp
RowValidationResult<string>[] results = ["row 2", default];
Assert.Throws<InvalidOperationException>(() => ImportRowValidation.Partition(results));
```

`"row 2"` 能隐式转成 `RowValidationResult<string>`，`default` 则是“内容为 null 的 union”。没有 `case null`，这条数据会被静默跳过：既不加进 `rows`，也不产生错误信息——比抛异常难查得多。

**`where TRow : class` 是设计选择，不是语法要求。** 实测去掉约束仍能编译。保留它有两个理由：一是让 `case null` 的语义稳定（将来若有人用值类型作 `TRow`，union 会装箱，`null` 分支的含义也会变得含混）；二是约束本身就是文档，读签名的人立刻知道 case 都是引用类型。

## 用法三：在事务内部替掉 `Either`

`MS.Microservice` 的 Reference 应用原本让工作单元直接返回 `Either<Error, ProfileView>`。`9466209` 之后，事务内部换成 union，公开边界再转换回去（`samples/Reference/MS.Microservice.Reference.Application/Outcome.cs`）：

```csharp
// Success types must not overlap Error; the union matches cases by runtime type.
internal union Outcome<T>(Error, T) where T : class;

internal static class OutcomeExtensions
{
    internal static Either<Error, T> ToEither<T>(this Outcome<T> result, string emptyMessage) where T : class
        => result switch
        {
            Error error => Left(error),
            T value => Right(value),
            null => throw new InvalidOperationException(emptyMessage)
        };
}
```

业务代码因此可以在事务里直接 `return Error.Conflict(...)` 或 `return view`：

```csharp
var result = await unit.ExecuteAsync<Outcome<ProfileView>>(async token =>
{
    if (await profiles.FindAsync(profile.Issuer, profile.Subject, token) is not null)
        return Error.Conflict("A profile already exists for this external identity.");
    profiles.Add(profile);
    await EnqueueChangesAsync(profile, actor, token);
    return ProfileView.From(profile);
}, cancellationToken);
return result.ToEither("A profile operation returned no result.");
```

注释里那句 “Success types must not overlap Error” 是给后来者看的：union 靠运行时类型匹配 case，如果成功类型也能转成 `Error`，`switch` 的臂序就会决定语义。这正是官方文档提醒的“两个 case 都适用时按转换优先级选择，无法判定就报错”。约束 `T : class` 让成功类型始终是引用类型，避免 `T` 恰好是 `Error` 的基类或包装类型时出现歧义。

**为什么不直接给共享的 `Either<L,R>` 加 `[Union]`？** 仓库的实验记录给了两个理由：`Either` 被多个模块公开使用，带有自己的 `Match`、相等性和默认值语义；而且它在 `JsonSerializerOptions.IgnoreReadOnlyProperties = true` 下的序列化结果是 `{}`，加 `[Union]` 后同样的调用会抛 `InvalidOperationException`。结论是先把内部结果类型迁走，公开边界原样保留——不是“共享类型永远不能迁”，而是“迁移前要单独定义并验证它的序列化契约”。

## 语义细节

### 隐式转换

每个 case 类型到 union 都有隐式转换，走的是编译器生成的构造函数。如果该类型本身定义了到 union 的隐式转换运算符，用户定义的那一个优先。

### 模式匹配看的是内容

`case Product product` 检查的是 `Value` 是不是 `Product`，不是 union 实例本身。因此：

```csharp
public static bool IsUnion(Lookup value) => value is Lookup;   // error CS8121
```

报错原文是“`Lookup` 类型的模式无法处理 `Lookup` 类型的表达式”——它不允许你拿 union 自己的类型去测自己。要测“有没有内容”，写 `value is null` 或 `value.Value is not null`；要捕获 union 本身，用 `var` 模式。

### `null` 与 `default`

对 struct union，`null` 模式检查 `Value` 是否为 `null`。`default(Lookup)` 的 `Value` 就是 `null`，所以：

```csharp
ValidationResult<Row> uninitialized = default;
Console.WriteLine(uninitialized.Value is null);        // True
```

此时如果 `switch` 表达式没有 `null` 分支，运行时会抛 `SwitchExpressionException`（实测输出里那行 `default union switch throws: SwitchExpressionException`）。

### 穷举性

漏掉一个 case 类型，编译器给 `CS8509` 警告，并在消息里点名缺的那个：

```text
warning CS8509: switch 表达式不处理其输入类型的所有可能的值(它不是穷举)。例如，模式“Missing”未包含在内。
```

如果 case 类型本身可空（比如 `union Pet(Cat, Dog?, Bird)`），省略 `null` 分支还会额外得到 `CS8655`。**不要用 `var` 或 `_` 兜底**：兜底分支接受任何新 case，编译器就没法在你新增 case 时提醒你了。

### 装箱与分配

值类型 case 会被装箱进 `object?`。项目里的 case 全是引用类型：`IdempotencyResponse` 是 class，`ValidatedWordRow` 等是 record class，`Error` 也是 class。所以在这两个仓库里，union 只是多了一层引用字段，没有额外堆分配。如果 case 是 `int`、`Guid` 这类值类型，就要接受装箱，或改用[自定义 union 类型](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/union#custom-union-types)提供的 `HasValue`/`TryGetValue` 非装箱访问模式。

### 序列化

union 没有“自动的” JSON 契约承诺。`System.Text.Json` 看到的是一个带 `Value` 属性的 struct，序列化结果取决于默认规则与你的配置，跨版本可能变化。两个仓库的处理方式一致：**union 只出现在模块内部或返回值上，凡是跨进程、跨版本、写进数据库或响应体的地方，仍然用原来的 DTO/record**。

## 怎么用：一张决策表

| 你的场景 | 适合的做法 |
| --- | --- |
| 方法返回“成功值 / 业务错误”，且调用方必须都处理 | union（`Outcome<T>` 式） |
| 一个查询有 3 种以上互斥结局，部分结局不带数据 | union + 单例 case（`IdempotencyLookupResult` 式） |
| 多个模块共享同一种“成功/失败”，已有 `Match`、相等性语义 | 先保留原类型，只在内部边界使用 union |
| 分支会长期扩展、需要第三方继承 | 抽象基类或接口，不要 `closed`，也不要 union |
| 需要序列化成稳定协议 | 普通 record/DTO，union 只在内部转换 |
| 只是想把几个字段捆在一起 | record，不是 union |

迁移步骤（两个仓库实际走的路）：

1. 找出“返回类型 + 一个可空载荷”或“枚举 + 载荷”的位置，列出合法组合。
2. 给每个合法组合建 case 类型；不带数据的用单例，带数据的用 record。
3. 声明 union，把工厂方法写成返回 union 的 `switch` 表达式。
4. 消费端逐个改成按类型分支，先保留一个 `default`/`null` 臂，等测试补齐再决定是否删除。
5. 补三类测试：每个 case 一条、`default` 一条、兼容层一条。

## 常见坑

- **把 union 当记录用。** union 不生成相等性、解构、`ToString` 重写。要比较、要打印，自己写方法或在 case 类型上做。
- **用 `_` 兜底。** 兜底分支会把“新增 case”变成静默行为，直接抵消穷举检查的价值。
- **忘记 `null` 臂。** union 是 struct，`default` 合法存在。写成 `switch` 表达式时抛 `SwitchExpressionException`，写成 `switch` 语句时静默跳过——后者更难发现。
- **在 union 上写 `value is SomeCaseUnionType`。** 得到的是 `CS8121`，应该测内容而不是测外壳。
- **case 类型互相可转换。** 例如 `union R(object, string)`：`R r = "text"` 会按转换优先级选 `string`，不会报错；但两个同样“适用”的 case 会报歧义错误。设计时让 case 类型互不重叠最省心。
- **把 union 直接塞进公共 API。** 先确认序列化契约、OpenAPI 描述、消费者版本，再决定是否越过模块边界。
- **以为 union 能替代 `closed`。** union 表达“几种互斥的值”，`closed` 表达“一个有共同基类、可能共享成员的层次”。有共享字段或方法时用后者，见[封闭层次](closed-hierarchies.md)。




