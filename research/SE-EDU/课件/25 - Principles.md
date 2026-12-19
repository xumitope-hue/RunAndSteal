---
title: "SE-EDU: Principles"
source: "https://se-education.org/se-book/principles/index.html"
book: "Software Engineering for Self-Directed Learners (SE-EDU)"
---

> [!info] Source
> Converted from [SE-EDU: Software Engineering for Self-Directed Learners — Principles](https://se-education.org/se-book/principles/index.html).

# Principles

### Single responsibility principle

> [!abstract] Definition
> **Single responsibility principle (SRP)**: A class should have one, and only one, reason to change. <sub>-- Robert C. Martin</sub>

If a class has only one responsibility, it needs to change only when there is a change to that responsibility.

> [!example] Example
> Consider a `TextUi` class that does parsing of the user commands as well as interacting with the user. That class needs to change when the formatting of the UI changes as well as when the syntax of the user command changes. Hence, such a class does not follow the SRP.

> Gather together the things that change for the same reasons. Separate those things that change for different reasons. <sub>―- *Agile Software Development, Principles, Patterns, and Practices* by Robert C. Martin</sub>

#### Resources

- [An explanation of the SRP](http://www.oodesign.com/single-responsibility-principle.html) from www.oodesign.com
- [Another explanation (more detailed)](http://code.tutsplus.com/tutorials/solid-part-1-the-single-responsibility-principle--net-36074) by Patkos Csaba
- [A book chapter on SRP](https://drive.google.com/file/d/0ByOwmqah_nuGNHEtcU5OekdDMkk/view) written by the father of the principle itself, Robert C Martin

### Open-closed principle

**The Open-Closed Principle aims to make a code entity easy to adapt and reuse without needing to modify the code entity itself.**

> [!abstract] Definition
> **Open-closed principle (OCP)**: A module should be *open* for extension but *closed* for modification. That is, modules should be written so that they can be extended, without requiring them to be modified. <sub>-- proposed by [Bertrand Meyer](https://en.wikipedia.org/wiki/Bertrand_Meyer)</sub>

In object-oriented programming, OCP can be achieved in various ways. This often requires separating the *specification (i.e., interface)* of a module from its *implementation*.

> [!example] Example
> In the design given below, the behavior of the `CommandQueue` class can be altered by adding more concrete `Command` subclasses. For example, by including a `Delete` class alongside `List`, `Sort`, and `Reset`, the `CommandQueue` can now perform delete commands without modifying its code at all. That is, its behavior was extended without having to modify its code. Hence, it is open to extensions, but closed to modification.
>
> ![commandQueue](assets/principles/commandQueue.png)

> [!example] Example
> The behavior of a Java generic class can be altered by passing it a different class as a parameter. In the code below, the `ArrayList` class behaves as a container of `Students` in one instance and as a container of `Admin` objects in the other instance, without having to change its code. That is, the behavior of the `ArrayList` class is extended without modifying its code.
>
> ```java
> ArrayList students = new ArrayList<Student>();
> ArrayList admins = new ArrayList<Admin>();
> ```

#### Exercises

> [!question] Exercise: Meaning of OCP
> Which of these is closest to the meaning of the open-closed principle?
>
> - a. We should be able to change a software module’s behavior without modifying its code.
> - b. A software module should remain open to modification as long as possible.
> - c. A software module should be open to modification and closed to extension.
> - d. Open source software rocks. Closed source software sucks.

> [!success]- Answer
> (a)
>
> Explanation: Please refer the handout for the definition of OCP.

### Liskov substitution principle

> [!abstract] Definition
> **Liskov substitution principle (LSP)**: Derived classes must be substitutable for their base classes. <sub>-- proposed by [Barbara Liskov](https://en.wikipedia.org/wiki/Barbara_Liskov)</sub>

LSP sounds the same as substitutability but it goes beyond substitutability; **LSP implies that a subclass should not be more restrictive than the behavior specified by the superclass.** As you know, Java has language support for substitutability. However, if LSP is not followed, substituting a subclass object for a superclass object can break the functionality of the code.

> [!example] Example
> Suppose the `Payroll` class depends on the `adjustMySalary(int percent)` method of the `Staff` class. Furthermore, the `Staff` class states that the `adjustMySalary` method will work for all positive percent values. Both the `Admin` and `Academic` classes override the `adjustMySalary` method.
>
> ![payroll](assets/principles/payroll_babf93.png)
>
> Now consider the following:
>
> - The `Admin#adjustMySalary` method works for both negative and positive percent values.
> - The `Academic#adjustMySalary` method works for percent values `1..100` only.
>
> In the above scenario,
>
> - The `Admin` class follows LSP because it fulfills `Payroll`’s expectation of `Staff` objects (i.e., it works for all positive values). Substituting `Admin` objects for `Staff` objects will not break the `Payroll` class functionality.
> - The `Academic` class violates LSP because it will not work for percent values over `100` as expected by the `Payroll` class. Substituting `Academic` objects for `Staff` objects can potentially break the `Payroll` class functionality.
>
> > [!note] Another example
> > The `Rectangle#resize()` method can take any integers for `height` and `width`. This contract is violated by the subclass `Square#resize()` because it does not accept a `height` that is different from the `width`.
> >
> > ![rectangleSquare](assets/principles/rectangleSquare.png)
> >
> > ```java
> > class Rectangle {
> >     ...
> >     /** sets the size to the given height and width*/
> >     void resize(int height, int width) {
> >         ...
> >     }
> > }
> >
> >
> > class Square extends Rectangle {
> >
> >     @Override
> >     void resize(int height, int width) {
> >         if (height != width) {
> >             //error
> >        }
> >     }
> > }
> > ```
> >
> > Now consider the following method that is written to work with the `Rectangle` class.
> >
> > ```java
> > void makeSameSize(Rectangle original, Rectangle toResize) {
> >     toResize.resize(original.getHeight(), original.getWidth());
> > }
> > ```
> >
> > This code will fail if it is called as `makeSameSize(new Rectangle(12, 8), new Square(4, 4))`. That is, the `Square` class is not substitutable for the `Rectangle` class.

#### Exercises

> [!question] Exercise: Is this LSP?
> If a subclass imposes more restrictive conditions than its parent class, it violates Liskov Substitution Principle.
>
> - True
> - False

> [!success]- Answer
> True.
>
> Explanation: If the subclass is more restrictive than the parent class, code that worked with the parent class may not work with the child class. Hence, the substitutability does not exist and LSP is violated.

### Interface segregation principle

> [!abstract] Definition
> **Interface segregation principle (ISP)**: No client should be forced to depend on methods it does not use.

> [!example] Example
> The `Payroll` class should not depend on the `AdminStaff` class because it does not use the `arrangeMeeting()` method. Instead, it should depend on the `SalariedStaff` interface.
>
> ```java
> public class Payroll {
>     // violates ISP
>     private void adjustSalaries(AdminStaff adminStaff) {
>         // ...
>     }
>
> }
> ```
>
> ```java
> public class Payroll {
>     // does not violate ISP
>     private void adjustSalaries(SalariedStaff staff) {
>         // ...
>     }
> }
> ```
>
> ![payroll](assets/principles/payroll.png)

### Dependency inversion principle

> [!abstract] Definition
> **Dependency inversion principle (DIP)**:
>
> 1. High-level modules should not depend on low-level modules. Both should depend on abstractions.
> 2. Abstractions should not depend on details. Details should depend on abstractions.

> [!example] Example
> ![payrollEmployee](assets/principles/payrollEmployee.png)
>
> In design (a), the higher level class `Payroll` depends on the lower level class `Employee`, which is a violation of DIP. In design (b), both `Payroll` and `Employee` depend on the `Payee` interface (note that inheritance is a dependency).
>
> Design (b) is more flexible (and less coupled) because now the `Payroll` class need not change when the `Employee` class changes.

#### Exercises

> [!question] Exercise: Which of these statements is true about the Dependency Inversion Principle?
> Which of these statements is true about the Dependency Inversion Principle?
>
> - [ ] a. It can complicate the design/implementation by introducing extra abstractions, but it has some benefits.
> - [ ] b. It is often used during testing to replace dependencies with mocks.
> - [ ] c. It reduces dependencies in a design.
> - [ ] d. It advocates making higher level classes depend on lower level classes.

> [!success]- Answer
> a
>
> Explanation: Replacing dependencies with mocks is Dependency Injection, not DIP. DIP does not reduce dependencies, rather, it changes the direction of dependencies. Yes, it can introduce extra abstractions but often the benefit can outweigh the extra complications.

### SOLID principles

The five OOP principles given below are known as *SOLID Principles* (an acronym made up of the first letter of each principle):

> [!note] **S**ingle Responsibility Principle (SRP)
> **Principles →**
>
> ### Single responsibility principle
>
> > [!abstract] Definition
> > **Single responsibility principle (SRP)**: A class should have one, and only one, reason to change. <sub>-- Robert C. Martin</sub>
>
> If a class has only one responsibility, it needs to change only when there is a change to that responsibility.
>
> > [!example] Example
> > Consider a `TextUi` class that does parsing of the user commands as well as interacting with the user. That class needs to change when the formatting of the UI changes as well as when the syntax of the user command changes. Hence, such a class does not follow the SRP.
>
> > Gather together the things that change for the same reasons. Separate those things that change for different reasons. <sub>―- *Agile Software Development, Principles, Patterns, and Practices* by Robert C. Martin</sub>
>
> #### Resources
>
> - [An explanation of the SRP](http://www.oodesign.com/single-responsibility-principle.html) from www.oodesign.com
> - [Another explanation (more detailed)](http://code.tutsplus.com/tutorials/solid-part-1-the-single-responsibility-principle--net-36074) by Patkos Csaba
> - [A book chapter on SRP](https://drive.google.com/file/d/0ByOwmqah_nuGNHEtcU5OekdDMkk/view) written by the father of the principle itself, Robert C Martin

> [!note] **O**pen-Closed Principle (OCP)
> **Principles →**
>
> ### Open-closed principle
>
> **The Open-Closed Principle aims to make a code entity easy to adapt and reuse without needing to modify the code entity itself.**
>
> > [!abstract] Definition
> > **Open-closed principle (OCP)**: A module should be *open* for extension but *closed* for modification. That is, modules should be written so that they can be extended, without requiring them to be modified. <sub>-- proposed by [Bertrand Meyer](https://en.wikipedia.org/wiki/Bertrand_Meyer)</sub>
>
> In object-oriented programming, OCP can be achieved in various ways. This often requires separating the *specification (i.e., interface)* of a module from its *implementation*.
>
> > [!example] Example
> > In the design given below, the behavior of the `CommandQueue` class can be altered by adding more concrete `Command` subclasses. For example, by including a `Delete` class alongside `List`, `Sort`, and `Reset`, the `CommandQueue` can now perform delete commands without modifying its code at all. That is, its behavior was extended without having to modify its code. Hence, it is open to extensions, but closed to modification.
> >
> > ![commandQueue](assets/principles/commandQueue.png)
>
> > [!example] Example
> > The behavior of a Java generic class can be altered by passing it a different class as a parameter. In the code below, the `ArrayList` class behaves as a container of `Students` in one instance and as a container of `Admin` objects in the other instance, without having to change its code. That is, the behavior of the `ArrayList` class is extended without modifying its code.
> >
> > ```java
> > ArrayList students = new ArrayList<Student>();
> > ArrayList admins = new ArrayList<Admin>();
> > ```
>
> #### Exercises
>
> > [!question] Exercise: Meaning of OCP
> > Which of these is closest to the meaning of the open-closed principle?
> >
> > - a. We should be able to change a software module’s behavior without modifying its code.
> > - b. A software module should remain open to modification as long as possible.
> > - c. A software module should be open to modification and closed to extension.
> > - d. Open source software rocks. Closed source software sucks.
>
> > [!success]- Answer
> > (a)
> >
> > Explanation: Please refer the handout for the definition of OCP.

> [!note] **L**iskov Substitution Principle (LSP)
> **Principles →**
>
> ### Liskov substitution principle
>
> > [!abstract] Definition
> > **Liskov substitution principle (LSP)**: Derived classes must be substitutable for their base classes. <sub>-- proposed by [Barbara Liskov](https://en.wikipedia.org/wiki/Barbara_Liskov)</sub>
>
> LSP sounds the same as substitutability but it goes beyond substitutability; **LSP implies that a subclass should not be more restrictive than the behavior specified by the superclass.** As you know, Java has language support for substitutability. However, if LSP is not followed, substituting a subclass object for a superclass object can break the functionality of the code.
>
> > [!example] Example
> > Suppose the `Payroll` class depends on the `adjustMySalary(int percent)` method of the `Staff` class. Furthermore, the `Staff` class states that the `adjustMySalary` method will work for all positive percent values. Both the `Admin` and `Academic` classes override the `adjustMySalary` method.
> >
> > ![payroll](assets/principles/payroll_babf93.png)
> >
> > Now consider the following:
> >
> > - The `Admin#adjustMySalary` method works for both negative and positive percent values.
> > - The `Academic#adjustMySalary` method works for percent values `1..100` only.
> >
> > In the above scenario,
> >
> > - The `Admin` class follows LSP because it fulfills `Payroll`’s expectation of `Staff` objects (i.e., it works for all positive values). Substituting `Admin` objects for `Staff` objects will not break the `Payroll` class functionality.
> > - The `Academic` class violates LSP because it will not work for percent values over `100` as expected by the `Payroll` class. Substituting `Academic` objects for `Staff` objects can potentially break the `Payroll` class functionality.
> >
> > > [!note] Another example
> > > The `Rectangle#resize()` method can take any integers for `height` and `width`. This contract is violated by the subclass `Square#resize()` because it does not accept a `height` that is different from the `width`.
> > >
> > > ![rectangleSquare](assets/principles/rectangleSquare.png)
> > >
> > > ```java
> > > class Rectangle {
> > >     ...
> > >     /** sets the size to the given height and width*/
> > >     void resize(int height, int width) {
> > >         ...
> > >     }
> > > }
> > >
> > >
> > > class Square extends Rectangle {
> > >
> > >     @Override
> > >     void resize(int height, int width) {
> > >         if (height != width) {
> > >             //error
> > >        }
> > >     }
> > > }
> > > ```
> > >
> > > Now consider the following method that is written to work with the `Rectangle` class.
> > >
> > > ```java
> > > void makeSameSize(Rectangle original, Rectangle toResize) {
> > >     toResize.resize(original.getHeight(), original.getWidth());
> > > }
> > > ```
> > >
> > > This code will fail if it is called as `makeSameSize(new Rectangle(12, 8), new Square(4, 4))`. That is, the `Square` class is not substitutable for the `Rectangle` class.
>
> #### Exercises
>
> > [!question] Exercise: Is this LSP?
> > If a subclass imposes more restrictive conditions than its parent class, it violates Liskov Substitution Principle.
> >
> > - True
> > - False
>
> > [!success]- Answer
> > True.
> >
> > Explanation: If the subclass is more restrictive than the parent class, code that worked with the parent class may not work with the child class. Hence, the substitutability does not exist and LSP is violated.

> [!note] **I**nterface Segregation Principle (ISP)
> **Principles →**
>
> ### Interface segregation principle
>
> > [!abstract] Definition
> > **Interface segregation principle (ISP)**: No client should be forced to depend on methods it does not use.
>
> > [!example] Example
> > The `Payroll` class should not depend on the `AdminStaff` class because it does not use the `arrangeMeeting()` method. Instead, it should depend on the `SalariedStaff` interface.
> >
> > ```java
> > public class Payroll {
> >     // violates ISP
> >     private void adjustSalaries(AdminStaff adminStaff) {
> >         // ...
> >     }
> >
> > }
> > ```
> >
> > ```java
> > public class Payroll {
> >     // does not violate ISP
> >     private void adjustSalaries(SalariedStaff staff) {
> >         // ...
> >     }
> > }
> > ```
> >
> > ![payroll](assets/principles/payroll.png)

> [!note] **D**ependency Inversion Principle (DIP)
> **Principles →**
>
> ### Dependency inversion principle
>
> > [!abstract] Definition
> > **Dependency inversion principle (DIP)**:
> >
> > 1. High-level modules should not depend on low-level modules. Both should depend on abstractions.
> > 2. Abstractions should not depend on details. Details should depend on abstractions.
>
> > [!example] Example
> > ![payrollEmployee](assets/principles/payrollEmployee.png)
> >
> > In design (a), the higher level class `Payroll` depends on the lower level class `Employee`, which is a violation of DIP. In design (b), both `Payroll` and `Employee` depend on the `Payee` interface (note that inheritance is a dependency).
> >
> > Design (b) is more flexible (and less coupled) because now the `Payroll` class need not change when the `Employee` class changes.
>
> #### Exercises
>
> > [!question] Exercise: Which of these statements is true about the Dependency Inversion Principle?
> > Which of these statements is true about the Dependency Inversion Principle?
> >
> > - [ ] a. It can complicate the design/implementation by introducing extra abstractions, but it has some benefits.
> > - [ ] b. It is often used during testing to replace dependencies with mocks.
> > - [ ] c. It reduces dependencies in a design.
> > - [ ] d. It advocates making higher level classes depend on lower level classes.
>
> > [!success]- Answer
> > a
> >
> > Explanation: Replacing dependencies with mocks is Dependency Injection, not DIP. DIP does not reduce dependencies, rather, it changes the direction of dependencies. Yes, it can introduce extra abstractions but often the benefit can outweigh the extra complications.

### Separation of concerns principle

> [!abstract] Definition
> **Separation of concerns principle (SoC)**: To achieve better modularity, separate the code into distinct sections, such that each section addresses a separate *concern*. -- Proposed by [Edsger W. Dijkstra](https://en.wikipedia.org/wiki/Edsger_W._Dijkstra)

A *concern* in this context is a set of information that affects the code of a computer program.

> [!example] Example
> Examples for *concerns*:
>
> - A specific feature, such as the code related to the `add employee` feature
> - A specific aspect, such as the code related to `persistence` or `security`
> - A specific entity, such as the code related to the `Employee` entity

**Applying SoC *(Separation of Concerns)* reduces functional overlaps among code sections and also limits the ripple effect when changes are introduced to a specific part of the system.**

> [!example] Example
> If the code related to *persistence* is separated from the code related to *security*, a change to how the data are persisted will not need changes to how the security is implemented.

**This principle can be applied at the class level, as well as at higher levels.**

> [!example] Example
> The n-tier architecture utilizes this principle. Each layer in the architecture has a well-defined functionality that has no functional overlap with each other.

**This principle should lead to higher cohesion and lower coupling.**

#### Exercises

> [!question] Exercise: Correct statements about SoC
> “Only the GUI class should interact with the user. The GUI class should only concern itself with user interactions”. This statement follows from,
>
> - [ ] a. A software design should promote separation of concerns in a design.
> - [ ] b. A software design should increase cohesion of its components.
> - [ ] c. A software design should follow single responsibility principle.

> [!success]- Answer
> (a)(b)(c)
>
> Explanation: By making ‘user interaction’ the GUI class’s sole responsibility, we increase its cohesion. This is also in line with the separation of concerns (i.e., we separated the concern of user interaction) and the single responsibility principle (the GUI class has only one responsibility).

### Law of Demeter

> [!abstract] Definition
> **Law of Demeter (LoD)**:
>
> - An object should have limited knowledge of another object.
> - An object should only interact with objects that are closely related to it.
>
> Also known as
>
> - Don’t talk to strangers.
> - Principle of least knowledge

More concretely, a method `m` of an object `O` should invoke only the methods of the following kinds of objects:

- The object `O` itself
- Objects passed as parameters of `m`
- Objects created/instantiated in `m` (directly or indirectly)
- Objects from the direct association of `O` *(i.e., objects that are held by instance variables of `O`)*

> [!example] Example
> The following code fragment violates LoD due to the following reason: while `b` is a ‘friend’ of `foo` (because it receives it as a parameter), `g` is a ‘friend of a friend’ (which should be considered a ‘stranger’), and `g.doSomething()` is analogous to ‘talking to a stranger’.
>
> ```java
> void foo(Bar b) {
>     Goo g = b.getGoo();
>     g.doSomething();
> }
> ```

**LoD aims to prevent objects from navigating the internal structures of other objects.**

> [!example] Example
> An analogy for LoD can be drawn from Facebook. If Facebook followed LoD, you would not be allowed to see posts of friends of friends, unless they are your friends as well. If Jake is your friend and Adam is Jake’s friend, you should not be allowed to see Adam’s posts unless Adam is a friend of yours as well.

#### Exercises

> [!question] Exercise: Examples for LoD
> Explain the Law of Demeter using code examples. You are to make up your own code examples. Take Minesweeper as the basis for your code examples.

> [!success]- Answer
> Let us take the `Logic` class as an example. Assume that it has the following operation.
>
> `setMinefield(Minefield mf): void`
>
> Consider the following that can happen inside this operation:
>
> - `mf.init();`: this does not violate LoD since LoD allows calling operations of parameters received.
> - `mf.getCell(1, 3).clear();`: this violates LoD because `Logic` is handling `Cell` objects deep inside `Minefield`. Instead, it should be `mf.clearCellAt(1, 3);`.
> - `timer.start();`: this does not violate LoD because `timer` appears to be an internal component (i.e., a variable) of `Logic` itself.
> - `Cell c = new Cell();` `c.init();`: this does not violate LoD because `c` was created inside the operation.

> [!question] Exercise: LoD violation?
> This violates the Law of Demeter.
>
> ```java
> void foo(Bar b) {
>     Goo g = new Goo();
>     g.doSomething();
> }
> ```
>
> - True
> - False

> [!success]- Answer
> False
>
> Explanation: The line `g.doSomething()` does not violate LoD because it is OK to invoke methods of objects created within a method.

> [!question] Exercise: Odd one out
> Pick the odd one out.
>
> - [ ] a. Law of Demeter.
> - [ ] b. Don’t add people to a late project.
> - [ ] c. Don’t talk to strangers.
> - [ ] d. Principle of least knowledge.
> - [ ] e. Coupling.

> [!success]- Answer
> (b)
>
> Explanation: Law of Demeter, which aims to reduce coupling, is also known as ‘Don’t talk to strangers’ and ‘Principle of least knowledge’.

### YAGNI principle

> [!abstract] Definition
> **YAGNI (You Aren't Gonna Need It!) Principle**: Do not add code simply because ‘you might need it in the future’.

The principle says that some capability you presume your software needs in the future should not be built now because chances are "you aren't gonna need it". The rationale is that you do not have perfect information about the future and therefore some of the extra work you do to fulfill a potential future need might go to waste when some of your predictions fail to materialize.

#### Resources

- [**Yagni**](https://martinfowler.com/bliki/Yagni.html) -- A detailed article explaining YAGNI, written by Martin Fowler.

### DRY principle

> [!abstract] Definition
> **DRY (Don't Repeat Yourself) principle**: Every piece of knowledge must have a single, unambiguous, authoritative representation within a system. <sub>-- *The Pragmatic Programmer*, by Andy Hunt and Dave Thomas</sub>

This principle guards against the duplication of information.

> [!example] Example
> A functionality being implemented twice is a violation of the DRY principle even if the two implementations are different.
>
> The value of a system-wide timeout being defined in multiple places is a violation of DRY.

### Brooks' law

> [!abstract] Definition
> **Brooks' law**: Adding people to a late project will make it later. -- Fred Brooks (author of *The Mythical Man-Month*)

Explanation: The additional communication overhead will outweigh the benefit of adding extra manpower, especially if done near a deadline.

#### Exercises

> [!question] Exercise: Brook’s Law vs school project
> Does the Brook’s Law apply to a school project? Justify.

> [!success]- Answer
> Yes. Adding a new student to a project team can result in a slow-down of the project for a short period. This is because the new member needs time to learn the project and existing members will have to spend time helping the new member get up to speed. If the project is already behind schedule and near a deadline, this could delay the delivery even further.

> [!question] Exercise: Which one is related to Brook's law?
> Which one of these (all attributed to Fred Brooks, the author of the famous SE book *The Mythical Man-Month*), is called the Brook’s law?
>
> - [ ] a. All programmers are optimists.
> - [ ] b. Good judgement comes from experience, and experience comes from bad judgement.
> - [ ] c. The bearing of a child takes nine months, no matter how many women are assigned.
> - [ ] d. Adding more manpower to an already late project makes it even later.

> [!success]- Answer
> (d)

### Review

#### Exercises

> [!question] Exercise: Pick the odd one out
> #### Prerequisites
>
> > [!note]- Principles: Separation of Concerns Principle
> > **Principles →**
> >
> > ### Separation of concerns principle
> >
> > > [!abstract] Definition
> > > **Separation of concerns principle (SoC)**: To achieve better modularity, separate the code into distinct sections, such that each section addresses a separate *concern*. -- Proposed by [Edsger W. Dijkstra](https://en.wikipedia.org/wiki/Edsger_W._Dijkstra)
> >
> > A *concern* in this context is a set of information that affects the code of a computer program.
> >
> > > [!example] Example
> > > Examples for *concerns*:
> > >
> > > - A specific feature, such as the code related to the `add employee` feature
> > > - A specific aspect, such as the code related to `persistence` or `security`
> > > - A specific entity, such as the code related to the `Employee` entity
> >
> > **Applying SoC *(Separation of Concerns)* reduces functional overlaps among code sections and also limits the ripple effect when changes are introduced to a specific part of the system.**
> >
> > > [!example] Example
> > > If the code related to *persistence* is separated from the code related to *security*, a change to how the data are persisted will not need changes to how the security is implemented.
> >
> > **This principle can be applied at the class level, as well as at higher levels.**
> >
> > > [!example] Example
> > > The n-tier architecture utilizes this principle. Each layer in the architecture has a well-defined functionality that has no functional overlap with each other.
> >
> > **This principle should lead to higher cohesion and lower coupling.**
> >
> > #### Exercises
> >
> > > [!question] Exercise: Correct statements about SoC
> > > “Only the GUI class should interact with the user. The GUI class should only concern itself with user interactions”. This statement follows from,
> > >
> > > - [ ] a. A software design should promote separation of concerns in a design.
> > > - [ ] b. A software design should increase cohesion of its components.
> > > - [ ] c. A software design should follow single responsibility principle.
> >
> > > [!success]- Answer
> > > (a)(b)(c)
> > >
> > > Explanation: By making ‘user interaction’ the GUI class’s sole responsibility, we increase its cohesion. This is also in line with the separation of concerns (i.e., we separated the concern of user interaction) and the single responsibility principle (the GUI class has only one responsibility).
>
> > [!note]- Principles: SOLID Principles
> > **Principles →**
> >
> > ### SOLID principles
> >
> > The five OOP principles given below are known as *SOLID Principles* (an acronym made up of the first letter of each principle):
> >
> > > [!note] **S**ingle Responsibility Principle (SRP)
> > > **Principles →**
> > >
> > > ### Single responsibility principle
> > >
> > > > [!abstract] Definition
> > > > **Single responsibility principle (SRP)**: A class should have one, and only one, reason to change. <sub>-- Robert C. Martin</sub>
> > >
> > > If a class has only one responsibility, it needs to change only when there is a change to that responsibility.
> > >
> > > > [!example] Example
> > > > Consider a `TextUi` class that does parsing of the user commands as well as interacting with the user. That class needs to change when the formatting of the UI changes as well as when the syntax of the user command changes. Hence, such a class does not follow the SRP.
> > >
> > > > Gather together the things that change for the same reasons. Separate those things that change for different reasons. <sub>―- *Agile Software Development, Principles, Patterns, and Practices* by Robert C. Martin</sub>
> > >
> > > #### Resources
> > >
> > > - [An explanation of the SRP](http://www.oodesign.com/single-responsibility-principle.html) from www.oodesign.com
> > > - [Another explanation (more detailed)](http://code.tutsplus.com/tutorials/solid-part-1-the-single-responsibility-principle--net-36074) by Patkos Csaba
> > > - [A book chapter on SRP](https://drive.google.com/file/d/0ByOwmqah_nuGNHEtcU5OekdDMkk/view) written by the father of the principle itself, Robert C Martin
> >
> > > [!note] **O**pen-Closed Principle (OCP)
> > > **Principles →**
> > >
> > > ### Open-closed principle
> > >
> > > **The Open-Closed Principle aims to make a code entity easy to adapt and reuse without needing to modify the code entity itself.**
> > >
> > > > [!abstract] Definition
> > > > **Open-closed principle (OCP)**: A module should be *open* for extension but *closed* for modification. That is, modules should be written so that they can be extended, without requiring them to be modified. <sub>-- proposed by [Bertrand Meyer](https://en.wikipedia.org/wiki/Bertrand_Meyer)</sub>
> > >
> > > In object-oriented programming, OCP can be achieved in various ways. This often requires separating the *specification (i.e., interface)* of a module from its *implementation*.
> > >
> > > > [!example] Example
> > > > In the design given below, the behavior of the `CommandQueue` class can be altered by adding more concrete `Command` subclasses. For example, by including a `Delete` class alongside `List`, `Sort`, and `Reset`, the `CommandQueue` can now perform delete commands without modifying its code at all. That is, its behavior was extended without having to modify its code. Hence, it is open to extensions, but closed to modification.
> > > >
> > > > ![commandQueue](assets/principles/commandQueue.png)
> > >
> > > > [!example] Example
> > > > The behavior of a Java generic class can be altered by passing it a different class as a parameter. In the code below, the `ArrayList` class behaves as a container of `Students` in one instance and as a container of `Admin` objects in the other instance, without having to change its code. That is, the behavior of the `ArrayList` class is extended without modifying its code.
> > > >
> > > > ```java
> > > > ArrayList students = new ArrayList<Student>();
> > > > ArrayList admins = new ArrayList<Admin>();
> > > > ```
> > >
> > > #### Exercises
> > >
> > > > [!question] Exercise: Meaning of OCP
> > > > Which of these is closest to the meaning of the open-closed principle?
> > > >
> > > > - a. We should be able to change a software module’s behavior without modifying its code.
> > > > - b. A software module should remain open to modification as long as possible.
> > > > - c. A software module should be open to modification and closed to extension.
> > > > - d. Open source software rocks. Closed source software sucks.
> > >
> > > > [!success]- Answer
> > > > (a)
> > > >
> > > > Explanation: Please refer the handout for the definition of OCP.
> >
> > > [!note] **L**iskov Substitution Principle (LSP)
> > > **Principles →**
> > >
> > > ### Liskov substitution principle
> > >
> > > > [!abstract] Definition
> > > > **Liskov substitution principle (LSP)**: Derived classes must be substitutable for their base classes. <sub>-- proposed by [Barbara Liskov](https://en.wikipedia.org/wiki/Barbara_Liskov)</sub>
> > >
> > > LSP sounds the same as substitutability but it goes beyond substitutability; **LSP implies that a subclass should not be more restrictive than the behavior specified by the superclass.** As you know, Java has language support for substitutability. However, if LSP is not followed, substituting a subclass object for a superclass object can break the functionality of the code.
> > >
> > > > [!example] Example
> > > > Suppose the `Payroll` class depends on the `adjustMySalary(int percent)` method of the `Staff` class. Furthermore, the `Staff` class states that the `adjustMySalary` method will work for all positive percent values. Both the `Admin` and `Academic` classes override the `adjustMySalary` method.
> > > >
> > > > ![payroll](assets/principles/payroll_babf93.png)
> > > >
> > > > Now consider the following:
> > > >
> > > > - The `Admin#adjustMySalary` method works for both negative and positive percent values.
> > > > - The `Academic#adjustMySalary` method works for percent values `1..100` only.
> > > >
> > > > In the above scenario,
> > > >
> > > > - The `Admin` class follows LSP because it fulfills `Payroll`’s expectation of `Staff` objects (i.e., it works for all positive values). Substituting `Admin` objects for `Staff` objects will not break the `Payroll` class functionality.
> > > > - The `Academic` class violates LSP because it will not work for percent values over `100` as expected by the `Payroll` class. Substituting `Academic` objects for `Staff` objects can potentially break the `Payroll` class functionality.
> > > >
> > > > > [!note] Another example
> > > > > The `Rectangle#resize()` method can take any integers for `height` and `width`. This contract is violated by the subclass `Square#resize()` because it does not accept a `height` that is different from the `width`.
> > > > >
> > > > > ![rectangleSquare](assets/principles/rectangleSquare.png)
> > > > >
> > > > > ```java
> > > > > class Rectangle {
> > > > >     ...
> > > > >     /** sets the size to the given height and width*/
> > > > >     void resize(int height, int width) {
> > > > >         ...
> > > > >     }
> > > > > }
> > > > >
> > > > >
> > > > > class Square extends Rectangle {
> > > > >
> > > > >     @Override
> > > > >     void resize(int height, int width) {
> > > > >         if (height != width) {
> > > > >             //error
> > > > >        }
> > > > >     }
> > > > > }
> > > > > ```
> > > > >
> > > > > Now consider the following method that is written to work with the `Rectangle` class.
> > > > >
> > > > > ```java
> > > > > void makeSameSize(Rectangle original, Rectangle toResize) {
> > > > >     toResize.resize(original.getHeight(), original.getWidth());
> > > > > }
> > > > > ```
> > > > >
> > > > > This code will fail if it is called as `makeSameSize(new Rectangle(12, 8), new Square(4, 4))`. That is, the `Square` class is not substitutable for the `Rectangle` class.
> > >
> > > #### Exercises
> > >
> > > > [!question] Exercise: Is this LSP?
> > > > If a subclass imposes more restrictive conditions than its parent class, it violates Liskov Substitution Principle.
> > > >
> > > > - True
> > > > - False
> > >
> > > > [!success]- Answer
> > > > True.
> > > >
> > > > Explanation: If the subclass is more restrictive than the parent class, code that worked with the parent class may not work with the child class. Hence, the substitutability does not exist and LSP is violated.
> >
> > > [!note] **I**nterface Segregation Principle (ISP)
> > > **Principles →**
> > >
> > > ### Interface segregation principle
> > >
> > > > [!abstract] Definition
> > > > **Interface segregation principle (ISP)**: No client should be forced to depend on methods it does not use.
> > >
> > > > [!example] Example
> > > > The `Payroll` class should not depend on the `AdminStaff` class because it does not use the `arrangeMeeting()` method. Instead, it should depend on the `SalariedStaff` interface.
> > > >
> > > > ```java
> > > > public class Payroll {
> > > >     // violates ISP
> > > >     private void adjustSalaries(AdminStaff adminStaff) {
> > > >         // ...
> > > >     }
> > > >
> > > > }
> > > > ```
> > > >
> > > > ```java
> > > > public class Payroll {
> > > >     // does not violate ISP
> > > >     private void adjustSalaries(SalariedStaff staff) {
> > > >         // ...
> > > >     }
> > > > }
> > > > ```
> > > >
> > > > ![payroll](assets/principles/payroll.png)
> >
> > > [!note] **D**ependency Inversion Principle (DIP)
> > > **Principles →**
> > >
> > > ### Dependency inversion principle
> > >
> > > > [!abstract] Definition
> > > > **Dependency inversion principle (DIP)**:
> > > >
> > > > 1. High-level modules should not depend on low-level modules. Both should depend on abstractions.
> > > > 2. Abstractions should not depend on details. Details should depend on abstractions.
> > >
> > > > [!example] Example
> > > > ![payrollEmployee](assets/principles/payrollEmployee.png)
> > > >
> > > > In design (a), the higher level class `Payroll` depends on the lower level class `Employee`, which is a violation of DIP. In design (b), both `Payroll` and `Employee` depend on the `Payee` interface (note that inheritance is a dependency).
> > > >
> > > > Design (b) is more flexible (and less coupled) because now the `Payroll` class need not change when the `Employee` class changes.
> > >
> > > #### Exercises
> > >
> > > > [!question] Exercise: Which of these statements is true about the Dependency Inversion Principle?
> > > > Which of these statements is true about the Dependency Inversion Principle?
> > > >
> > > > - [ ] a. It can complicate the design/implementation by introducing extra abstractions, but it has some benefits.
> > > > - [ ] b. It is often used during testing to replace dependencies with mocks.
> > > > - [ ] c. It reduces dependencies in a design.
> > > > - [ ] d. It advocates making higher level classes depend on lower level classes.
> > >
> > > > [!success]- Answer
> > > > a
> > > >
> > > > Explanation: Replacing dependencies with mocks is Dependency Injection, not DIP. DIP does not reduce dependencies, rather, it changes the direction of dependencies. Yes, it can introduce extra abstractions but often the benefit can outweigh the extra complications.
>
> Pick the odd one out.
>
> - a. Separation of Concerns Principle.
> - b. Open Closed Principle.
> - c. Liskov Substitution Principle.
> - d. Interface Segregation Principle.
> - e. Dependency Inversion Principle.

> [!success]- Answer
> a
>
> Explanation: These five principles make up the SOLID principles, but only if SCP is replaced by SRP.
