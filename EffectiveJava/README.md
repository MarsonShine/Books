# Effective Java

《Effective Java》第三版读书笔记。

本章节主要收录代码示例，位于 `src/` 目录。

## 不可变日期区间

`java.sql.Date` 可以被修改。[Period](src/suggests/Period.java) 先复制两个端点，再用这两个副本检查区间顺序。`start()` 和 `getStart()` 每次都返回新的日期对象，调用方对其执行 `setTime` 不会改变区间。

在仓库根目录运行回归测试：

```sh
javac -encoding UTF-8 -d EffectiveJava/tests/bin EffectiveJava/src/suggests/Period.java EffectiveJava/tests/suggests/PeriodChecks.java
java -cp EffectiveJava/tests/bin suggests.PeriodChecks
```
