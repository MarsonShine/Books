# 用 C# 编写 .NET 垃圾回收器

Kevin Gosse 用 C# 和 NativeAOT 从零实现一个 .NET 垃圾回收器。第 1–5 部分准备能分配内存、能遍历对象的托管堆，第 6 部分把标记和清扫串起来，第 7–10 部分再处理句柄、内部指针、冻结段和终结器。

按原作顺序阅读。第 6 部分链接到作者的英文原文，其余各篇都有本站中文译文。

1. [项目搭建与加载自定义 GC](2025/writing-a-net-gc-in-c-part-1.md)
2. [实现最小 GC](2025/writing-a-net-gc-in-c-part-2.md)
3. [使用 DAC 检查托管对象](2025/writing-a-net-gc-in-c-part-3.md)
4. [遍历托管堆](2025/writing-a-net-gc-in-c-part-4.md)
5. [解析 GCDesc，找出对象引用](2025/writing-a-net-gc-in-c-part-5.md)
6. [实现标记与清扫（英文原文）](https://minidump.net/writing-a-net-gc-in-c-part-6/)
7. [标记句柄](2026/Writing%20a%20.NET%20Garbage%20Collector%20in%20C%23%E2%80%8A%20-%20Part%207%20Marking%20handles.md)
8. [内部指针](2026/Writing%20a%20.NET%20Garbage%20Collector%20in%20C%23%E2%80%8A%20-%20Part%208%20Interior%20pointers.md)
9. [冻结段与新的分配策略](2026/Writing%20a%20.NET%20Garbage%20Collector%20in%20C%23%E2%80%8A%20-%20Part%209%20Frozen%20segments%20and%20new%20allocation%20strategy.md)
10. [终结器](2026/Writing%20a%20.NET%20Garbage%20Collector%20in%20C%23%20-%20Part%2010%20Finalizers.md)
