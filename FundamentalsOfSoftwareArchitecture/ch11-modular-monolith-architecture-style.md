# 第 11 章 模块化单体架构风格

自 2020 年本书第一版问世以来，领域驱动设计（DDD）被广泛采用，领域划分也受到越来越多的重视，模块化单体（modular monolith）架构风格随之大受欢迎。因此，我们决定在第二版中新增一章，专门介绍并评分这种风格。

## 拓扑

顾名思义，模块化单体架构风格是一种单体架构。因此，它作为单个软件单元部署：一个 Web 归档（WAR）文件、.NET 中的一个程序集、Java 平台上的一个企业归档（EAR）文件，等等。由于模块化单体被视为一种领域划分的架构（按业务领域而非技术能力来组织），它的同构形态被定义为单一的部署单元，功能按领域区域分组。图 11-1 展示了模块化单体的典型拓扑。

要体会模块化单体对领域的关注究竟是什么样子，不妨对比一下传统的分层架构（见第 10 章）。分层架构的组件是按技术能力来定义和组织的：表示层、业务层、持久化层，等等。比如，维护客户资料信息所需的表示逻辑，可能由一个命名空间为 `com.app.presentation.customer.profile` 的组件来表示。该命名空间中的第三个节点代表这一层所属的技术关切（在这个例子中就是表示层）。

![图 11-1：模块化单体架构风格中，功能按领域区域分组](images/ch11/fig-11-1.png)

*图 11-1　模块化单体架构风格中，功能按领域区域分组*

相反，模块化单体的组件主要按领域来组织。因此，在一个模块化单体架构中，同样那个维护客户资料的组件会由命名空间 `com.app.customer.profile` 来表示。这里的第三个节点指的是领域关切，而非技术关切。根据组件的复杂程度，命名空间还可以在领域关切之后继续按技术关切细分，比如 `com.app.customer.profile.presentation` 或 `com.app.customer.profile.business`。

## 风格细节

在这种架构风格中，领域（某些情况下是子领域）被称为模块（module）。模块可以有两种组织方式。最简单的架构是单体结构（monolithic structure）：所有模块及其对应的逻辑组件都放在同一个代码库中，靠它们所在的命名空间或目录结构来划定边界。稍微复杂一点的选项是模块化结构（modular structure）：每个模块都表现为一个独立、自包含的制品（比如 JAR 或 DLL 文件），部署时再把这些模块组合成一个单体软件单元。

和软件架构中的其他一切一样，在这两种结构选项之间做选择取决于诸多因素和权衡。下面几节分别介绍这两种选项，并讨论它们各自的权衡。

### 单体结构

在单体结构中，代表系统的所有模块都包含在同一个源代码仓库里。交付或发布软件时，与每个模块相关的所有代码都作为一个单元部署。这种结构选项如图 11-2 所示。每个模块都由一个单独的顶层目录来表示，该目录包含组成该模块的各个组件以及可能存在的子领域。

![图 11-2：单体结构选项示例](images/ch11/fig-11-2.png)

*图 11-2　单体结构选项示例*

下面的命名空间展示了图 11-2 所示架构的模块化单体可能是什么样子：

```text
com.orderentry.orderplacement
com.orderentry.inventorymanagement
com.orderentry.paymentprocessing
com.orderentry.notification
com.orderentry.fulfillment
com.orderentry.shipping
```

这是模块化单体最简单的做法：系统的全部源代码都在一处，因而更容易维护、测试和部署。不过，要想守住每个模块的边界，就必须有严格的治理（见本章“治理”一节）。虽然这种结构选项很简单，但开发人员往往会在模块之间过度复用代码，也会放任模块之间进行过多通信（见本章“模块通信”一节）。这些做法会把一个架构良好的模块化单体变成一团没有结构的“大泥球”（Big Ball of Mud）。

### 模块化结构

采用模块化结构时，模块表现为自包含的制品（如 JAR 和 DLL 文件），然后在部署时被组装成一个单一的部署单元。图 11-3 以 Java 平台上的 JAR 文件为例展示了这种选项。

![图 11-3：使用 JAR 文件的模块化结构选项示例](images/ch11/fig-11-3.png)

*图 11-3　使用 JAR 文件的模块化结构选项示例*

这种结构的好处是，每个模块都自包含，团队可以各自处理不同的模块（见本章“团队拓扑相关考量”一节），很多时候甚至可以把这些模块放在团队自己专设的源代码仓库里。当各模块在很大程度上彼此独立时，这种选项效果很好。对于那些规模更大、更复杂，且每个模块都需要不同技能或业务知识的系统，它也很适用。采用模块化结构选项时，开发人员不太容易过度复用代码，也不太会让模块之间进行过多通信（见本章“模块通信”一节）。这种选项往往还能在模块之间形成更清晰的边界，带来更好的整体关切分离。

