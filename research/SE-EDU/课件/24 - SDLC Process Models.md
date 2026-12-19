---
title: "SE-EDU: SDLC Process Models"
source: "https://se-education.org/se-book/processModels/index.html"
book: "Software Engineering for Self-Directed Learners (SE-EDU)"
---

> [!info] Source
> Converted from [SE-EDU: Software Engineering for Self-Directed Learners — SDLC Process Models](https://se-education.org/se-book/processModels/index.html).

# SDLC process models

---

## Introduction

### What

**Software development goes through different stages such as *requirements, analysis, design, implementation* and *testing*. These stages are collectively known as the *software development lifecycle* (SDLC).** There are several approaches, known as *software development lifecycle models* (also called *software process models*), that describe different ways to go through the SDLC. Each process model prescribes a 'roadmap' for the software developers to manage the development effort. The roadmap describes the aims of the development stages, the outcome of each stage, and the workflow i.e., the relationship between stages.

### Sequential models

**The *sequential model*, also called the *waterfall* model, views software development as a linear process**, in which the project is seen as progressing through the development stages. The name *waterfall* stems from how the model is drawn to look like a waterfall (see below).

![diagram](assets/processModels/diagram_13bc29.png)

**When one stage of the process is completed, it produces some artifacts to be used in the next stage**. For example, the requirements stage produces a comprehensive list of requirements, to be used in the design phase.

**A strict sequential model project moves only in the forward direction** i.e., each stage is completed before starting the next. For example, once the requirements stage is over, there is no provision for revising the requirements later.

**This model can work well for a project that produces software to solve a well-understood problem**, in which case the requirements can remain stable and the effort can be estimated accurately. Furthermore, as each stage has a well-defined outcome, it is easy to track the progress of the project because one can gauge the project progress by monitoring which stage the project is in.

**However, real-world projects often tackle problems that are not well-understood at the beginning**, making them unsuitable for this model. For example, target users of a software product may not be able to state their requirements accurately at the start of the project, if they have not used a similar product before.

### Iterative models

**The iterative model advocates producing the software by going through several *iterations*.** Each of the iterations could potentially go through all the stages of the SDLC, from requirements gathering to deployment.

![diagram](assets/processModels/diagram_9c35fc.png)

**Each iteration produces a new version of the product**, building upon the version produced in the previous iteration. Feedback from each iteration is factored into the subsequent iterations. For example, if an implementation task took longer than expected, the effort estimate for a similar tasks in future iterations can be adjusted accordingly. Similarly, if a feature introduced in the current iteration was not well-received by target users, it can be removed or tweaked in the next iteration.

**The iterative model can be done in *breadth-first* or *depth-first* approach.**

- **In the breadth-first approach, an iteration evolves all major components and all functionality areas in parallel** i.e., most features and most components *(i.e., the parts the software is divided into e.g., user interface, back-end, database etc.)* will be updated in each iteration, producing a working product at the end of each iteration.
- **In the depth-first approach, an iteration focuses on fleshing out only some components or some functionality area.** Accordingly, early depth-first iterations might not produce a working product.

> [!example] Example
> Taking a Minesweeper game as an example,
>
> - breadth-first iterations will deliver a fully playable version early. These early versions may have primitive functionality, for example, a rudimentary text based UI, fixed board size, limited minefield layouts, etc. These functionalities (and corresponding components) will then be improved in later releases.
> - an early depth-first iteration could deliver the full user interface (UI) but with no game logic at all. Alternatively, an early iteration could focus on just the logic for generating initial layouts of the minefield. Neither will be a playable version of the game but both can be used to collect early feedback (about the UI, and the initial minefield layouts, respectively) which can then be used to guide later iterations.

**A project can be done as a mixture of breadth-first and depth-first iterations** i.e., an iteration can contain some breadth-first work as well as some depth-first work, or, some iterations can be breadth-first while others are depth-first.

### Agile models

In 2001, a group of prominent software engineering practitioners met and brainstormed for an alternative to documentation-driven, heavyweight software development processes that were used in most large projects at the time. This resulted in something called the *agile manifesto* (a vision statement of what they were looking to do).

> You are uncovering better ways of developing software by doing it and helping others do it.
>
> Through this work you have come to value:
>
> - **Individuals and interactions** over processes and tools
> - **Working software** over comprehensive documentation
> - **Customer collaboration** over contract negotiation
> - **Responding to change** over following a plan
>
> That is, while there is value in the items on the right, you value the items on the left more.
> <sub>-- Extract from the [Agile Manifesto](http://agilemanifesto.org/)</sub>

Subsequently, some of the signatories of the manifesto went on to create process models that try to follow it. These processes are collectively called agile processes. Some of the key features of agile approaches are:

- Requirements are prioritized based on the needs of the user, are clarified regularly (at times almost on a daily basis) with the entire project team, and are factored into the development schedule as appropriate.
- Instead of doing a very elaborate and detailed design and a project plan for the whole project, the team works based on a rough project plan and a high level design that evolves as the project goes on.
- There is a strong emphasis on complete transparency and responsibility sharing among the team members. The team is responsible together for the delivery of the product. Team members are accountable, and regularly and openly share progress with each other and with the user.

**There are a number of agile processes in the development world today. *eXtreme Programming (XP)* and *Scrum* are two of the well-known ones.**

#### Exercises

> [!question] Exercise: Statements about agile processes
> Choose the correct statements about agile processes.
>
> - [ ] a. They value working software over comprehensive documentation.
> - [ ] b. They value responding to change over following a plan.
> - [ ] c. They may not be suitable for some type of projects.
> - [ ] d. XP and Scrum are agile processes.

> [!success]- Answer
> (a)(b)(c)(d)

---

## Example process models

### XP

The following description was adapted from the [XP home page](http://www.extremeprogramming.org), emphasis added:

> [!note]
> **Extreme Programming (XP) stresses customer satisfaction.** Instead of delivering everything you could possibly want on some date far in the future, this process delivers the software you need as you need it.
>
> **XP aims to empower developers to confidently respond to changing customer requirements**, even late in the lifecycle.
>
> **XP emphasizes teamwork.** Managers, customers, and developers are all equal partners in a collaborative team. XP implements a simple, yet effective environment enabling teams to become highly productive. The team self-organizes around the problem to solve it as efficiently as possible.
>
> **XP aims to improve a software project in five essential ways: communication, simplicity, feedback, respect, and courage.** Extreme Programmers constantly communicate with their customers and fellow programmers. They keep their design simple and clean. They get feedback by testing their software starting on day one. Every small success deepens their respect for the unique contributions of each and every team member. With this foundation, Extreme Programmers are able to courageously respond to changing requirements and technology.
>
> **XP has a set of simple rules.** XP is a lot like a jig saw puzzle with many small pieces. Individually the pieces make no sense, but when combined together a complete picture can be seen. This flow chart shows how Extreme Programming's rules work together.
>
> ![diagram](assets/processModels/diagram_c0fa92.png)

***Pair programming, CRC cards, project velocity*, and *standup meetings* are some interesting topics related to XP.** Refer to [www.extremeprogramming.org](http://www.extremeprogramming.org) to find out more about XP.

### Scrum

This description of Scrum was adapted from Wikipedia [retrieved on 18/10/2011], emphasis added:

> [!note]
> **Scrum is a process skeleton that contains sets of practices and predefined roles. The main roles in Scrum are:**
>
> - **The Scrum Master**, who maintains the processes (typically in lieu of a project manager)
> - **The Product Owner**, who represents the stakeholders and the business
> - **The Team**, a cross-functional group who do the actual analysis, design, implementation, testing, etc.
>
> **A Scrum project is divided into iterations called Sprints.** A sprint is the basic unit of development in Scrum. Sprints tend to last between one week and one month, and are a timeboxed (i.e., restricted to a specific duration) effort of a constant length.
>
> **Each sprint is preceded by a planning meeting**, where the tasks for the sprint are identified and an estimated commitment for the sprint goal is made, and followed by a review or retrospective meeting, where the progress is reviewed and lessons for the next sprint are identified.
>
> **During each sprint, the team creates a potentially deliverable product increment** (for example, working and tested software). The set of features that go into a sprint come from the product backlog, which is a prioritized set of high level requirements of work to be done. Which backlog items go into the sprint is determined during the sprint planning meeting. During this meeting, the Product Owner informs the team of the items in the product backlog that he or she wants completed. The team then determines how much of this they can commit to complete during the next sprint, and records this in the sprint backlog. During a sprint, no one is allowed to change the sprint backlog, which means that the requirements are frozen for that sprint. Development is timeboxed such that the sprint must end on time; if requirements are not completed for any reason they are left out and returned to the product backlog. After a sprint is completed, the team demonstrates the use of the software.
>
> **Scrum enables the creation of self-organizing teams by encouraging co-location of all team members**, and verbal communication between all team members and disciplines in the project.
>
> **A key principle of Scrum is its recognition that during a project the customers can change their minds about what they want and need** (often called requirements churn), and that unpredicted challenges cannot be easily addressed in a traditional predictive or planned manner. As such, Scrum adopts an empirical approach—accepting that the problem cannot be fully understood or defined, focusing instead on maximizing the team’s ability to deliver quickly and respond to emerging requirements.
>
> ![diagram](assets/processModels/diagram.png)

***Daily Scrum* is another key scrum practice**. The description below was adapted from [https://www.mountaingoatsoftware.com](https://www.mountaingoatsoftware.com/agile/scrum/meetings/daily-scrum) (emphasis added):

> [!note]
> **In Scrum, on each day of a sprint, the team holds a daily scrum meeting called the "daily scrum.”** Meetings are typically held in the same location and at the same time each day. Ideally, a daily scrum meeting is held in the morning, as it helps set the context for the coming day's work. These scrum meetings are strictly time-boxed to 15 minutes. This keeps the discussion brisk but relevant.
>
> ...
>
> **During the daily scrum, each team member answers the following three questions:**
>
> - What did you do yesterday?
> - What will you do today?
> - Are there any impediments in your way?
>
> ...
>
> The daily scrum meeting is not used as a problem-solving or issue resolution meeting. **Issues that are raised are taken offline and usually dealt with by the relevant subgroup immediately after the meeting.**
>
> > [!note] Intro to Scrum in Under 10 Minutes
> > <sub>(This is not an endorsement of the product mentioned in the video)</sub>

### Unified process

The *unified process* is developed by the Three Amigos - Ivar Jacobson, Grady Booch and James Rumbaugh (the creators of UML).

The unified process consists of four phases: *inception, elaboration, construction and transition*. The main purpose of each phase can be summarized as follows:

| Phase | Activities | Typical Artifacts |
| --- | --- | --- |
| Inception | - Understand the problem and requirements<br>- Communicate with customer<br>- Plan the development effort | - Basic use case model<br>- Rough project plan<br>- Project vision and scope |
| Elaboration | - Refine and expand requirements<br>- Determine a high-level design e.g. system architecture | - System architecture<br>- Various design models<br>- Prototype |
| Construction | - Major implementation effort to support the use cases identified<br>- Design models are refined and fleshed out<br>- Testing of all levels are carried out<br>- Multiple releases of the system | - Test cases of all levels<br>- System release |
| Transition | - Ready the system for actual production use<br>- Familiarize end users with the system | - Final system release<br>- Instruction manual |

![diagram](assets/processModels/diagram_e985b5.png)

Given above is a visualization of a project done using the Unified process (source: Wikipedia). As the diagram shows, a phase can consist of several iterations. Each vertical column (labeled “I1” “E1”, “E2”, “C1”, etc.) represents a single iteration. Each of the iterations consists of a set of ‘workflows’ such as ‘Business modeling’, ‘Requirements’, ‘Analysis & Design’, etc. The shaded region indicates the amount of resources and effort spent on a particular workflow in a particular iteration.

**Unified process is a flexible and customizable process model framework rather than a single fixed process.** For example, the number of iterations in each phase, definition of workflows, and the intensity of a given workflow in a given iteration can be adjusted according to the nature of the project. Take the Construction Phase: to develop a simple system, one or two iterations would be sufficient. For a more complicated system, multiple iterations will be more helpful. Therefore, the diagram above simply records a particular application of the UP rather than prescribe how the UP is to be applied. However, this record can be refined and reused for similar future projects.

#### Exercises

> [!question] Exercise: Statements about the unified process
> Choose the correct statements about the unified process.
>
> - [ ] a. It was conceived by the three amigos who also created UML.
> - [ ] b. The Unified process requires the use of UML.
> - [ ] c. The Unified process is actually a process framework rather than a fixed process.
> - [ ] d. The Unified process can be iterative and incremental.

> [!success]- Answer
> (a)~~(b)~~(c)(d)
>
> Explanation: Although UP was created by the same three amigos who created UML, the UP does not require UML.

---

## More

### CMMI

> [!abstract] Definition
> CMMI (Capability Maturity Model Integration) is a process improvement approach defined by Software Engineering Institute at Carnegie Melon University. CMMI provides organizations with the essential elements of effective processes, which will improve their performance. <sub>-- adapted from [http://www.sei.cmu.edu/cmmi/](http://www.sei.cmu.edu/cmmi/)</sub>

**CMMI defines five maturity levels for a process and provides criteria to determine if the process of an organization is at a certain maturity level.** The diagram below [taken from Wikipedia] gives an overview of the five levels.

![diagram](assets/processModels/diagram_cca6d4.png)

---

## Summary

### Recap

This section has some exercises that cover multiple topics related to SDLC process models.

#### Exercises

> [!question] Exercise: Sequential vs iterative approach
> Discuss how a sequential approach and an iterative approach can affect the following aspects of a project.
>
> a) Quality of the final product.
>
> b) Risk of overshooting the deadline.
>
> c) Total project cost.
>
> d) Customer satisfaction.
>
> e) Monitoring the project progress.
>
> f) Suitability for a school project.

