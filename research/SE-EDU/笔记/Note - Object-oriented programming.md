# Objects

## What

- **An *object* in OOP has *state* and *behavior*, similar to objects in the real world.**

	一个对象具有状态(数据)和行为(对数据的操作)

- **OOP views the world as *a network of  interacting objects.***

-  **OOP solutions try to create a similar object network inside the computer's memory.**

- E**very object has an *interface* and an *implementation*.**

	每一个对象都有接口和实现. 

	比如自行车:
	
	1. 它拥有的接口是:
	
| Interface(接口) | 期待的结果   |
| ------------- | ------- |
| 脚踏板           | 驱动自行车前进 |
| 车把            | 改变行驶方向  |
| 刹车            | 降低车速或停止 |
| 变速器           | 改变传动比   |

接口暴露在使用者处, 使用者可以使用这些接口.

2. 它的内部实现

| Implementation(内部实现) | 具体作用   |
| -------------------- | ------ |
| 链条                   | 传递动力   |
| 齿轮                   | 改变传动比  |
| 刹车线或液压系统             | 传递制动力  |
| 前叉与转向结构              | 实现转向   |
| 轴承                   | 减少机械摩擦 |

内部通过这些结构提供给使用者实现需求的可能性.

**内部实现方式的变化不一定影响使用方式**, 好处是:
1. 降低使用者对内部实现的依赖.
2. 允许内部实现独立修改和替换.
3. 不同对象可以提供相同的接口, 但采用不同的实现方式.

### Object interact by sending messages.

即通信, 包含:

| Sender(发送者) | Receiver(接受者)                       | Message(消息)              | Response(响应) | State Change(状态变化) |
| ----------- | ----------------------------------- | ------------------------ | ------------ | ------------------ |
| 骑行者         | 自行车                                 | 捏下刹车                     | 产生制动力        | 自行车速度降低            |
| Main()      | Calculater<br>(current total is 50) | add(int i)<br>(int i 23) | 73           | total = total + 23 |

## Objects as abstractions


注重目标数据, 忽视无关数据.

## Encapsulation of objects

封装可以防止非意图行为和无意访问

# Classes

## Basic

### Class-level

- Class-level同级于Instance-level, 主要是在说一个属性或者方法是属于一个具体的实例还是服务于这个类的全局.

### Enumerations/枚举

- 主要就是不可修改和更加稳定, 打错字和非法类型不会通过.

### Associations/关联


对象之间相互交互. 在instance-level 的变量中实现

### Navigability/可导航性

分为单向可导航性和双向可导航性, 单向可导航性即只有一方持有另一方的引用.

### Multiplicity/多重性

在一个关联关系中, 一个对象可以与另一个类的多少个对象建立关联.

不是具体的, 而是范围, 比如既可以连接0个, 也可以连接5个, 那就是 0..5 的multiplicity.

### Dependencies/依赖性
88
特别关注那些不明显的依赖性, 那些相互之间具有引用的是显然有依赖性的.

关联性看的是有没有长期建立了相对持久的结构性联系.

如果将另一个类的对象引用保存为实例字段, 那就是有关联性, 自然有依赖性.

但如果implement需要用到.Add()这种public static方法, 最多算依懒性.

### Composition/组合

意味着:

1. 如果整体被破坏了, 那部分也会被破坏.
2. 不可被循环链接

比如棋盘和棋盘上的旗格, 假如旗盘被销毁了, 旗格也会被销毁.

是普通关联呢?

- 如果教室被删除, 学生也存在.

> **Whether a relationship is a composition can depend on the context.**

**组合不是现实事物天然具有的属性, 而是在建立软件模型时, 根据业务需求确定的关系.**

同样的现实事物, 在不同的软件需求下, 可以建立不同的对象关系.

但在文本分析系统中, 即使原始邮件被删除, 系统依然可能需要标题.

## Aggregation/聚合

就是班级和学生的关系, 学生构成班级, 但是班级解散学生依然可以独立存在, 也可以加入其他班级.

---

# Inheritance/继承

## Overriding/重写 

## Overloading/方法重载

## Interfaces/接口



## Dynamic and static binding/动态与静态绑定

## Polymorphism/多态

发出同一个指令, 不同的对象收到后, 会自动做出各自不同的反应