不过，当相互依赖的模块之间需要通信时，这种结构选项就会失去效力。遇到这种情况，反而还是单体结构的方式更有效。

### 模块通信

在这种架构风格里，模块之间的通信从来都算不上好事，但我们承认，在很多情况下它又是必要的。比如，在图 11-2 所示的架构中，`OrderPlacement` 模块必须与 `InventoryManagement` 模块通信，让对方针对所订购的商品调整库存，并执行任何额外的处理（例如，如果库存过低，就再多订一些货）。它还必须与 `PaymentProcessing` 模块通信，为订单处理付款。模块之间通信主要有两种方式，下面几节分别介绍。

#### 点对点方式

最直接的方案，是在模块之间进行简单的点对点通信。采用这种方式时，一个模块中的类文件会实例化另一个模块中的类，并调用该类中所需的方法来完成操作（见图 11-4）。

![图 11-4：模块之间的点对点通信](images/ch11/fig-11-4.png)

*图 11-4　模块之间的点对点通信*

单体结构方式的一个问题是，开发人员要实例化另一个模块中包含的任何类都太方便了。这让架构很容易从结构良好滑向“大泥球”（Big Ball of Mud）反模式（见图 9-1）。

但在模块化结构下，另一个模块中包含的类可能位于独立的外部制品（JAR 或 DLL 文件）中，而不是源代码仓库里的另一个目录。一个模块要与别的模块通信，就必须持有相应的类引用，否则无法编译，这意味着开发人员不得不在这些模块之间建立编译期依赖。针对这个问题的常见对策，是在这些模块之间创建一个共享的接口类（放在一个单独共享的 JAR 或 DLL 文件中），好让每个模块都能独立于其他模块编译。无论采用哪种做法，模块化结构下模块之间的过多通信都会导致“DLL 地狱”（DLL Hell）反模式（在 Java 平台上则是“JAR 地狱”（JAR Hell）反模式）。

#### 中介者方式

中介者方式（mediator approach）借助一个中介者组件在模块之间形成抽象层，从而解耦各个模块。中介者充当编排者，接收请求并把它们分发给合适的模块。图 11-5 展示了这种方式。

![图 11-5：中介者解耦了各个模块，使它们不必彼此通信](images/ch11/fig-11-5.png)

*图 11-5　中介者解耦了各个模块，使它们不必彼此通信*

眼光敏锐的读者会注意到，中介者方式虽然解耦了模块，但每个模块实际上都与中介者耦合在一起。这种方式并没有消除所有耦合与依赖，但它确实简化了架构，让各模块彼此保持独立。注意，需要某种 API 或接口才能调用其他模块功能的，是中介者，而不是那些依赖方模块。

## 数据拓扑

由于模块化单体架构通常作为单个软件单元部署，它一般依赖单体式的数据库拓扑。使用单一数据库有助于减少模块之间的通信，因为数据是共享的。不过，如果模块彼此独立、各自执行特定功能，即便架构本身是单体的，它们也可以拥有自己的数据库，存放特定上下文的数据。图 11-6 展示了这两种数据库拓扑选项。

![图 11-6：数据可以是单体的，各个模块也可以拥有自己的数据库](images/ch11/fig-11-6.png)

*图 11-6　数据可以是单体的，各个模块也可以拥有自己的数据库*

## 云相关考量

虽然模块化单体架构可以部署在云环境中（特别是当它是一个小型系统时），但它总体上并不太适合云部署：单体的特性使它难以利用云环境提供的按需供给能力。话虽如此，用这种架构风格实现的小型系统仍然可以利用许多云服务，比如文件存储、数据库和消息服务。

## 常见风险

与任何单体系统一样，模块化单体架构风格的首要风险在于：它可能变得太大，以至于无法妥善维护、测试和部署。单体架构本身并不坏；问题往往出在它变得太大之后。所谓“太大”因系统而异，但下面这些迹象表明系统可能已经过大了：

- 变更需要太久才能完成。
- 系统某一区域发生变更时，其他区域会意外出错。
- 团队成员在提交变更时彼此碍事。
- 系统启动耗时过长。

另一个风险是在代码复用上做得太过。代码复用与共享是软件开发中必要的一环，但在这种架构风格中，过度复用代码会模糊模块边界，把架构带入风险区——非结构化单体：代码高度相互依赖、到了无法理清的地步的单体架构。