> [!success]- Answer
> a) Quality of the final product:
>
> - Iterative: Frequent reworking can deteriorate the design. Frequent refactoring should be used to prevent this. Frequent customer feedback can help to improve the quality (i.e., quality as seen by the customer).
> - Sequential: Final quality depends on the quality of each phase. Any quality problems in any phase could result in a low quality product.
>
> b) Risk of overshooting the deadline.
>
> - Iterative: Less risk. If the last iteration got delayed, we can always deliver the previous version. However, this does not guarantee that all features promised at the beginning will be delivered by the deadline.
> - Sequential: High risk. Any delay in any phase can result in overshooting the deadline with nothing to deliver.
>
> c) Total project cost.
>
> - Iterative: We can always stop before the project budget is exceeded. However, this does not guarantee that all features promised at the beginning will be delivered under the estimated cost.
> - Sequential: The sequential model requires us to carry on even if the budget is exceeded because there is no intermediate version to fall back on.
>
> Iterative reworking of existing artifacts could add to the cost. However, this is “cheaper” than finding at the end that we built the wrong product.
>
> d) Customer satisfaction
>
> - Iterative: The customer gets many opportunities to guide the product in the direction he/she wants. The customer gets to change requirements even in the middle of the product's development. Both of these can increase the probability of customer satisfaction.
> - Sequential: Customer satisfaction is guaranteed only if the product was delivered as promised and if the initial requirements proved to be accurate. However, the customer is not required to do the extra work of giving frequent feedback during the project's development.
>
> e) Monitoring project progress
>
> - Iterative: Hard to measure progress against a plan, as the plan itself keeps changing.
> - Sequential: Easier to measure progress against the plan, although this does not ensure eventual success.
>
> f) Suitability for a school project:
>
> Reasons to use iterative:
>
> - Requirements are not fixed.
> - Overshooting the deadline is not an option.
> - Gives a chance to learn lessons from one iteration and apply them in the next.
>
> Sequential:
>
> - Can save time because we minimize rework.

