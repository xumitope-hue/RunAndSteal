---
title: "SE-EDU: Project Planning"
source: "https://se-education.org/se-book/projectPlanning/index.html"
book: "Software Engineering for Self-Directed Learners (SE-EDU)"
---

> [!info] Source
> Converted from [SE-EDU: Software Engineering for Self-Directed Learners — Project Planning](https://se-education.org/se-book/projectPlanning/index.html).

# Project planning

### Work breakdown structure

**A *Work Breakdown Structure (WBS)* depicts information about tasks and their details in terms of subtasks.** When managing projects, it is useful to divide the total work into smaller, well-defined units. Relatively complex tasks can be further split into subtasks. In complex projects, a WBS can also include prerequisite tasks and effort estimates for each task.

> [!example] Example
> The high level tasks for a single iteration of a small project could look like the following:
>
> | Task ID | Task | Estimated Effort | Prerequisite Task |
> | --- | --- | --- | --- |
> | A | Analysis | 1 man day | - |
> | B | Design | 2 man day | A |
> | C | Implementation | 4.5 man day | B |
> | D | Testing | 1 man day | C |
> | E | Planning for next version | 1 man day | D |

**The effort is traditionally measured in *man hour/day/month*** i.e., work that can be done by one person in one hour/day/month. The *Task ID* is a label for easy reference to a task. Simple labeling is suitable for a small project, while a more informative labeling system can be adopted for bigger projects.

> [!example] Example
> An example WBS for a game development project.
>
> | Task ID | Task | Estimated Effort | Prerequisite Task |
> | --- | --- | --- | --- |
> | A | High level design | 1 man day | - |
> | B | Detail design<br>1. User Interface<br>2. Game Logic<br>3. Persistency Support | 2 man day<br>- 0.5 man day<br>- 1 man day<br>- 0.5 man day | A |
> | C | Implementation<br>1. User Interface<br>2. Game Logic<br>3. Persistency Support | 4.5 man day<br>- 1.5 man day<br>- 2 man day<br>- 1 man day | - B.1<br>- B.2<br>- B.3 |
> | D | System Testing | 1 man day | C |
> | E | Planning for next version | 1 man day | D |

**All tasks should be well-defined.** In particular, it should be clear as to when the task will be considered *done*.

> [!example] Example
> Some examples of ill-defined tasks and their better-defined counterparts:
>
> | **Bad** | Better |
> | --- | --- |
> | more coding | implement component X |
> | do research on UI testing | find a suitable tool for testing the UI |

#### Exercises

> [!question] Exercise: Which one is not a well-defined task?
> Which one these project tasks is not well-defined?
>
> - a. Implement the 'delete' feature.
> - b. Fix bug #12315.
> - c. Do some more testing.
> - d. Choose a tool to draw UML diagrams.
> - e. Clarify submission requirements with the customer.

> [!success]- Answer
> (c)
>
> Explanation: ‘More testing’ is not well-defined. How much is ‘more’? ‘Test the delete functionality’ is a better-defined task.

### Milestones

**A *milestone* is the end of a stage which indicates significant progress.** You should take into account dependencies and priorities when deciding on the features to be delivered at a certain milestone.

> [!example] Example
> Each intermediate product release is a milestone.

In some projects, it is not practical to have a very detailed plan for the whole project due to the uncertainty and unavailability of required information. In such cases, you can use a high-level plan for the whole project and a detailed plan for the next few milestones.

> [!example] Example
> Milestones for the Minesweeper project, iteration 1
>
> | Day | Milestones |
> | --- | --- |
> | Day 1 | Architecture skeleton completed |
> | Day 3 | ‘new game’ feature implemented |
> | Day 4 | ‘new game’ feature tested |

### Buffers

**A *buffer* is time set aside to absorb any unforeseen delays.** It is very important to include buffers in a software project schedule because effort/time estimations for software development are notoriously hard. However, **do not inflate task estimates to create hidden buffers**; have explicit buffers instead. Reason: With explicit buffers, it is easier to detect incorrect effort estimates which can serve as feedback to improve future effort estimates.

![schedule](assets/projectPlanning/schedule.png)

### Issue trackers

Keeping track of project tasks (who is doing what, which tasks are ongoing, which tasks are done etc.) is an essential part of project management. In small projects, it may be possible to keep track of tasks using simple tools such as online spreadsheets or general-purpose/light-weight task tracking tools such as Trello. Bigger projects need more sophisticated task tracking tools.

**Issue trackers (sometimes called bug trackers) are commonly used to track task assignment and progress.** Most online project management software such as GitHub, SourceForge, and BitBucket come with an integrated issue tracker.

> [!example] Example
> A screenshot from the Jira Issue tracker software (Jira is part of the BitBucket project management tool suite):
>
> ![xjira](assets/projectPlanning/xjira.png)

### Gantt charts

**A *Gantt chart* is a 2-D bar-chart, drawn as *time vs tasks*** (represented by horizontal bars).

> [!example] Example
> A sample Gantt chart:
>
> ![gantt](assets/projectPlanning/gantt.png)

In a Gantt chart, a solid bar represents the main task, which is generally composed of a number of subtasks, shown as grey bars. The diamond shape indicates an important deadline/deliverable/milestone.

### PERT charts

**A PERT (Program Evaluation Review Technique) chart uses a graphical technique to show the order/sequence of tasks.** It is based on the simple idea of drawing a directed graph in which:

- Nodes or vertices capture the effort estimations of tasks, and
- Arrows depict the precedence between tasks

> [!example] Example
> An example PERT chart for a simple software project
>
> ![pert](assets/projectPlanning/pert.jpg)
> `md` = man days

A PERT chart can help determine the following important information:

- The order of tasks. In the example above, `Final Testing` cannot begin until all coding of individual subsystems have been completed.
- Which tasks can be done concurrently. In the example above, the various subsystem designs can start independently once the `High level design` is completed.
- The shortest possible completion time. In the example above, there is a path (indicated by the shaded boxes) from start to end that determines the shortest possible completion time.
- The Critical Path. In the example above, the shaded path is also the critical path.

> [!abstract] Definition
> **Critical path** is the path in which any delay can directly affect the project duration. It is important to ensure tasks on the critical path are completed on time.
