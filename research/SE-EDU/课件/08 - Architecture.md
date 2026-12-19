---
title: "SE-EDU: Architecture"
source: "https://se-education.org/se-book/architecture/index.html"
book: "Software Engineering for Self-Directed Learners (SE-EDU)"
---

> [!info] Source
> Converted from [SE-EDU: Software Engineering for Self-Directed Learners — Architecture](https://se-education.org/se-book/architecture/index.html).

# Software architecture

---

## Introduction

### What

> The software architecture of a program or computing system is the structure or structures of the system, which comprise software elements, the externally visible properties of those elements, and the relationships among them. Architecture is concerned with the public side of interfaces; private details of elements—details having to do solely with internal implementation—are not architectural.
> <sub>-- *Software Architecture in Practice (2nd edition)*, Bass, Clements, and Kazman</sub>

**The software architecture shows the overall organization of the system and can be viewed as a very high-level design.** It usually consists of a set of interacting components that fit together to achieve the required functionality. It should be a simple and technically viable structure that is well-understood and agreed-upon by everyone in the development team, and it forms the basis for the implementation.

> [!example] Example
> A possible architecture for a *Minesweeper* game:
>
> | ![minesweeper](assets/architecture/minesweeper.png) |  | ![minesweeperArchitecture](assets/architecture/minesweeperArchitecture.png) |
> | --- | --- | --- |
>
> Main components:
>
> - `GUI`: Graphical user interface
> - `TextUi`: Textual user interface
> - `ATD`: An automated test driver used for testing the game logic
> - `Logic`: Computation and logic of the game
> - `Store`: Storage and retrieval of game data (high scores etc.)

**The architecture is typically designed by the *software architect***, who provides the technical vision of the system and makes high-level (i.e., architecture-level) technical decisions about the project.

#### Exercises

> [!question] Exercise: Statements about architecture
> Choose the correct statement.
>
> - [ ] a. The architecture of a system should be simple enough for all team members to understand it.
> - [ ] b. The architecture is primarily a high-level design of the system.
> - [ ] c. The architecture is usually decided by the project manager.
> - [ ] d. The architecture can contain details private to a component.

> [!success]- Answer
> (a)(b)
>
> ~~(c)~~ Reason: Architecture is usually designed by the Architect.
>
> ~~(d)~~ Reason:
>
> > ... private details of elements—details having to do solely with internal implementation—are not architectural.

---

## Architecture diagrams

### Reading

**Architecture diagrams are free-form diagrams.** There is no universally adopted standard notation for architecture diagrams. Any symbols that reasonably describe the architecture may be used.

> [!example] Example
> Some example architecture diagrams:
>
> **TEAMMATES**
>
> ![highlevelArchitecture](assets/architecture/highlevelArchitecture.png)
>
> **se-edu/addressbook-level3**
>
> ![ArchitectureDiagram](assets/architecture/ArchitectureDiagram.png)
>
> **Example 1**
>
> ![Accelerator_Architecture](assets/architecture/Accelerator_Architecture.png)
> <sub>[source: https://commons.wikimedia.org](https://commons.wikimedia.org/wiki/File:Accelerator_Architecture.png)</sub>
>
> **Example 2**
>
> ![Firefox_OS_Architecture_diagram](assets/architecture/Firefox_OS_Architecture_diagram.png)
> <sub>[source: https://commons.wikimedia.org](https://upload.wikimedia.org/wikipedia/commons/b/b8/Firefox_OS_Architecture_diagram.png)</sub>
>
> **Example 3**
>
> ![SOA_Metamodel](assets/architecture/SOA_Metamodel.svg)
> <sub>[source: https://commons.wikimedia.org](https://upload.wikimedia.org/wikipedia/commons/0/06/SOA_Metamodel.svg)</sub>

### Drawing

While architecture diagrams have no standard notation, try to follow these basic guidelines when drawing them.

- Minimize the variety of symbols. If the symbols you choose do not have widely-understood meanings e.g., A drum symbol is widely-understood as representing a database, explain their meaning.
- Avoid the indiscriminate use of double-headed arrows to show interactions between components.

> [!example] Example
> Consider the two architecture diagrams of the same software given below. Because `Diagram 2` uses double-headed arrows, the important fact that GUI has a bidirectional dependency with the Logic component is no longer captured.
>
> ![tip](assets/architecture/tip.png)

---

## Architectural styles

---

## Introduction

### What

**Software architectures follow various high-level styles (aka *architectural patterns*)**, just like how building architectures follow various architecture styles.

> [!example] Example
> n-tier style, client-server style, event-driven style, transaction processing style, service-oriented style, pipes-and-filters style, message-driven style, broker style, ...

---

## N-tier architectural style

### What

**In the *n-tier* style, higher layers make use of services provided by lower layers.** Lower layers are independent of higher layers. Other names: *multi-layered*, *layered*.

![nTier](assets/architecture/nTier.png)

> [!example] Example
> Operating systems and network communication software often use n-tier style.
> ![nTierExamples](assets/architecture/nTierExamples.png)

---

## Client-server architectural style

### What

**The *client-server* style has at least one component playing the role of a server and at least one client component accessing the services of the server.** This is an architectural style used often in distributed applications.

![clientServer](assets/architecture/clientServer.png)

> [!example] Example
> The online game and the web application below use the client-server style.
>
> ![clientServerExamples](assets/architecture/clientServerExamples.png)

---

## Transaction processing architectural style

### What

**The *transaction processing* style divides the workload of the system down to a number of *transactions* which are then given to a *dispatcher* that controls the execution of each transaction.** Task queuing, ordering, undo etc. are handled by the dispatcher.

![transactionProcessing](assets/architecture/transactionProcessing.png)

> [!example] Example
> In this example from a banking system, transactions are generated by the terminals used by tellers *(employees of a bank who deal directly with customers)*, which are then sent to a central dispatching unit, which in turn dispatches the transactions to various other units to execute.
>
> ![transactionProcessingExamples](assets/architecture/transactionProcessingExamples.png)

---

## Service-oriented architectural style

### What

**The *service-oriented architecture* (SOA) style builds applications by combining functionalities packaged as *programmatically accessible services***. SOA aims to achieve interoperability between distributed services, which may not even be implemented using the same programming language. A common way to implement SOA is through the use of *XML web services* where the web is used as the medium for the services to interact, and XML is used as the language of communication between service providers and service users.

> [!example] Example
> Suppose that Amazon.com provides a web service for customers to browse and buy merchandise, while HSBC provides a web service for merchants to charge HSBC credit cards. Using these web services, an ‘eBookShop’ web application can be developed that allows HSBC customers to buy merchandise from Amazon and pay for them using HSBC credit cards. Because both Amazon and HSBC services follow the SOA architecture, their web services can be reused by the web application, even if all three systems use different programming platforms.
>
> ![amazonWebServices](assets/architecture/amazonWebServices.png)

#### Resources

- [**Microservices vs SOA Comparison**](https://www.devteam.space/blog/microservices-vs-soa-comparison/) -- an article by Jamie Maguire

---

## Event-driven architectural style

### What

***Event-driven* style controls the flow of the application by detecting events *(An event is a notable occurrence that happens inside or outside the software, such as the user clicking a button, a timer running out, minimizing a window, etc.)* from event *emitters* and communicating those events to interested event *consumers*.** This architectural style is often used in GUIs.

![eventDriven](assets/architecture/eventDriven.png)

> [!example] Example
> When the ‘button clicked’ event occurs in a GUI, that event can be transmitted to components that are interested in reacting to that event. Similarly, events detected at a printer port can be transmitted to components related to operating the printer. The same event can be sent to multiple consumers too.
>
> ![eventDrivenExamples](assets/architecture/eventDrivenExamples.png)

---

## More

### More styles

**Other well-known architectural styles include the *pipes-and-filters architecture*, the *broker architecture*, the *peer-to-peer architecture*, and the *message-oriented architecture*.**

#### Resources

- [**Pipes and Filters pattern**](https://docs.microsoft.com/en-us/azure/architecture/patterns/pipes-and-filters) -- an article from Microsoft about the pipes and filters architectural style
- [**Broker pattern**](https://en.wikipedia.org/wiki/Broker_pattern) -- Wikipedia article on the broker architectural style
- [**Peer-to-peer pattern**](https://en.wikipedia.org/wiki/Peer-to-peer) -- Wikipedia article on the P2P architectural style

### Using styles

**Most applications use a mix of these architectural styles.**

> [!example] Example
> An application can use a client-server architecture where the server component comprises several layers, i.e., it uses the n-tier architecture.

#### Exercises

> [!question] Exercise: Comment on how to use architecture styles in Minesweeper.
> Assume you are designing a multiplayer version of the Minesweeper game where any number of players can play the same Minefield. Players use their own PCs to play the game. A player scores by deducing a cell correctly before any of the other players do. Once a cell is correctly deduced, it appears as either marked or cleared for all players.
>
> Comment on how each of the following architectural styles could be potentially useful when designing the architecture for this game.
>
> 1. Client-server
> 2. Transaction-processing
> 3. SOA (Service Oriented Architecture)
> 4. multi-layer (n-tier)

> [!success]- Answer
> 1. Client-server – Clients can be the game UI running on player PCs. The server can be the game logic running on one machine.
> 2. Transaction-processing – Each player action can be packaged as transactions (by the client component running on the player PC) and sent to the server. Server processes them in the order they are received.
> 3. SOA – The game can access a remote web service for things such as getting new puzzles, validating puzzles, charging players subscription fees, etc.
> 4. Multi-layer – The server component can have two layers: the logic layer and the storage layer.
>
> ![minesweeperExample](assets/architecture/minesweeperExample.png)