模块间通信过多，是这种架构风格的又一个风险。理想情况下，模块应当彼此独立、自包含。正如已经指出的，某些模块与其他模块通信是正常的（有时也是必要的），尤其是在复杂工作流中。但是，如果模块之间的相互通信过多，就很能说明这些领域一开始就没有划分好。遇到这种情况，不妨多花些心思重新定义领域，以适应复杂的工作流和相互依赖关系。

## 治理

模块化单体风格中最核心的构件是模块，它代表某个特定的领域或子领域，通常通过目录结构或命名空间（在 Java 平台上则是包结构）来体现。因此，架构师能做的首批自动化治理工作之一，就是定义架构中要使用哪些模块，并确保代码符合这些约定。

为了编写自动化治理检查，架构师会用到一系列工具，包括面向 Java 平台的 ArchUnit、面向 .NET 平台的 ArchUnitNet 和 NetArchTest、面向 Python 的 PyTestArch，以及面向 TypeScript 和 JavaScript 的 TSArch。示例 11-1 中的伪代码确保：图 11-2 所示架构示例中的所有源代码，都落在所列出的某个命名空间之下，而这些命名空间分别代表系统中定义好的各个模块。

*示例 11-1　确保代码遵循系统所定义模块的伪代码*

```text
# The following namespaces represent the modules in the system
LIST module_list = {
   com.orderentry.orderplacement,
   com.orderentry.inventorymanagement,
   com.orderentry.paymentprocessing,
   com.orderentry.notification,
   com.orderentry.fulfillment,
   com.orderentry.shipping
   }

# Get the list of namespaces in the system
LIST namespace_list = get_all_namespaces(root_directory)

# Make sure all the namespaces start with one of the listed modules
FOREACH namespace IN namespace_list {
   IF NOT namespace.starts_with(module_list) {
      send_alert(namespace)
   }
}
```

如果开发者在这些已定义模块及其对应的命名空间（或目录）之外，新建了任何额外的顶层命名空间或目录，就会收到一条告警，指明该源代码不符合架构要求。

这种治理方式对该架构风格的单体结构选项（见“单体结构”一节）很有效，但对模块化结构选项（见“模块化结构”一节）则颇具挑战，因为代码未必都放在同一个单体源代码仓库里。采用模块化结构选项时，每个模块都必须单独检查，如示例 11-2 所示。

*示例 11-2　校验 InventoryManagement 模块的伪代码*

```text
# Get the list of namespaces in the system
LIST namespace_list = get_all_namespaces(root_directory)

# Make sure all the namespaces start with com.orderentry.inventorymanagement
FOREACH namespace IN namespace_list {
   IF NOT namepace.starts_with("com.orderentry.inventorymanagement") {
      send_alert(namespace)
   }
}
```

治理模块化单体架构的另一种方式，是控制模块之间的通信量。界定什么叫“太多”通信非常主观，并且因系统而异，但大多数情况下，架构师都应设法尽量减少模块之间的相互依赖数量。示例 11-3 中的伪代码确保总的相互依赖数不超过五个通信（或耦合）点这一上限。

*示例 11-3　限制任意给定模块的依赖总数的伪代码*

```text
# Walk the directory structure, gathering modules and the source code files
# contained within those modules
LIST module_list = {
   com.orderentry.orderplacement,
   com.orderentry.inventorymanagement,
   com.orderentry.paymentprocessing,
   com.orderentry.notification,
   com.orderentry.fulfillment,
   com.orderentry.shipping
   }

MAP module_source_file_map
FOREACH module IN module_list {
  LIST source_file_list = get_source_files(module)
  ADD module, source_file_list TO module_source_file_map
}

# Determine how many references exist for each source file and send an alert if
# the system's total dependency count is greater than 5
FOREACH module, source_file_list IN module_source_file_map {
  FOREACH source_file IN source_file_list {
    incoming count = used_by_other_module(source_file, module_source_file_map) {
    outgoing_count = uses_other_module(source_file) {
    total_count = incoming count + outgoing count
  }
  IF total_count > 5 {
    send_alert(module, total_count)
  }
}
```

最后一种自动化治理形式，是限制某个特定模块与另一个模块对话，从而确保模块彼此独立。比如，在图 11-2 中，`OrderPlacement` 模块不应与 `Shipping` 模块通信。示例 11-4 给出了治理这一依赖关系的 Java ArchUnit 代码。

*示例 11-4　治理特定模块之间依赖限制的 ArchUnit 代码*

