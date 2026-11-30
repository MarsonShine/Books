# 动态内存

一般编写的代码所定义的变量和对象都有严格的生命周期。在程序启动时创建，关闭时释放；进入到定义的程序快时创建，退出当前块时释放。那些static变量都是程序第一次使用时创建，在程序结束时关闭。

除了这些对象之外，还有一些是需要动态分配的内存，不是分配在栈内存上的，而是分配在堆（Heap）中的。这些对象是不受编译器管控的，对象的释放行为是需要我们自己定义的。所以这要求我们对此要非常谨慎，稍微不注意就可能发生对象一直没有释放，内存得不到回收导致内存泄漏；又或是提前回收导致程序空指针的运行时错误。

为此c++提供了智能指针（smart point）类型来帮助我们做这些事情。

c++提供了三种动态分配内存的指针：

- shared_ptr：允许多个指针指向同一个对象，即共享对象；
- unique_ptr：只允许独占对象
- weak_ptr：弱引用，指向的是shared_ptr指针,表明不控制所指对象生命周期的智能指针。

动态分配时直接使用这三种指针类型：

```c++
auto sharedObj = shared_ptr<string>("marsonshine");
auto uniqueObj = unique_ptr<string>("summerzhu");
```

最佳初始化的方法就是使用`make_shared`分配内存

```c++
shared_ptr<string> p = make_shared<string>("happyxi");
shared_ptr<string> p2 = make_shared<string>(10, '9'); // 999999999
```

**在用智能指针初始化类型对象时，传的参数就是调用对应的类型的构造函数的参数**。如上述的`make_shared<string>(10, '9')`就是调用的`string(10, '9')`构造函数。

shared_ptr内部还维护了一个计数器变量用来记录引用的数量。在赋值和拷贝的时候都会更新这个计数器。

```
auto p = make_shared<string>("marsonshine");// 此时计数器=1
auto q(p);	// q是p的拷贝，此时计数器=2
```

当给指针赋予新值或是退出当前作用域时，计数器就会递减1。

```c++
auto p = make_shared<string>("marsonshine"); // 计数器=1
p = q; // 
```

上面例子中p指针重新赋值，那么原来指针计数器递减1，q这个对象计数器递增1，如果r原来所指的对象引用数为0就会自动释放。而控制对象的释放是通过析构函数实现的。

指针对象在容器中如果不用了要记得用`erase`删除。

关于若引用weak_ptr：

weak_ptr有个很明显的特点，就是只能通过shared_ptr来初始化：

```c++
auto p = make_shared<int>(1024);
weak_ptr<int> wp(p);	// 初始化weak_ptr
```

**weak_ptr定义之后指向原来的指针的计数器是不会自增的**。当最后指向的指针被释放时，这个若引用指针一样会无效。那么如何判断这个指针对象是否存在有效数据呢？通过`wp.lock() == true`来判断

```c++
shared_ptr<int> ret = wp.lock();
if(ret) {
	// 存在，可以对wp进行访问
}
```



## 分配内存和删除内存分配

关键字`new`完成动态内存的分配：

```c++
int *p = new int;	// 未初始化的指针对象
string *ps = new string; // 初始化为空string
string *ps2 = new string(); // 初始化值为空stirng
int *p2 = new int(); // 初始化值为0
```

关键字`delete`释放内存：

```c++
int i, *pi1 = &i, *pi2 = nullptr;
double *pd = new double(33), *pd2 = pd;
delete i; // delete只能删除指针
delete pi1; // 错误，pi1指向一个为初始化的局部变量
delete pi2; // 正确，删除一个null指针是可以的
delete pd; // 正确
delete pd2; // 错误，pd2指向的内存已经释放
```

`delete pd2`错误的原因是因为pd2指向的指针对象就是pd，而pd已经被释放了，所以无法再次释放已经释放的内存对象。

> ⚠️
>
> 在内存分配的时候，如果发现机器内存已经不够了，这个时候new就会出现`bad_alloc`错误。如果想要不报运行时错误，我们可以更成下面的定义语句：
>
> ```c++
> int *p = new (nothrow) int;
> ```
>
> 上述定义如果内存不够了，就会返回一个空指针。所以我们在调用指针对象时，一定要时刻记得判断指针是否为空指针。

在释放内存对象时，这个指针对象会变成一个无效值的**空悬指针（dangling pointer）**，就是指针指向的地址还在，但是值无效了。这样就无法继续使用该指针了，但是如果想要继续使用的话可以选择将要删除的指针赋值为`nullptr`。

> 最佳实践：delete动态内存对象，最好都要显式赋值给nullptr

在实际应用中，尽可能的少用内置指针，转而用智能指针。

```c++
shared_ptr<int> p1 = new int(); // error 只能直接初始化
shared_ptr<int> p2(new int()); // ok

// 也可以使用reset
std::shared_ptr<int> sp;
sp.reset(new int(2048));
```

上述例子我们按照前面给的最佳实践，应该用`make_shared`代替`new`关键字。

一旦使用了智能指针就坚持下去，如果使用了内置指针和智能指针混合，那么就会可能发生意料之外的错误：

