---
title: "SE-EDU: Design Approaches"
source: "https://se-education.org/se-book/designApproaches/index.html"
book: "Software Engineering for Self-Directed Learners (SE-EDU)"
---

> [!info] Source
> Converted from [SE-EDU: Software Engineering for Self-Directed Learners — Design Approaches](https://se-education.org/se-book/designApproaches/index.html).

# Design approaches

---

## Multi-level design

### Multi-level design

In a smaller system, the design of the entire system can be shown in one place.

> [!example] Example
> This class diagram of [se-edu/addressbook-level2](https://se-education.org/addressbook-level2) depicts the design of the entire software.
>
> ![mainClassDiagram](assets/designApproaches/mainClassDiagram.png)

**The design of bigger systems needs to be done/shown at multiple levels.**

> [!example] Example
> This architecture diagram of [se-edu/addressbook-level3](https://se-education.org/addressbook-level3) depicts the high-level design of the software.
>
> ![ArchitectureDiagram](assets/designApproaches/ArchitectureDiagram.png)
>
> Here are examples of lower level designs of some components of the same software:
>
> **UI**
>
> ![UiClassDiagram](assets/designApproaches/UiClassDiagram.png)
>
> **Logic**
>
> ![LogicClassDiagram](assets/designApproaches/LogicClassDiagram.png)
>
> **Storage**
>
> ![StorageClassDiagram](assets/designApproaches/StorageClassDiagram.png)

---

## Top-down and bottom-up design

### Top-down and bottom-up design

**Multi-level design can be done in a top-down manner, bottom-up manner, or as a mix.**

- Top-down: Design the high-level design first and flesh out the lower levels later. This is especially useful when designing big and novel systems where the high-level design needs to be stable before lower levels can be designed.
- Bottom-up: Design lower level components first and put them together to create the higher-level systems later. This is not usually scalable for bigger systems. One instance where this approach might work is when designing a variation of an existing system or re-purposing existing components to build a new system.
- Mix: Design the top levels using the top-down approach but switch to a bottom-up approach when designing the bottom levels.

#### Exercises

> [!question] Exercise: Which is better?
> Top-down design is better than bottom-up design.
>
> - True
> - False

> [!success]- Answer
> False
>
> Explanation: Not necessarily. It depends on the situation. Bottom-up design may be preferable when there are a lot of existing components we want to reuse.

---

## Agile design

### Agile design

***Agile design* can be contrasted with *full upfront design* in the following way**:

> **Agile designs are emergent, they’re not defined up front.** Your overall system design will emerge over time, evolving to fulfill new requirements and take advantage of new technologies as appropriate. Although you will often do **some initial architectural modeling at the very beginning** of a project, this will be just enough to get your team going. This approach does not produce a fully documented set of models in place before you may begin coding. <sub>-- adapted from [agilemodeling.com](http://agilemodeling.com/essays/agileDesign.htm)</sub>

#### Exercises

> [!question] Exercise: Statement about agile design
> The agile design camp expects the design to change over the product’s lifetime.
>
> - True
> - False

> [!success]- Answer
> True
>
> Explanation: Yes, that is why they do not believe in spending too much time creating a detailed and full design at the very beginning. However, the architecture is expected to remain relatively stable even in the agile design approach.