> [!question] Exercise: Agile processes, Pair programming, Test-driven development
> Find out more about the following three topics and give at least three arguments for and three arguments against each.
>
> (a) Agile processes
>
> (b) Pair programming
>
> (c) Test-driven development

> [!success]- Answer
> (a) Arguments in favor of agile processes:
>
> - More focus on customer satisfaction.
> - Less chance of building the wrong product (because of frequent customer feedback).
> - Less resources wasted on bureaucracy, over-documenting, contract negotiations.
>
> Arguments against agile processes (not necessarily true):
>
> - It is ‘just hacking’. Not very systematic. No discipline.
> - It is hard to know in advance the exact final product.
> - It does not give enough attention to documentation.
> - Lack of management control (too much freedom given to developers).
>
> (b) Arguments in favor of pair programming:
>
> - It could produce better quality code.
> - It is good to have more than one person know about any piece of code.
> - It is a way to learn from each other.
> - It can be used to train new programmers.
> - Better discipline and better time management (e.g. less likely to play Farmville while working).
> - Better morale due to more interactions with co-workers.
>
> Arguments against pair programming:
>
> - Increases the total man-hours required.
> - Personality clashes between pair-members.
> - Workspaces need to be adapted to suit two developers working at one computer.
> - If pairs are rotated, one needs to know more parts of the system than in solo programming.
>
> (c) Arguments in favor of TDD:
>
> - Testing will not be neglected due to time pressure (because it is done first).
> - Forces the developer to think about how exactly the component should behave, before jumping into implementing it.
> - Avoids wasting programmer effort (i.e., the code ends up doing exactly what's needed; no less, no more).
> - Forces the programmer to automate all tests.
>
> Arguments against TDD (not necessarily true):
>
> - Since tests can be seen as ‘executable specifications’, programmers tend to neglect other forms of documentation.
> - Promotes ‘trial-and-error’ coding instead of making programmers think through their algorithms (i.e., ‘just keep hacking until all tests pass’).
> - Gives a false sense of security. (What if you forgot to test certain scenarios?)
> - Not intuitive. Some programmers might resist adopting TDD.

> [!question] Exercise: The two basic process models
> The sequential model and the waterfall model are the two most basic process models.
>
> - True
> - False

> [!success]- Answer
> False
>
> Explanation: The sequential model and the waterfall model are the same thing. The second basic model is the iterative model.

> [!question] Exercise: Statements about sequential and iterative process models
> Choose the correct statements about the sequential and iterative process models.
>
> - [ ] a. The sequential model organizes the project based on activities.
> - [ ] b. The iterative and incremental model organizes the project based on functionality.
> - [ ] c. The iterative model can be breadth-first or depth-first.
> - [ ] d. The iterative model is always better than the sequential model.
> - [ ] e. Compared to the sequential model, the iterative model is better at adapting to changing requirements.

> [!success]- Answer
> (a)(b)(c)~~(d)~~(e)
>
> Explanation: Both models have pros and cons. There is no definitive ‘better’ choice between the two. However, the iterative model works better in typical software projects than a purely sequential approach.

> [!question] Exercise: Risk of overshooting a deadline
> In general, which has a higher risk of overshooting a deadline?
>
> - a. The iterative process.
> - b. The sequential process.
> - c. The risk is similar.

> [!success]- Answer
> (b)
>
> Explanation: An iterative process can meet a deadline better than a sequential process. If the last iteration got delayed, we can always deliver the previous version. However, this does not guarantee that all features promised at the beginning will be delivered on the deadline.
