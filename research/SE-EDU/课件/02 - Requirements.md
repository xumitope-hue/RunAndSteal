---
title: "SE-EDU: Requirements"
source: "https://se-education.org/se-book/requirements/index.html"
book: "Software Engineering for Self-Directed Learners (SE-EDU)"
---

> [!info] Source
> Converted from [SE-EDU: Software Engineering for Self-Directed Learners — Requirements](https://se-education.org/se-book/requirements/index.html).

# Requirements

### Introduction

**A *software requirement* specifies a need to be fulfilled by the software product.**

**A software project may be,**

- **a *brownfield* project** i.e., develop a product to replace/update an existing software product
- **a *greenfield* project** i.e., develop a totally new system from scratch

In either case, requirements need to be gathered, analyzed, specified, and managed.

**Requirements come from *stakeholders*.**

> [!abstract] Definition
> **Stakeholder**: An individual or an organization that is involved or potentially affected by the software project. e.g., users, sponsors, developers, interest groups, government agencies, etc.

**Identifying requirements is often not easy.** For example, stakeholders may not be aware of their precise needs, may not know how to communicate their requirements correctly, may not be willing to spend effort in identifying requirements, etc.

#### Exercises

> [!question] Exercise: Stakeholders of an LMS
> Who are the potential stakeholders of an LMS (Learning Management System) software such as Canvas?

> [!success]- Answer
> Some obvious stakeholders:
>
> - **Users** e.g., students, instructors, admins
> - **Clients** e.g., institutions that pay to use the LMS
> - **Vendors** (their employees, their investors) involved in selling the LMS product/services to education institutions
>
> Some examples of non-obvious stakeholders:
>
> - **Developers** and others involved in the software project e.g., project managers, testers, etc.
> - **Ecosystem community** e.g., third-party app developers, trainers
> - **Regulatory bodies** e.g., those who are overseeing the storage and use of data of their citizens
> - **Special interest groups** e.g., organizations who are concerned about rights of minors
> - ...

### Non-functional requirements

Requirements can be divided into two in the following way:

1. ***Functional requirements* specify what the system should do.**
2. ***Non-functional requirements* specify the constraints under which the system is developed and operated.**

> [!example] Example
> Some examples of non-functional requirement categories:
>
> - Data requirements e.g. size, volatility *(how often do data change)*, persistency *(saving data permanently)* etc.,
> - Environment requirements e.g. technical environment in which the system would operate in or needs to be compatible with.
> - Accessibility, Capacity, Compliance with regulations, Documentation, Disaster recovery, Efficiency, Extensibility, Fault tolerance, Interoperability, Maintainability, Privacy, Portability, Quality, Reliability, Response time, Robustness, Scalability, Security, Stability, Testability, and more ...
>
> #### Some concrete examples of NFRs
>
> - Business/domain rules: e.g. the size of the minefield cannot be smaller than five.
> - Constraints: e.g. the system should be backward compatible with data produced by earlier versions of the system; system testers are available only during the last month of the project; the total project cost should not exceed $1.5 million.
> - Technical requirements: e.g. the system should work on both 32-bit and 64-bit environments.
> - Performance requirements: e.g. the system should respond within two seconds.
> - Quality requirements: e.g. the system should be usable by a novice who has never carried out an online purchase.
> - Process requirements: e.g. the project is expected to adhere to a schedule that delivers a feature set every one month.
> - Notes about project scope: e.g. the product is not required to handle the printing of reports.
> - Any other noteworthy points: e.g. the game should not use images deemed offensive to those injured in real mine clearing activities.

You may have to spend an extra effort in digging NFRs out as early as possible because,

1. **NFRs are easier to miss** e.g., stakeholders tend to think of functional requirements first
2. sometimes **NFRs are critical to the success of the software.** E.g. A web application that is too slow or that has low security is unlikely to succeed even if it has all the right functionality.

#### Exercises

> [!question] Exercise: TEAMMATES NFRs
> Given below are some requirements of TEAMMATES (an online peer evaluation system for education). Which one of these are non-functional requirements?
>
> - [ ] a. The response to any use action should become visible within 5 seconds.
> - [ ] b. The application admin should be able to view a log of user activities.
> - [ ] c. The source code should be open source.
> - [ ] d. A course should be able to have up to 2000 students.
> - [ ] e. As a student user, I can view details of my team members so that I can know who they are.
> - [ ] f. The user interface should be intuitive enough for users who are not IT-savvy.
> - [ ] g. The product is offered as a free online service.

> [!success]- Answer
> (a)(c)(d)(f)(g)
>
> Explanation: (b) are (e) are functions available for a specific user types. Therefore, they are functional requirements. (a), (c), (d), (f) and (g) are either constraints on functionality or constraints on how the project is done, both of which are considered non-functional requirements.

### Prioritizing requirements

**Requirements can be prioritized based on the importance and urgency**, while keeping in mind the constraints of schedule, budget, staff resources, quality goals, and other constraints.

A common approach is to group requirements into priority categories. Note that all such scales are subjective, and stakeholders define the meaning of each level in the scale for the project at hand.

> [!example] Example
> An example scheme for categorizing requirements:
>
> - `Essential`: The product must have this requirement fulfilled or else it does not get user acceptance.
> - `Typical`: Most similar systems have this feature although the product can survive without it.
> - `Novel`: New features that could differentiate this product from the rest.
>
> Other schemes:
>
> - `High`, `Medium`, `Low`
> - `Must-have`, `Nice-to-have`, `Unlikely-to-have`
> - `Level 0`, `Level 1`, `Level 2`, ...

**Some requirements can be discarded if they are considered ‘out of *scope *(the extent to which the software features should go)**’.**

> [!example] Example
> The requirement given below is for a Calendar application. Stakeholders of the software (e.g. product designers) might decide the following requirement is not in the scope of the software.
>
> > The software records the actual time taken by each task and show the difference between the *actual* and *scheduled* time for the task.

### Quality of requirements

Here are some characteristics of well-defined requirements <sup>[📖 zielczynski]</sup> *(Peter Zielczynski, ***Requirements Management Using IBM Rational RequisitePro***, IBM Press, 2008)*:

- Unambiguous
- Testable (verifiable)
- Clear (concise, terse, simple, precise)
- Correct
- Understandable
- Feasible (realistic, possible)
- Independent
- Atomic *(Not divisible any further)*
- Necessary
- Implementation-free (i.e., abstract)

Besides these criteria for individual requirements, the set of requirements as a whole should be

- Consistent
- Non-redundant
- Complete
