---
title: "SE-EDU: Reuse"
source: "https://se-education.org/se-book/reuse/index.html"
book: "Software Engineering for Self-Directed Learners (SE-EDU)"
---

> [!info] Source
> Converted from [SE-EDU: Software Engineering for Self-Directed Learners — Reuse](https://se-education.org/se-book/reuse/index.html).

# Reuse

---

## Introduction

### What

Reuse is a major theme in software engineering practices. **By reusing tried-and-tested components, the robustness of a new software system can be enhanced while reducing the manpower and time requirement.** Reusable components come in many forms; it can be reusing a piece of code, a subsystem, or a whole software.

### When

While you may be tempted to use many libraries/frameworks/platforms that seem to crop up on a regular basis and promise to bring great benefits, note that **there are costs associated with reuse**. Here are some:

- The reused code **may be an overkill** (think *using a sledgehammer to crack a nut*), increasing the size of, and/or degrading the performance of, your software.
- The reused software **may not be mature/stable enough** to be used in an important product. That means the software can change drastically and rapidly, possibly in ways that break your software.
- Non-mature software has the **risk of dying off** as fast as they emerged, leaving you with a dependency that is no longer maintained.
- The license of the reused software (or its dependencies) **restrict how you can use/develop your software**.
- The reused software **might have bugs, missing features, or security vulnerabilities** that are important to your product, but not so important to the maintainers of that software, which means those flaws will not get fixed as fast as you need them to.
- **Malicious code can sneak into your product** via compromised dependencies.

#### Exercises

> [!question] Exercise: Using a cool UI framework
> One of your teammates is proposing to use a recently-released “cool” UI framework for your class project. List the pros and cons of this idea.

> [!success]- Answer
> Pros
>
> - The potential to create a much better product by reusing the framework.
> - Learning a new framework is good for future job prospects.
>
> Cons
>
> - Learning curve may be steep.
> - May not be stable (as it was recently released).
> - May not allow you to do exactly what you want. While frameworks allow customization, such customization can be limited.
> - Performance penalties.
> - Might interfere with the learning objectives of the course.
>
> Note that having more cons does not mean you should not use this framework. Further investigation is required before you can make a final decision.

---

## APIs

### What

**An *Application Programming Interface (API)* specifies the interface through which other programs can interact with a software component.** It is a contract between the component and its clients.

> [!example] Example
> A class has an API (e.g., [API of the Java `String` class](https://docs.oracle.com/javase/9/docs/api/java/lang/String.html), [API of the Python `str` class](https://docs.python.org/3/library/stdtypes.html#text-sequence-type-str)) which is a collection of public methods that you can invoke to make use of the class.
>
> The [GitHub API](https://developer.github.com/v3/) is a collection of web request formats that the GitHub server accepts and their corresponding responses. You can write a program that interacts with GitHub through that API.

When developing large systems, if you define the API of each component early, the development team can develop the components in parallel because the future behavior of the other components are now more predictable.

#### Exercises

> [!question] Exercise: Statements about APIs
> Choose the correct statements.
>
> - [ ] a. A software component can have an API.
> - [ ] b. Any method of a class is part of its API.
> - [ ] c. Private methods of a class are not part of its API.
> - [ ] d. The API forms the contract between the component developer and the component user.
> - [ ] e. Sequence diagrams can be used to show how components interact with each other via APIs.

> [!success]- Answer
> (a) (c) (d) (e)
>
> Explanation: (b) is incorrect because private methods cannot be a part of the API.

> [!question] Exercise: True or False?
> Defining component APIs early is useful for developing components in parallel.
>
> - True
> - False

> [!success]- Answer
> True
>
> Explanation: Yes, once you know the precise behavior expected of each component, you can start developing them in parallel.

### Designing APIs

An API should be well-designed (i.e., should cater for the needs of its users) and well-documented.

When you write software consisting of multiple components, you need to define the API of each component.

One approach is to let the API emerge and evolve over time as you write code.

Another approach is to define the API up-front. Doing so allows us to develop the components in parallel.

You can use UML *sequence diagrams* to analyze the required interactions between components in order to discover the required API. Given below is an example.

> [!example] Example
> ![textLogic](assets/reuse/textLogic.png)
>
> As you analyze the interactions between components using sequence diagrams, you discover the API of those components. For example, the diagram above tells us that the MSLogic component API should have the methods:
>
> - `new()`
> - `getWidth:int`
> - `getHeight():int`
> - `getRemainingMineCount():int`
>
> More details can be included to increase the precision of the method definitions before coding. Such precision is important to avoid misunderstandings between the developer of the class and developers of other classes that interact with the class.
>
> - **Operation**: *newGame(): void*
> - **Description**: Generates a new *WxH* minefield with *M* mines. Any existing minefield will be overwritten.
> - **Preconditions**: None
> - **Postconditions**: A new minefield is created. Game state is READY.
>
> Preconditions are the conditions that must be true before calling this operation. Postconditions describe the system after the operation is complete. Note that postconditions do not say what happens during the operation. Here is another example:
>
> - **Operation**: *clearCellAt(int x, int y): void*
> - **Description**: Records the cell at x, y as cleared.
> - **Parameters**: x, y coordinates of the cell
> - **Preconditions**: game state is READY or IN_PLAY. x and y are in 0..(H-1) and 0..(W-1), respectively.
> - **Postconditions**: Cell at x, y changes state to ZERO, ONE, TWO, THREE, …, EIGHT, or INCORRECTLY_CLEARED. Game state changes to IN_PLAY, WON or LOST as appropriate.

---

## Libraries

### What

A library is a collection of modular code that is general and can be used by other programs.

> [!example] Example
> **Java**
>
> Java classes you get with the JDK (such as `String`, `ArrayList`, `HashMap`, etc.) are library classes that are provided in the default Java distribution.
>
> [Natty](https://github.com/joestelmach/natty) is a Java library that can be used for parsing strings that represent dates e.g., `The 31st of April in the year 2008`
>
> **Python**
>
> built-in modules you get with Python (such as `csv`, `random`, `sys`, etc.) are libraries that are provided in the default Python distribution. Classes such as `list`, `str`, `dict` are built-in library classes that you get with Python.
>
> [Colorama](https://pypi.python.org/pypi/colorama) is a Python library that can be used for colorizing text in a CLI.

### How

These are the typical steps required to use a library:

1. Read the documentation to confirm that its functionality fits your needs.
2. Check the license to confirm that it allows reuse in the way you plan to reuse it. For example, some libraries might allow non-commercial use only.
3. Download the library and make it accessible to your project. Alternatively, you can configure your dependency management tool *(e.g., *Gradle* (for Java) and *Pipenv* (for Python))* to do it for you.
4. Call the library API from your code where you need to use the library's functionality.

---

## Frameworks

### What

**The overall structure and execution flow of a specific category of software systems can be very similar. The similarity is an opportunity to reuse at a high scale.**

> [!example] Example
> Running example:
>
> IDEs for different programming languages are similar in how they support editing code, organizing project files, debugging, etc.

**A *software framework* is a reusable implementation of a software (or part thereof) providing *generic* functionality that can be selectively customized to produce a *specific* application.**

> [!example] Example
> Running example:
>
> Eclipse is an IDE framework that can be used to create IDEs for different programming languages.

**Some frameworks provide a complete implementation of a *default* behavior which makes them immediately usable.**

> [!example] Example
> Running example:
>
> Eclipse is a fully functional Java IDE out-of-the-box.

**A framework facilitates the adaptation and customization of some desired functionality.**

> [!example] Example
> Running example:
>
> The Eclipse plugin system can be used to create an IDE for different programming languages while reusing most of the existing IDE features of Eclipse.
>
> e.g., [https://marketplace.eclipse.org/content/pydev-python-ide-eclipse](https://marketplace.eclipse.org/content/pydev-python-ide-eclipse)

Some frameworks cover only a specific component or an aspect.

> [!example] Example
> JavaFX is a framework for creating Java GUIs. Tkinter is a GUI framework for Python.

> [!example] Example
> More examples of frameworks
>
> - Frameworks for web-based applications: Drupal (PHP), Django (Python), Ruby on Rails (Ruby), Spring (Java)
> - Frameworks for testing: JUnit (Java), unittest (Python), Jest (JavaScript)

### Frameworks versus libraries

Although both frameworks and libraries are reuse mechanisms, there are notable differences:

- **Libraries are meant to be used ‘as is’ while frameworks are meant to be customized/extended.** e.g., writing plugins for Eclipse so that it can be used as an IDE for different languages (C++, PHP, etc.), adding modules and themes to Drupal, and adding test cases to JUnit.
- **Your code calls the library code while the framework code calls your code.** **Frameworks use a technique called *inversion of control*, aka the “Hollywood principle”** (i.e., don’t call us, we’ll call you!). That is, you write code that will be called by the framework, e.g., writing test methods that will be called by the JUnit framework. In the case of libraries, your code calls libraries.

#### Exercises

> [!question] Exercise: Statement about software frameworks
> Choose the correct statements about software frameworks.
>
> - [ ] a. They follow the Hollywood principle, otherwise known as ‘inversion of control’.
> - [ ] b. They come with full or partial implementations.
> - [ ] c. They are more concrete than patterns or principles.
> - [ ] d. They are often configurable.
> - [ ] e. They are reuse mechanisms.
> - [ ] f. They are similar to reusable libraries but bigger.

> [!success]- Answer
> (a)(b)(c)(d)(e)~~(f)~~
>
> Explanation: While both libraries and frameworks are reuse mechanisms, and both are more concrete than principles and patterns, libraries differ from frameworks in some key ways. One of them is the ‘inversion of control’ used by frameworks but not libraries. Furthermore, frameworks do not have to be bigger than libraries all the time.

> [!question] Exercise: Which are frameworks?
> Which of these are frameworks?
>
> - [ ] a. JUnit
> - [ ] b. Eclipse
> - [ ] c. Drupal
> - [ ] d. Ruby on Rails

> [!success]- Answer
> (a)(b)(c)(d)
>
> Explanation: These are all frameworks.

---

## Platforms

### What

**A *platform* provides a runtime environment for applications.** A platform is often bundled with various libraries, tools, frameworks, and technologies in addition to a runtime environment but the defining characteristic of a software platform is the presence of a runtime environment.

> [!example] Example
> Technically, an operating system can be called a platform. For example, Windows PC is a platform for desktop applications while iOS is a platform for mobile applications.

> [!example] Example
> **Two well-known examples of platforms are JavaEE and .NET**, both of which sit above the operating systems layer, and are used to develop enterprise applications. Infrastructure services such as connection pooling, load balancing, remote code execution, transaction management, authentication, security, messaging etc. are done similarly in most enterprise applications. Both JavaEE and .NET provide these services to applications in a customizable way without developers having to implement them from scratch every time.
>
> - JavaEE (Java Enterprise Edition) is both a framework and a platform for writing enterprise applications. The runtime used by JavaEE applications is the JVM (Java Virtual Machine) that can run on different Operating Systems.
> - .NET is a similar platform and framework. Its runtime is called CLR (Common Language Runtime) and it is usually used on Windows machines.

---

## Cloud computing

### What

**Cloud computing is the delivery of computing as a service over the network**, rather than a product running on a local machine. This means the actual hardware and software is located at a remote location, typically, at a large server farm, while users access them over the network. Maintenance of the hardware and software is managed by the cloud provider while users typically pay for only the amount of services they use. This model is similar to the consumption of electricity; the power company manages the power plant, while the consumers pay them only for the electricity used. The cloud computing model optimizes hardware and software utilization and reduces the cost to consumers. Furthermore, users can scale up/down their utilization at will without having to upgrade their hardware and software. The traditional non-cloud model of computing is similar to everyone buying their own generators to create electricity for their own use.

### Iaas, PaaS, and SaaS

![Cloud_computing](assets/reuse/Cloud_computing.svg)

<sub>source: [https://commons.wikimedia.org](https://en.wikipedia.org/wiki/Cloud_computing)</sub>

Cloud computing can deliver computing services at three levels:

1. **Infrastructure as a service (IaaS) delivers computer infrastructure as a service.** For example, a user can deploy virtual servers on the cloud instead of buying physical hardware and installing server software on them. Another example would be a customer using storage space on the cloud for off-site storage of data. Rackspace is an example of an IaaS cloud provider. Amazon Elastic Compute Cloud (Amazon EC2) is another one.
2. **Platform as a service (PaaS) provides a platform on which developers can build applications.** Developers do not have to worry about infrastructure issues such as deploying servers or load balancing as is required when using IaaS. Those aspects are automatically taken care of by the platform. The price to pay is reduced flexibility; applications written on PaaS are limited to facilities provided by the platform. A PaaS example is the Google App Engine where developers can build applications using Java, Python, PHP, or Go whereas Amazon EC2 allows users to deploy applications written in any language on their virtual servers.
3. **Software as a service (SaaS) allows applications to be accessed over the network** instead of installing them on a local machine. For example, Google Docs is a SaaS word processing software, while Microsoft Word is a traditional word processing software.

#### Exercises

> [!question] Exercise: Google Calendar is in which category?
> Google Calendar belongs to which category of cloud computing services?
>
> - a. IaaS
> - b. PaaS
> - c. SaaS

> [!success]- Answer
> (c)
>
> Explanation: It is a *software* as a service. Instead of installing a calendar software on your desktop, you can use the Google Calendar software that lives ‘on the cloud’.