```c++
std::shared_ptr<int> p(new int(100)); // 必须强制直接初始化
int *q = p.get();
{
    std::shared_ptr<int> s(q); // 复制
}
int foo = *p;
```

最后的foo变量就会报p指针所指向的对象已经释放的错误。

> ⚠️
>
> 根据《cpp prime 5th》上的源码，如果采用shared_ptr未命名初始化的方式(std::shared_ptr<int>(q))，在调试模式下是不会报错的。

## 智能指针注意事项

智能指针能安全方便的对动态内存分配与释放。在使用智能指针的要遵循以下规则：

- 不使用相同的内置指针初始化（或reset）多个智能指针

- 不能delete get() 返回的指针

- 不使用get()初始化或reset另一个智能指针

- 当使用了get()返回的指针时，一定要记住在最后一个对应的智能指针销毁后，该指针变量就变得无效了

- 当使用智能指针管理的资源不是new分配的内存，我们就要传第二个参数（删除器）。具体用法如下：

  ```c++
  void end_connection(connection *p)
  {
  		disconnect(*p);
  }
  
  void f(destination& d)
  {
  		connection c = connect(&d);
  		shared_ptr<connection> p(&c, end_connection); // 第二个参数就是删除器
  }
  ```

> 在最后一点给智能指针传递删除器，unique_ptr也可以。但是有所区别，为了演示区别，我将上面的版本更改成unique_ptr
>
> ```c++
> void f(destination& d)
> {
> 		connection c = connect(&d);
> 		unique_ptr<connection, dectype(end_connection)*> p(&c, end_connection); // 第二个参数就是删除器
> }
> ```
>
> unique_ptr是通过指明模板类型传递删除器的：unique_ptr<objT, delT> p(new objT, delTFunc)



## 动态数组

动态分配一个数组，内存也是动态分配的

```c++
// 定义数组
int *arry = new int[10];
```

因为也动态内存分配，所以也要手动释放内存

```
// 释放动态数据
delete [] arry; // [] 是必须的
```

**注意，`[]`方括号是必须的。**要切记最佳实践是将智能指针和动态数组结合起来。

```c++
// 智能指针+动态数组
std::unique_ptr<int[]> arrayPtr(new int[10]);
// 自动销毁
arrayPtr.release(); // 调用release方法就会自动用delete [] 销毁指针
// 直接下标访问
auto ele = arrayPtr[0];
```

## allocator

`allocator`类也是用来动态分配内存对象的。那么与`new`有什么区别呢？又有什么优势呢？

`new`是将内存和对象初始化组合分配的，当我们分配固定容量数组的时候，有时候场景无需用到这么多容量的数组。这个时候就是对内存的一种浪费。而`allocator`就可以实现**按需的动态分配**，是可以将内存和对象分别（独立）分配的。**这意味我们可以自主分配一大块内存，只有在真正需要对象的时候才进行初始化操作。**

另外new只能分配提供默认构造函数的对象。

**当申明一个类型是用`allocator`分配的时候，就表示会根据给定的类型来确定要分配的内存大小和对应的位置。**

```c++
std::allocator<std::string> alloc_string;
int n = 100;
auto const p = alloc_string.allocate(n); // 分配n个未初始化的string
// 按需分配(初始化)对象
auto q = p; // q指向最后构造的元素之后的位置
alloc_string.construct(q++, 10, 'a'); // 初始化对象并自增指针位置
alloc_string.construct(q++, "bbb");

std::cout << *p << std::endl;
std::cout << *q << std::endl; // 
```

注意最后一行代码，q由于指针自增，指向的是一个未初始化的地址。虽然程序不会报错，但一定不要这么操作。

接下来是销毁元素操作，调用`allocator.destroy()`就会调用类型对象的析构函数进行释放操作。

```c++
// 释放
while (p != q)
{
    alloc_string.destroy(q--);
}
```

注意此操作只是释放元素对象，但是并没有释放地址空间。释放内存地址空间为

```c++
// 释放内存地址
alloc_string.deallocate(p, n);
```

## 用 shared_ptr 保存文本查询结果

[TextQuery](../src/12-dynamic-allocate-momery/query_word.cpp) 从输入流逐行建立索引。它保留原文，用集合记录每个词出现在哪些行。同一行里的重复词只算一行，输出行号从 1 开始。索引和查询都区分大小写，并在默认 C 区域设置下去除词中的 ASCII 标点。例如，查询 `book` 能匹配 `book!`，查询 `Book` 则只匹配大写开头的词。

[QueryResult](../src/12-dynamic-allocate-momery/query_word.h) 与索引共享原文和命中的行号集。构造索引的文件流可以先关闭，索引本身也可以先离开作用域，查询结果仍能打印对应的原始行。

在仓库根目录编译并运行[回归测试](../tests/text_query_test.cpp)，即可核对重复词、多个命中行、缺词和结果的生命周期。

```sh
g++ -std=c++11 -Wall -Wextra -pedantic CPPPrimer/tests/text_query_test.cpp CPPPrimer/src/12-dynamic-allocate-momery/query_word.cpp -o text_query_test
./text_query_test
```

