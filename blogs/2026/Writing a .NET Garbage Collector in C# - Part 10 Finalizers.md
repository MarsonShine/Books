# 用 C# 编写 .NET 垃圾回收器（第 10 部分）：终结器

译自 Kevin Gosse 的[英文原文](https://minidump.net/writing-a-net-gc-in-c-part-10/)。

[系列目录](../dotnet-gc-in-csharp.md) · [上一篇：冻结段与新的分配策略](Writing%20a%20.NET%20Garbage%20Collector%20in%20C%23%E2%80%8A%20-%20Part%209%20Frozen%20segments%20and%20new%20allocation%20strategy.md)

[喜欢这篇文章吗？不妨看看 **Pro .NET Memory Management** 第二版，进一步了解 .NET 垃圾回收器的内部机制！ ![Pro .NET Memory Management](https://minidump.net/images/progc.png)](https://amzn.to/42tg58c)

上一篇里，我们给自制的 GC 加上了冻结段支持，还顺手把分配策略整个重做了一遍，好利用 64 位进程那近乎无限的地址空间；为了省事，也正式放弃了对 32 位进程的支持。到这里，距离一个功能完整的标记-清扫 GC 已经很近了，但还有一个很重要的主题没碰：终结器（finalizer）。

如果要回顾前面的内容，随时翻这几篇：

- [第 1 部分](../2025/writing-a-net-gc-in-c-part-1.md) 简介与项目搭建
- [第 2 部分](../2025/writing-a-net-gc-in-c-part-2.md) 实现一个最小可用的 GC
- [第 3 部分](../2025/writing-a-net-gc-in-c-part-3.md) 用 DAC 检查托管对象
- [第 4 部分](../2025/writing-a-net-gc-in-c-part-4.md) 遍历托管堆
- [第 5 部分](../2025/writing-a-net-gc-in-c-part-5.md) 解码 GCDesc，找出托管对象的引用
- [第 6 部分（英文原文）](https://minidump.net/writing-a-net-gc-in-c-part-6/) 实现标记与清扫阶段
- [第 7 部分](Writing%20a%20.NET%20Garbage%20Collector%20in%20C%23%E2%80%8A%20-%20Part%207%20Marking%20handles.md) 标记句柄
- [第 8 部分](Writing%20a%20.NET%20Garbage%20Collector%20in%20C%23%E2%80%8A%20-%20Part%208%20Interior%20pointers.md) 内部指针
- [第 9 部分](Writing%20a%20.NET%20Garbage%20Collector%20in%20C%23%E2%80%8A%20-%20Part%209%20Frozen%20segments%20and%20new%20allocation%20strategy.md) 冻结段与新的分配策略

如果你有水平读得懂前面那些文章，那我默认你知道终结器是什么。不过为了确保大家理解一致，先把后面用得着的几条摆出来：

- .NET 里任何对象都可以实现终结器
- 终结器的执行时机不确定：运行时既不保证会不会执行，也不保证什么时候执行。但有一点是保证的——只要对象还被引用着，终结器就不会跑
- 终结器跑在一个专用线程上
- 终结器的执行顺序也不确定：如果 A 引用 B，而两者都实现了终结器，B 有可能先于 A 被终结
- 关键终结器（critical finalizer）是唯一的例外：它们保证在所有“普通”终结器之后执行
- 终结器可以让对象的引用逃逸出作用域，也就是把对象“复活”（resurrect）。被复活的对象可以重新注册终结

铺垫完毕，开工。

## CLR 里的终结器

CLR 实现终结器的方式，在我看来有点出人意料。具体说，我觉得这里存在关注点分离的问题。按我的预期，可终结对象的追踪和真正的终结，都该由执行引擎（execution engine，EE）负责；GC 只需要在对象不再被引用时通知 EE 一声。可实际上，正如接下来要看到的，几乎所有活儿都是 GC 在干，EE 只负责跑真正的终结器。

从 API 上看，GC 需要实现下面这几个方法：

- `SetFinalizationRun`：处理对 `GC.SuppressFinalize` 的调用
- `RegisterForFinalization`：处理对 `GC.ReRegisterForFinalize` 的调用
- `GetNextFinalizable`：由执行引擎调用，取下一个该被终结的对象
- `GetExtraWorkForFinalization`：允许 GC 在终结器线程上跑自己的活
- `GetNumberOfFinalizable`：据我所知现在已经不用了。.NET Framework 时代它用来在关闭过程中跟踪终结器线程的进度，一旦发现没有进展就中止终结

看得出来，几乎什么都要 GC 来包办，执行引擎只是过来敲个门，取下一件要干的活。

那计划是什么？垃圾回收过程中，我们必须知道哪些对象是可终结的，才不会立刻把它们回收掉。一种做法是把它们放进一个专门的列表。原版 .NET GC 管这个列表叫“终结队列（finalization queue）”（虽说严格来讲它并不是队列）。回收结束时，我们还要告诉执行引擎哪些对象必须被终结——也就是那些可终结、且已经没人引用的对象。但终结是异步执行的，执行引擎一次只取一个（通过 `GetNextFinalizable`），所以这些对象得放进另一个列表。这个列表叫 f-reachable 队列（f-reachable queue）。

## 终结队列

终结队列就是一个数组加一个计数：

```csharp
private GCObject*[] _finalizationQueue = new GCObject*[16];
private int _finalizationQueueCount;
```

我们用它来跟踪可终结对象。可终结对象的入口有两个。第一个是 `RegisterForFinalization`，托管代码调用 `GC.ReRegisterForFinalize` 时走到这里：

```csharp
private readonly Lock _finalizationLock = new();

public bool RegisterForFinalization(int gen, GCObject* obj)
{
    Write($"Registering object at {(nint)obj:X} for finalization");

    lock (_finalizationLock)
    {
        if (_finalizationQueueCount >= _finalizationQueue.Length)
        {
            var newQueue = new GCObject*[_finalizationQueue.Length * 2];
            Array.Copy(_finalizationQueue, newQueue, _finalizationQueue.Length);
            _finalizationQueue = newQueue;
        }

        _finalizationQueue[_finalizationQueueCount++] = obj;
    }

    return true;
}
```

这段很直白：先获取终结锁，确认数组够大，然后把元素塞进去；不够大就把容量翻倍。`gen` 参数表示对象属于哪一代，但我们的 GC 不分代，直接忽略。

另一个入口是 `Alloc`。线程每次分配新对象时，如果这个对象可终结，就会带着相应的标志调用 `Alloc`。我们要做的只是把调用转给 `RegisterForFinalization`：

```csharp
public GCObject* Alloc(ref gc_alloc_context acontext, nint size, GC_ALLOC_FLAGS flags)
{
    var obj = DoAlloc(ref acontext);

    if (flags.HasFlag(GC_ALLOC_FLAGS.GC_ALLOC_FINALIZE))
    {
        RegisterForFinalization(0, obj);
    }

    return obj;

    GCObject* DoAlloc(ref gc_alloc_context acontext)
    {
        // The old Alloc function
        // ...
    }
}
```

如果你还记得前面几篇：每个线程都会被授予一个分配上下文（allocation context），借此不调用 GC 就能分配对象；只有上下文用满时才会调用 `Alloc`，然后换一个新的。但对可终结对象来说，线程必须*为每一次分配*都调用 `Alloc`。这让可终结对象的分配比普通对象贵得多。

## f-reachable 队列

标记阶段结束时，我们要检查终结队列里所有没被标记的对象（没被标记，说明已经没人引用）。这些对象会被挪到 f-reachable 队列，等着执行引擎来终结。

因为关键终结器必须在所有“普通”终结器之后执行，我决定建两个独立的 f-reachable 队列：

```csharp
private readonly Queue<nint> _freachableQueue = new();
private readonly Queue<nint> _criticalFreachableQueue = new();
```

填充它们靠一个 `PrepareForFinalization` 方法，在标记完对象之后调用：

```csharp
private void PrepareForFinalization()
{
    int i = 0;

    while (i < _finalizationQueueCount)
    {
        var obj = _finalizationQueue[i];

        if (!obj->IsMarked())
        {
            if (obj->MethodTable->HasCriticalFinalizer)
            {
                _criticalFreachableQueue.Enqueue((nint)obj);
            }
            else
            {
                _freachableQueue.Enqueue((nint)obj);
            }

            _finalizationQueueCount--;
            _finalizationQueue[i] = _finalizationQueue[_finalizationQueueCount];
            _finalizationQueue[_finalizationQueueCount] = null;
        }
        else
        {
            i++;
        }
    }
}
```

我们遍历终结队列（不需要加锁，因为这发生在回收期间、所有线程都挂起的时候），找出没被标记的对象。找到一个就丢进对应的 f-reachable 队列（关键终结器的标记位在方法表上），再把它从终结队列里删掉。删除的手法也很省事：拿队尾元素覆盖它，再把队尾置空。

`GetNumberOfFinalizable` 于是实现起来就很轻：

```csharp
public nint GetNumberOfFinalizable() => _freachableQueue.Count + _criticalFreachableQueue.Count;
```

终结器线程跑起来后，会调用 `GetNextFinalizable` 取下一个要终结的对象。我们只需从 f-reachable 队列出队；队列空了，再从关键 f-reachable 队列出队：

```csharp
public GCObject* GetNextFinalizable()
{
    GCObject* obj = null;

    if (_freachableQueue.Count > 0)
    {
        obj = (GCObject*)_freachableQueue.Dequeue();
    }
    else if (_criticalFreachableQueue.Count > 0)
    {
        obj = (GCObject*)_criticalFreachableQueue.Dequeue();
    }

    return obj;
}
```

最后，在回收的最末尾唤醒终结器线程：

```csharp
_gcToClr.RestartEE(finishedGC: true);
_gcToClr.EnableFinalization(GetNumberOfFinalizable() > 0);
```

`EnableFinalization` 只有一个 `foundFinalizers` 参数，表示是否有对象在排队等终结。即便两个 f-reachable 队列都空着，终结器线程也可能被唤醒，因为它还有别的活要干，比如清理没用的同步块（后面会讲）或者释放已经死掉的线程。

## 标记阶段

现在来看看终结对标记阶段有什么影响。这里得小心，好几个因素都可能让事情悄悄出错。

我们目前的标记阶段长这样：

```csharp
private void MarkPhase()
{
    ScanContext scanContext = default;
    scanContext.promotion = true;
    scanContext._unused1 = GCHandle.ToIntPtr(_handle);

    Write("Scan roots");
    var scanRootsCallback = (delegate* unmanaged<GCObject**, ScanContext*, uint, void>)&ScanRootsCallback;
    _gcToClr.GcScanRoots((IntPtr)scanRootsCallback, 2, 2, &scanContext);

    ScanHandles();
    ScanDependentHandles();
    ClearHandles();
}
```

先标记执行引擎报告的根（`GcScanRoots`），再标记强句柄引用的对象，然后是依赖句柄，最后把不再指向有效对象的弱句柄和依赖句柄清掉。现在多了一个新的根来源：f-reachable 队列。队列里的对象已经没人引用，但在终结器跑完之前不能回收。为此我们加一个 `ScanForFinalization` 方法：先把尚未标记的对象从终结队列挪到 f-reachable 队列（就是前面写的 `PrepareForFinalization`），再把这些新根扫一遍：

```csharp
private void ScanForFinalization()
{
    PrepareForFinalization();

    ScanContext scanContext = default;

    foreach (GCObject* obj in _freachableQueue)
    {
        ScanRoots(obj, &scanContext, default);
    }

    foreach (GCObject* obj in _criticalFreachableQueue)
    {
        ScanRoots(obj, &scanContext, default);
    }
}
```

那 `ScanForFinalization` 该在什么时候调用？前面几篇里我们图省事，一直忽略了一个细节：弱引用分两种，短的（short）和长的（long）。短弱引用在垃圾回收过程中、对象不再被*用户代码*引用时就会变成 null，哪怕它还没被终结；长弱引用要等到对象*彻底*不可达才失效，也就是说，它能撑过终结。

| 阶段 | 短弱引用 | 长弱引用 |
| --- | --- | --- |
| 对象已分配（可达） | 🟢 | 🟢 |
| 不再有强引用（GC 之前） | 🟢 | 🟢 |
| 垃圾回收（发现不可达） | 🔴 | 🟢 |
| 终结（已排队 / 终结器执行中） | 🔴 | 🟢 |
| 复活（终结器重新建立引用） | 🔴 | 🟢 |
| 已终结且未复活（下一轮 GC） | 🔴 | 🔴 |

这个时序跟我们现在这种简陋的标记阶段是不兼容的。首先，`ClearHandles` 得改成按句柄类型选择性清理，而不是一把全清。其次，必须在把对象从终结队列挪到 f-reachable 队列*之前*清理短弱句柄——一旦挪过去，它们就被当成有根的了。也就是说，清理要发生在调用 `ScanForFinalization` 之前：

```csharp
private void MarkPhase()
{
    ScanContext scanContext = default;
    scanContext.promotion = true;
    scanContext._unused1 = GCHandle.ToIntPtr(_handle);

    Write("Scan roots");
    var scanRootsCallback = (delegate* unmanaged<GCObject**, ScanContext*, uint, void>)&ScanRootsCallback;
    _gcToClr.GcScanRoots((IntPtr)scanRootsCallback, 2, 2, &scanContext);

    ScanHandles();
    ScanDependentHandles();
    ClearHandles([HandleType.HNDTYPE_WEAK_SHORT]);
    ScanForFinalization();
    // ... ?
}
```

但这还没完。因为 `ScanForFinalization` 可能让一些对象重新变成有根的，所以必须再跑一遍 `ScanDependentHandles`——有些依赖句柄可能因此重新变得有效（不明白为什么的话，[标记句柄](Writing%20a%20.NET%20Garbage%20Collector%20in%20C%23%E2%80%8A%20-%20Part%207%20Marking%20handles.md)那篇里解释过）。第二遍依赖句柄扫描之后，才能放心清理那些仍然没指向已标记对象的长弱句柄和依赖句柄。

```csharp
private void MarkPhase()
{
    ScanContext scanContext = default;
    scanContext.promotion = true;
    scanContext._unused1 = GCHandle.ToIntPtr(_handle);

    Write("Scan roots");
    var scanRootsCallback = (delegate* unmanaged<GCObject**, ScanContext*, uint, void>)&ScanRootsCallback;
    _gcToClr.GcScanRoots((IntPtr)scanRootsCallback, 2, 2, &scanContext);

    ScanHandles();
    ScanDependentHandles();
    ClearHandles([HandleType.HNDTYPE_WEAK_SHORT]);
    ScanForFinalization();
    ScanDependentHandles();
    ClearHandles([HandleType.HNDTYPE_WEAK_LONG, HandleType.HNDTYPE_DEPENDENT]);
}
```

## BIT_SBLK_FINALIZER_RUN

用户代码随时可以通过 `GC.SuppressFinalize` 和 `GC.ReRegisterForFinalize` 改变对象的终结状态。如果每次调用都让 GC 去终结队列里删一个、加一个，代价高得离谱。为了把开销降下来，每个对象头里保留了一位来记录终结状态：`BIT_SBLK_FINALIZER_RUN`。为了用着方便，我们加一个 `ObjectHeader` 结构体，带一个 `HasFinalizerRun` 属性：

```csharp
[StructLayout(LayoutKind.Sequential)]
public struct ObjectHeader
{
    private const uint BIT_SBLK_FINALIZER_RUN = 0x40000000;

    private uint _value;

    public bool HasFinalizerRun
    {
        get => (_value & BIT_SBLK_FINALIZER_RUN) != 0;
        set
        {
            if (value)
            {
                _value |= BIT_SBLK_FINALIZER_RUN;
            }
            else
            {
                _value &= ~BIT_SBLK_FINALIZER_RUN;
            }
        }
    }
}
```

对象头通过 `GCObject` 结构体暴露出来。提醒一句，对象头位于对象起始位置*之前*：

```csharp
[StructLayout(LayoutKind.Sequential)]
public unsafe ref struct GCObject
{
    public MethodTable* RawMethodTable;
    public uint Length;

    public ObjectHeader* Header
    {
        get
        {
            var ptr = (int*)Unsafe.AsPointer(ref this);
            return (ObjectHeader*)(ptr - 1);
        }
    } 

    // ...
}
```

这段代码只有在你确保结构体永远不会被装箱时才安全。像例子里那样声明成 `ref struct`，就能强制做到这一点。

有了这个帮手，实现 `SetFinalizationRun`（对应 `GC.SuppressFinalize`）就是小菜一碟：

```csharp
public void SetFinalizationRun(GCObject* obj)
{
    obj->Header->HasFinalizerRun = true;
}
```

在 `RegisterForFinalization` 里，我们得确保把这个标志清掉，以防是某个已经终结过的对象又被重新注册：

```csharp
public bool RegisterForFinalization(int gen, GCObject* obj)
{
    if (obj->Header->HasFinalizerRun)
    {
        obj->Header->HasFinalizerRun = false;
        return true;
    }

    lock (_finalizationLock)
    {
        if (_finalizationQueueCount >= _finalizationQueue.Length)
        {
            var newQueue = new GCObject*[_finalizationQueue.Length * 2];
            Array.Copy(_finalizationQueue, newQueue, _finalizationQueue.Length);
            _finalizationQueue = newQueue;
        }

        _finalizationQueue[_finalizationQueueCount++] = obj;
    }

    return true;
}
```

最后，`GetNextFinalizable` 里要确保别把置了标志的对象返回出去：

```csharp
public GCObject* GetNextFinalizable()
{
    GCObject* obj = null;

    while (obj == null && (_criticalFreachableQueue.Count > 0 || _freachableQueue.Count > 0))
    {           
        if (_freachableQueue.Count > 0)
        {
            obj = (GCObject*)_freachableQueue.Dequeue();
        }
        else if (_criticalFreachableQueue.Count > 0)
        {
            obj = (GCObject*)_criticalFreachableQueue.Dequeue();
        }

        if (obj != null && obj->Header->HasFinalizerRun)
        {
            obj = null;
        }            
    }

    return obj;
}
```

## 剩下的零碎

还有两个机制没讲到。第一个，我直接把 .NET 里 [`WeakReference` 终结器的官方实现](https://source.dot.net/#System.Private.CoreLib/src/runtime/src/libraries/System.Private.CoreLib/src/System/WeakReference.T.cs,e9a953b23e026c76) 抄了过来：

```csharp
~WeakReference()
{
    Debug.Fail(" WeakReference<T> finalizer should never run");
}
```

所以 `WeakReference` 是个可终结类型，但它的终结器“永远不该执行”？甚至还专门写了个断言来验证这点？这是什么巫术？

原来 .NET 里有个机制叫*急切终结*（eager finalization）。大意是：对一组硬编码的类型（实际上只有 `WeakReference` 和 `WeakReference<T>`），终结器逻辑很简单，GC 允许——或者看到上面那个断言，也许该说“被期望”——就地直接调用它，而不交给终结器线程。这件事通过 `IGCToClr` API 暴露的 `EagerFinalized` 方法完成。所以我们必须在把对象挪到 f-reachable 队列之前先调用它：

```csharp
private void PrepareForFinalization()
{
    int i = 0;

    while (i < _finalizationQueueCount)
    {
        var obj = _finalizationQueue[i];

        if (!obj->IsMarked())
        {
            if (!_gcToClr.EagerFinalized(obj)) // If it returns true, then the object has been finalized inline
            {
                if (obj->MethodTable->HasCriticalFinalizer)
                {
                    _criticalFreachableQueue.Enqueue((nint)obj);
                }
                else
                {
                    _freachableQueue.Enqueue((nint)obj);
                }
            }

            _finalizationQueueCount--;
            _finalizationQueue[i] = _finalizationQueue[_finalizationQueueCount];
            _finalizationQueue[_finalizationQueueCount] = null;
        }
        else
        {
            i++;
        }
    }
}
```

急切终结就这些。最后一块是同步块缓存（syncblock cache），严格说它跟终结没有直接关系。我不打算在这里把同步块完整讲一遍——文章已经够长了——简单说：为了能在任意对象上加锁、并且提供稳定的哈希值，运行时需要给每个对象存一些元数据。它会尽量把这些元数据塞进对象头，但在很多场景下（比如锁竞争）对象头不够大。这时候元数据会被挪到一个专门的结构，叫同步块（syncblock），存在一张叫同步块缓存的表里。

归根结底：*托管堆之外*有一张表，存着堆里某些对象的信息。这又带来关注点分离的问题——同步块缓存由执行引擎管，对象的生命周期却由 GC 管。执行引擎想在对象死掉时回收同步块，就得让 GC 通知它。这件事通过 `SyncBlockCacheWeakPtrScan` API 完成：它接收一个回调，同步块缓存引用的每个对象都会触发这个回调；对每个引用，GC 必须回答对象是死是活。最省事的调用时机是标记阶段末尾，此时所有可达对象都已标记，判断可达性只是一次检查：

```csharp
private void MarkPhase()
{
    ScanContext scanContext = default;
    scanContext.promotion = true;
    scanContext._unused1 = GCHandle.ToIntPtr(_handle);

    Write("Scan roots");
    var scanRootsCallback = (delegate* unmanaged<GCObject**, ScanContext*, uint, void>)&ScanRootsCallback;
    _gcToClr.GcScanRoots((IntPtr)scanRootsCallback, 2, 2, &scanContext);

    ScanHandles();
    ScanDependentHandles();
    ClearHandles([HandleType.HNDTYPE_WEAK_SHORT]);
    ScanForFinalization();
    ScanDependentHandles();
    ClearHandles([HandleType.HNDTYPE_WEAK_LONG, HandleType.HNDTYPE_DEPENDENT]);

    var weakPtrScanCallback = (delegate* unmanaged<GCObject**, nint, nint, nint, void>)&WeakPtrScanCallback;
    _gcToClr.SyncBlockCacheWeakPtrScan(weakPtrScanCallback, 0, 0);
}

[UnmanagedCallersOnly]
private static void WeakPtrScanCallback(GCObject** obj, nint extraInfo, nint lp1, nint lp2)
{
    if (!(*obj)->IsMarked())
    {
        *obj = null;
    }
}
```

## ~Part10()

说真的，这比我一开始动手实现终结时预想的复杂多了。一步一步来，我们离功能完整的标记-清扫 GC 越来越近了——不过有些棘手的话题我是刻意略过的，比如可卸载的程序集上下文。和往常一样，完整代码在 [GitHub](https://github.com/kevingosse/ManagedDotnetGC/) 上。

[喜欢这篇文章吗？不妨看看 **Pro .NET Memory Management** 第二版，进一步了解 .NET 垃圾回收器的内部机制！ ![Pro .NET Memory Management](https://minidump.net/images/progc.png)](https://amzn.to/42tg58c)

## 作者信息
Kevin Gosse

## 原文链接
https://minidump.net/writing-a-net-gc-in-c-part-10/