```java
public void order_placement_cannot_access_shipping() {
   noClasses().that()
   .resideInAPackage("..com.orderentry.orderplacement..")
   .should().accessClassesThat()
   .resideInAPackage("..com.orderentry.shipping..")
   .check(myClasses);
}
```

## 团队拓扑相关考量

由于模块化单体被视为领域划分的架构，当团队也按领域区域来对齐（比如具有专业分工的跨职能团队）时，它才能发挥最佳效果。当需求来自某个领域时，一个专注于该领域的跨职能团队可以协力完成这项功能，从表示逻辑一直做到数据库。反过来，按技术类别组织的团队（比如 UI 团队、后端团队、数据库团队等等）与这种架构风格配合得并不好，主要原因是它采用领域划分。把基于领域的需求交给按技术组织的团队，需要大量的沟通与协作，而这往往很难做到。

下面结合第 9 章“团队拓扑与架构”一节所述的几种具体团队拓扑，谈谈与模块化单体风格的匹配考量：

**流对齐团队**

流对齐团队通常负责从起点到终点完整地贯穿系统流程，这与模块化单体单一部署、总体自包含的形态十分契合。

**赋能团队**

由于这种风格模块化程度高、关切分离充分，赋能团队拓扑也很适用。专家和跨层团队成员可以给系统引入额外的模块，提出建议并开展实验，同时对其他现有模块的影响降到最低。

**复杂子系统团队**

模块化单体架构中的每个模块通常根据其领域或子领域承担特定角色（比如 `PaymentProcessing`）。这与复杂子系统团队拓扑配合得很好，因为不同的团队成员可以专注于复杂的领域或子领域处理，而不受其他团队成员（以及其他模块）的干扰。

**平台团队**

由于这种架构风格高度模块化，开发者可以通过统一使用通用工具、服务、API 和任务，享受到平台团队拓扑带来的好处。

## 风格特征

特征评分表（见图 11-7）中的一星表示该架构特征在这套架构中支持得不好，而五星则表示该架构特征是这种架构风格最突出的优点之一。评分卡中列出的各项特征在第 4 章有详细描述和定义。

模块化单体架构风格是一种领域划分的架构，因为它的应用逻辑被划分到了各个模块中。由于它通常以单体方式部署，其架构量子一般为 1。

总体成本、简单性和模块化，是模块化单体架构风格的主要优势。由于本质上是单体，这类架构没有分布式架构风格所伴随的复杂度。它们更简单、更容易理解，构建和维护的成本也相对较低。架构上的模块化，通过代表不同领域和子领域的各模块之间的关切分离来实现。

可部署性和可测试性虽然只有两星，但由于模块化程度较高，模块化单体在这两项上的评分略高于分层架构。话虽如此，这种架构风格终究还是单体：因此，部署的仪式感、风险、频率以及测试的完备性，都会对这些评分产生负面影响。

模块化单体架构的弹性和可伸缩性评分很低（一星），主要原因是它采用单体部署。虽然可以让单体中的某些功能比其他功能扩展得更多，但这通常需要非常复杂的设计技巧（如多线程、内部消息以及其他并行处理手法），而这种架构并不擅长这些。

![图 11-7：模块化单体的架构特征星级评分](images/ch11/fig-11-7.png)

*图 11-7　模块化单体的架构特征星级评分*

模块化单体的单体部署方式不支持容错。如果架构中的某个小部分引发内存耗尽，整个应用单元都会崩溃。此外，和大多数单体应用一样，较高的平均恢复时间（mean time to recovery，MTTR）也会影响整体可用性，启动时间通常以分钟计。

### 何时使用

由于简单且成本低，在预算和时间非常紧张时，模块化单体架构风格是不错的选择。它也适合用来启动一个新系统。如果系统的架构方向尚不明确，先从模块化单体起步，日后再迁移到更复杂、更昂贵的分布式架构风格（例如基于服务的架构，见第 14 章；或微服务架构，见第 18 章），通常比一开始就跳进分布式架构更有效。

模块化单体也很适合专注于领域的团队，比如带有专业分工的跨职能团队。这能让每个团队从头到尾专注于架构中的某个特定模块，与其他领域团队只需最少的协调。当系统的大多数变更都是基于领域的变更时（比如给客户愿望清单中的商品加上过期日期），这种架构风格同样很合适。

最后，由于模块化单体是领域划分的架构，它很适合正在实践 DDD 的团队。

### 何时不使用

不使用这种架构风格的首要原因，是系统或产品在某些运行类特征上有很高的要求，比如可伸缩性、弹性、可用性、容错能力、响应性和性能。和大多数单体架构一样，模块化单体并不适合应对这些架构关切。

