# Java 编程思想

- [并发编程技巧](docs/currency.md)
- [枚举与 EnumSet](docs/enumerated.md)

## 邮局投递示例

[PostOffice.java](src/enumerated/PostOffice.java) 用枚举定义一组按顺序尝试的投递方式。运行示例会生成十封信，并为每封信打印一个最终去向。在仓库根目录使用 JDK 11 或更高版本运行以下命令：

```sh
javac -encoding UTF-8 -d ThinkingInJava/tests/bin -sourcepath ThinkingInJava/src ThinkingInJava/src/enumerated/PostOffice.java ThinkingInJava/tests/enumerated/PostOfficeChecks.java
java -cp ThinkingInJava/tests/bin enumerated.PostOffice
java -cp ThinkingInJava/tests/bin enumerated.PostOfficeChecks
```

最后一条命令验证默认示例、按优先级投递、退回及死信，并检查迭代器在重复查询和读完时的行为。