如果大多数变更都是技术导向的（比如不断更换用户界面或数据库技术），也要避免使用模块化单体。因为这种架构是领域划分的，这类变更会波及每一个模块，通常需要领域团队之间进行大量沟通与协调。在这些情况下，分层架构风格（见第 10 章）要好得多。

## 示例与用例

EasyMeals 是一家新开的社区外送餐厅，服务那些忙完一天回到家后常常没时间做饭的上班族。饥肠辘辘的顾客可以在网上下单一份不错的晚餐，一小时内就能送到家门口。

作为一家小型本地餐厅，EasyMeals 对可伸缩性或响应性没有很高的要求。而且由于预算有限，他们也不想花大钱去搞一套复杂的软件系统。这样的业务问题形态，使模块化单体成为 EasyMeals 的合适选择。

图 11-8 展示了 EasyMeals 的简单餐厅管理系统，如果采用模块化单体架构风格，可能就是这个样子。

![图 11-8：使用模块化单体风格构建的小型餐厅点餐与管理系统](images/ch11/fig-11-8.png)

*图 11-8　使用模块化单体风格构建的小型餐厅点餐与管理系统*

顾客通过一个专用的用户界面访问 `PlaceOrder` 和 `PaymentProcessing` 模块，而餐厅员工通过另一个不同的界面访问。[^1]以下命名空间代表该系统中各个模块：

```text
com.easymeals.placeorder
com.easymeals.payment
com.easymeals.prepareorder
com.easymeals.delivery
com.easymeals.recipes
com.easymeals.inventory
```

`PlaceOrder` 模块让每位顾客查看菜单、挑选菜品、填写姓名、地址和支付信息，然后提交订单。该模块的组件可以用以下命名空间来表示，源代码则实现其中的各个主要功能：

```text
com.easymeals.placeorder.menu
com.easymeals.placeorder.shoppingcart
com.easymeals.placeorder.customerdata
com.easymeals.placeorder.paymentdata
com.easymeals.placeorder.checkout
```

这个例子说明，模块化单体中的一个模块由一到多个组件组成（见第 8 章）。

`PaymentProcessing` 模块负责完成支付。EasyMeals 接受信用卡、借记卡和 PayPal；这种架构的模块化特性使得增加一种新的支付方式（比如会员积分）很容易。顾客在 `PlaceOrder` 模块中输入这些信息，该模块再把信息传给 `PaymentProcessing` 模块。该模块的组件可以用以下命名空间来表示：

```text
com.easymeals.payment.creditcard
com.easymeals.payment.debitcard
com.easymeals.payment.paypal
```

订单一经支付，`PlaceOrder` 模块就会与 `PrepareOrder` 模块通信，后者把整份订单显示给厨房员工。烹饪完成后，厨房员工把订单标记为可以配送，订单随后被发送到 `Delivery` 模块。以下命名空间代表 `PrepareOrder` 模块中的组件：

```text
com.easymeals.prepareorder.displayorder
com.easymeals.prepareorder.ready
```

`Delivery` 模块为订单指派配送员，并标明配送地址。它允许配送员把订单标记为已送达（从而结束该订单的生命周期），也可以记录任何问题（比如前门有只凶狗，或者顾客不在家）。以下命名空间代表 `Delivery` 模块中的组件：

```text
com.easymeals.delivery.assign
com.easymeals.delivery.issues
com.easymeals.delivery.complete
```

`Recipes` 模块让厨师和管理人员可以向菜单中添加菜品，并维护每道菜的配料和用量清单。以下命名空间代表 `Recipes` 模块中的组件：

```text
com.easymeals.recipes.view
com.easymeals.recipes.maintenance
```

最后，`IngredientsInventory` 模块负责确保手头有足够的配料来制作菜单上的菜品。这个模块比其他模块稍微复杂一些：它有一个复杂的 AI 组件，可以预测销量，从而把每周采购配料的过程自动化。

以下命名空间代表 `IngredientsInventory` 模块中的组件：

```text
com.easymeals.inventory.maintenance
com.easymeals.inventory.forecasting
com.easymeals.inventory.ordering
com.easymeals.inventory.suppliers
com.easymeals.inventory.invoices
```

就这些了！模块化单体的简单性及其模块化程度，使得定位和维护代码以修复缺陷或添加新功能都相对容易。这正体现了这种简单直白的架构风格的力量。

[^1]: 原文此句为“Customers access the PlaceOrder and PaymentProcessing modules through a dedicated user interface through a different UI.”，表述似有脱漏；据图 11-8，顾客与餐厅员工分别使用各自的 HTTP 客户端界面，译文据此补出后半句。
