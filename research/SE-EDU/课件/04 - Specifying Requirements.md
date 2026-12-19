---
title: "SE-EDU: Specifying Requirements"
source: "https://se-education.org/se-book/specifyingRequirements/index.html"
book: "Software Engineering for Self-Directed Learners (SE-EDU)"
---

> [!info] Source
> Converted from [SE-EDU: Software Engineering for Self-Directed Learners — Specifying Requirements](https://se-education.org/se-book/specifyingRequirements/index.html).

# Specifying requirements

---

## Prose

### What

**A textual description (i.e., *prose*) can be used to describe requirements.** Prose is especially useful when describing abstract ideas such as the vision of a product.

> [!example] Example
> The product vision of the [TEAMMATES Project](https://github.com/TEAMMATES/teammates) given below is described using prose.
>
> > TEAMMATES aims to become **the biggest student project in the world** (*biggest* here refers to 'many contributors, many users, large codebase, evolving over a long period'). Furthermore, it aims to serve as a training tool for Software Engineering students who want to learn SE skills in the context of **a non-trivial real software product**.

Avoid using lengthy prose to describe requirements; they can be hard to follow.

---

## Feature lists

### What

> [!abstract] Definition
> **Feature list**: A list of features of a product *grouped according to some criteria* such as aspect, priority, order of delivery, etc.

> [!example] Example
> A sample feature list from a simple Minesweeper game (only a brief description has been provided to save space):
>
> 1. Basic play – Single player play.
> 2. Difficulty levels
>   - Medium levels
>   - Advanced levels
> 3. Versus play – Two players can play against each other.
> 4. Timer – Additional fixed time restriction on the player.
> 5. ...

---

## User stories

### Introduction

> [!abstract] Definition
> **User story**: User stories are short, simple descriptions of a feature told from the perspective of the person who desires the new capability, usually a user or customer of the system. <sub>[[Mike Cohn](https://www.mountaingoatsoftware.com/agile/user-stories)]</sub>

A common format for writing user stories is:

> [!abstract] Definition
> **User story format**: `As a {user type/role} I can {function} so that {benefit}`

> [!example] Example
> Examples (from a *Learning Management System*):
>
> 1. As a student, I can download files uploaded by lecturers, so that I can get my own copy of the files
> 2. As a lecturer, I can create discussion forums, so that students can discuss things online
> 3. As a tutor, I can print attendance sheets, so that I can take attendance during the class

**You can write user stories using a physical medium or a digital tool**. For example, you can use index cards or sticky notes, and arrange them on walls or tables. Alternatively, you can use a software (e.g., [GitHub Project Boards](https://help.github.com/articles/about-project-boards/), Trello, Google Docs, ...) to manage user stories digitally.

#### User stories in use

#### With sticky notes

![workingWithStories](assets/specifyingRequirements/workingWithStories.jpg)

<sup>[credit: [https://www.flickr.com/photos/jakuza/2682466984/](https://www.flickr.com/photos/jakuza/2682466984/)]</sup>

#### With paper

![userStoriesOnTable](assets/specifyingRequirements/userStoriesOnTable.jpg)

<sup>[credit: [https://www.flickr.com/photos/jakuza/with/2726048607/](https://www.flickr.com/photos/jakuza/with/2726048607/)]</sup>

#### With software

![userStoriesWithSoftware](assets/specifyingRequirements/userStoriesWithSoftware.png)

<sup>[credit: [https://commons.wikimedia.org/wiki/File:User_Story_Map_in_Action.png](https://commons.wikimedia.org/wiki/File:User_Story_Map_in_Action.png)]</sup>

#### Exercises

> [!question] Exercise: Which of these are true about user stories?
> - [ ] a. They are based on stories users tell about similar systems
> - [ ] b. They are written from the user/customer perspective
> - [ ] c. They are always written in some physical medium such as index cards or sticky notes

> [!success]- Answer
> - ​
>
>   a. Reason: Despite the name, user stories are not related to 'stories' about the software.
> - ​
>
>   b.
> - ​
>
>   c. Reason: It is possible to use software to record user stories. When the team members are not co-located this may be the only option.

> [!question] Exercise: What's wrong with this user story?
> Critique the following user story taken from a software project to build an e-commerce website.
>
> `As a developer, I want to use Python to implement the software, so that we can reuse existing Python modules.`

> [!tip]- Hint
> Refer to the definition of a user story.
>
> **User story**: User stories are short, simple descriptions of a feature told from the perspective of the person who desires the new capability, usually a user or customer of the system. <sub>[[Mike Cohn](https://www.mountaingoatsoftware.com/agile/user-stories)]</sub>

> [!success]- Answer
> This user story is not written from the perspective of the user/customer.

> [!question] Exercise: Extract user stories from customer statement
> Bill wants you to build a Human Resource Management (HRM) system. He mentions that *the system will help employees to view their own leave balance *(The number of leave days not yet taken)**. What are the user stories you can extract from that statement?

> [!tip]- Hint
> Remember to follow the correct format when writing user stories.
>
> **User story format**: `As a {user type/role} I can {function} so that {benefit}`

> [!success]- Answer
> `As an employee, I can view my leave balance, so that I can know how many leave days I have left.`
>
> Note: the `{benefit}` part may vary as it is not specifically mentioned in the question.

### Details

**The `{benefit}` can be omitted** if it is obvious.

> [!note]
> As a user, I can login to the system ~~so that I can access my data~~

**Tip:** It is recommended to confirm there is a concrete benefit even if you omit it from the user story. If not, you could end up adding features that have no real benefit.

You can add more characteristics to the `{user role}` to provide more context to the user story.

> [!note]
> - As a ==forgetful== user, I can view a password hint, so that I can recall my password.
> - As an ==expert== user, I can tweak the underlying formatting tags of the document, so that I can format the document exactly as I need.

**You can write user stories at various levels**. High-level user stories, called ==*epics*== (or *themes*) cover bigger functionality. You can then break down these epics to multiple user stories of normal size.

> [!note]
> [Epic] As a lecturer, I can monitor student participation levels
>
> - As a lecturer, I can view the forum post count of each student so that I can identify the activity level of students in the forum
> - As a lecturer, I can view webcast view records of each student so that I can identify the students who did not view webcasts
> - As a lecturer, I can view file download statistics of each student so that I can identify the students who did not download lecture materials

**You can add *conditions of satisfaction* to a user story** to specify things that need to be true for the user story implementation to be accepted as ‘done’.

> [!note]
> *As a* lecturer, *I can* view the forum post count of each student *so that* I can identify the activity level of students in the forum.
>
> Conditions:
>
> ✓ Separate post count for each forum should be shown
> Total post count of a student should be shown
> ✓ The list should be sortable by student name and post count

**Other useful info that can be added to a user story** includes (but not limited to)

- Priority: how important the user story is
- Size: the estimated effort to implement the user story
- Urgency: how soon the feature is needed

#### Exercises

> [!question] Exercise: Correct statements about user stories
> Choose the correct statements
>
> - [ ] a. User stories are short and written in a formal notation.
> - [ ] b. User stories is another name for use cases.
> - [ ] c. User stories describes past experiences users had with similar systems. These are helpful in developing the new system.
> - [ ] d. User stories are not detailed enough to tell us exact details of the product.

> [!success]- Answer
> d
>
> Explanation: User stories are short and written in natural language, NOT in a formal language. They are used for estimation and scheduling purposes but do not contain enough details to form a complete system specification.

### Usage

**User stories capture user requirements in a way that is convenient for scoping *(i.e., which features to include in the product)*, estimation *(i.e., how much effort each feature will take)*, and scheduling *(i.e., when to deliver each feature)*.**

> [User stories] strongly shift the focus from writing about features to discussing them. In fact, these discussions are more important than whatever text is written. <sub>[Mike Cohn, MountainGoat Software [🔗](https://www.mountaingoatsoftware.com/agile/user-stories)]</sub>

**User stories differ from traditional requirements specifications *(e.g. a description of the requirements written in prose)* mainly in the level of detail.** User stories should only provide enough details to make a reasonably low risk estimate of how long the user story will take to implement. When the time comes to implement the user story, the developers will meet with the customer face-to-face to work out a more detailed description of the requirements. [more...]

**User stories can capture non-functional requirements too** because even NFRs must benefit some stakeholder.

> [!example] Example
> An example of an NFR captured as a user story:
>
> | As a/an ___, | I want to ___, | so that ___. |
> | --- | --- | --- |
> | impatient user | to be able to experience reasonable response time from the website while up to 1000 concurrent users are using it | I can use the app even when the traffic is at the maximum expected level |

Given their lightweight nature, **user stories are quite handy for recording requirements during early stages of requirements gathering**.

> [!note]
> ### A recipe for brainstorming user stories
>
> Given below is a possible *recipe* you can take when using user stories for early stages of requirement gathering.
>
> ****Step 0:**** **Clear your mind of preconceived product ideas**
>
> Even if you already have some idea of what your product will look/behave like in the end, clear your mind of those ideas. The product is the *solution*. At this point, we are still at the stage of figuring out the *problem* (i.e., user requirements). Let's try to get from the problem to the solution in a systematic way, one step at a time.
>
> ****Step 1:**** **Define the *target user* as a *persona*:**
>
> Decide your target user's profile (e.g. a student, office worker, programmer, salesperson) and work patterns (e.g. Does he work in groups or alone? Does he share his computer with others?). A clear understanding of the target user will help when deciding the importance of a user story. You can even narrow it down to a *persona*. Here is an example:
>
> > Jean is a university student studying in a non-IT field. She interacts with a lot of people due to her involvement in university clubs/societies. ...
>
> ****Step 2:**** **Define the *problem scope*:**
>
> Decide the exact problem you are going to solve for the target user. It is also useful to specify what related problems it will *not* solve so that the exact scope is clear.
>
> > ProductX helps Jean keep track of all her school contacts. It does not cover communicating with contacts.
>
> ****Step 3:**** **List *scenarios* to form a *narrative*:**
>
> Think of the various scenarios your target user is likely to go through as she uses your app. Following a chronological sequence as if you are telling a story might be helpful.
>
> > **A. First use:**
> >
> > 1. Jean gets to know about ProductX. She downloads it and launches it to check out what it can do.
> > 2. After playing around with the product for a bit, Jean wants to start using it for real.
> > 3. ...
> >
> > **B. Second use:** (Jean is still a beginner)
> >
> > 1. Jean launches ProductX. She wants to find ...
> > 2. ...
> >
> > **C. 10th use:** (Jean is a little bit familiar with the app)
> >
> > 1. ...
> >
> > **D. 100th use:** (Jean is an expert user)
> >
> > 1. Jean launches the app and does ... and ... followed by ... as per her usual habit.
> > 2. Jean feels some of the data in the app are no longer needed. She wants to get rid of them to reduce clutter.
> > 3.
>
> More examples that might apply to some products:
>
> > - Jean uses the app at the start of the day to ...
> > - Jean uses the app before going to sleep to ...
> > - Jean hasn't used the app for a while because she was on a three-month training programme. She is now back at work and wants to resume her daily use of the app.
> > - Jean moves to another company. Some of her clients come with her but some don't.
> > - Jean starts freelancing in her spare time. She wants to keep her freelancing clients separate from her other clients.
>
> ****Step 4:**** **List the user stories to support the scenarios:**
>
> Based on the scenarios, decide on the user stories you need to support. For example, based on the scenario 'A. First use', you might have user stories such as these:
>
> > - As a potential user exploring the app, I can see the app populated with sample data, so that I can easily see how the app will look like when it is in use.
> > - As a user ready to start using the app, I can purge all current data, so that I can get rid of sample/experimental data I used for exploring the app.
>
> To give another example, based on the scenario 'D. 100th use', you might have user stories such as these:
>
> > - As an expert user, I can create shortcuts for tasks, so that I can save time on frequently performed tasks.
> > - As a long-time user, I can archive/hide unused data, so that I am not distracted by irrelevant data.
>
> ==Do not 'evaluate' the value of user stories while brainstorming==. Reason: an important aspect of brainstorming is not judging the ideas generated.
>
> ****Other tips:****
>
> - **Don't be too hasty to discard 'unusual' user stories:** Those might make your product unique and stand out from the rest, at least for the target users.
> - **Don't go into too much detail:** For example, consider this user story: `As a user, I want to see a list of tasks that need my attention most at the present time, so that I pay attention to them first.` When discussing this user story, don't worry about what tasks should be considered 'needs my attention most at the present time'. Those details can be worked out later.
> - **Don't be biased by preconceived product ideas:** When you are at the stage of identifying user needs, clear your mind of ideas you have about what your end product will look like. That is, don't try to reverse-engineer a preconceived product idea into user stories.
> - **Don't discuss implementation details or whether you are actually going to implement it:** When gathering requirements, your decision is whether the user's need is important enough for you to want to fulfil it. Implementation details can be discussed later. If a user story turns out to be too difficult to implement later, you can always omit it from the implementation plan.

While use cases can be recorded on physical paper *(e.g. index cards or sticky notes)* in the initial stages, an online tool is more suitable for longer-term management of user stories, especially if the team is not co-located *(physically in the same location)*.

#### Resources

- [This article by Mike Cohn](https://www.mountaingoatsoftware.com/blog/non-functional-requirements-as-user-stories) from MountainGoatSoftware explains how to use user stories to capture NFRs.

---

## Use cases

### Introduction

> [!abstract] Definition
> **Use case**: A description of a set of sequences of actions, including variants, that a system performs to yield an observable result of value to an actor *(**Actor**: An actor (in a use case) is a role played by a user. An actor can be a human or another system. Actors are not part of the system; they reside outside the system.)* [ 📖 : uml-user-guide *(***The Unified Modeling Language User Guide***, 2e, G Booch, J Rumbaugh, and I Jacobson)*].

**A use case describes an *interaction between the user and the system* for a *specific functionality* of the system.**

> [!example] Example
> #### Example 1: 'transfer money' use case for an online banking system
>
> ```
> System: Online Banking System (OBS)
> Use case: UC23 - Transfer Money
> Actor: User
> MSS:
>   1. User chooses to transfer money.
>   2. OBS requests for details of the transfer.
>   3. User enters the requested details.
>   4. OBS requests for confirmation.
>   5. User confirms.
>   6. OBS transfers the money and displays the new account balance.
>   Use case ends.
> ```
>
> ```
> Extensions:
>   3a. OBS detects an error in the entered data.
>       3a1. OBS requests for the correct data.
>       3a2. User enters new data.
>       Steps 3a1-3a2 are repeated until the data entered are correct.
>       Use case resumes from step 4.
>
>   3b. User requests to effect the transfer in a future date.
>       3b1. OBS requests for confirmation.
>       3b2. User confirms future transfer.
>       Use case ends.
>
>   *a. At any time, User chooses to cancel the transfer.
>       *a1. OBS requests to confirm the cancellation.
>       *a2. User confirms the cancellation.
>       Use case ends.
> ```
>
> > [!note] Example 2: 'upload file' use case of an LMS
> > - System: A Learning Management System (LMS)
> > - Actor: Student
> > - Use Case: Upload file
> >   1. Student requests to upload file.
> >   2. LMS requests for the file location.
> >   3. Student specifies the file location.
> >   4. LMS uploads the file.

> [!note]
> ![ticketMachine](assets/specifyingRequirements/ticketMachine_d0f6d1.png)
>
> **UML includes a diagram type called use case diagrams that can illustrate use cases of a system visually**, providing a visual ‘table of contents’ of the use cases of a system.
>
> In the example on the right, note how use cases are shown as ovals and user roles relevant to each use case are shown as stick figures connected to the corresponding ovals.

**Use cases capture the *functional requirements* of a system.**

### Identifying

A use case is an interaction between a system and its *actors*.

**Actors in Use Cases**

> [!abstract] Definition
> **Actor**: An actor (in a use case) is a role played by a user. An actor can be a human or another system. Actors are not part of the system; they reside outside the system.

> [!example] Example
> Some example actors for a Learning Management System:
>
> - Actors: Guest, Student, Staff, Admin, ExamSys *(an exam management system)*, LibSys *(a library management system)*.

**A use case can involve multiple actors.**

> [!note]
> - Software System: LearnSys
> - Use case: UC01 Conduct Survey
> - Actors: ==Staff, Student==

**An actor can be involved in many use cases.**

> [!note]
> - Software System: LearnSys
> - Actor: Staff
> - Use cases: ==UC01 Conduct Survey, UC02 Set Up Course Schedule, UC03 Email Class, ...==

**A single person/system can play many roles.**

> [!note]
> - Software System: LearnSys
> - Person: ==a student==
> - Actors (or Roles): Student, Guest, Tutor

**Many persons/systems can play a single role.**

> [!note]
> - Software System: LearnSys
> - Actor (or role): Student
> - Persons that can play this role: ==undergraduate student, graduate student, a staff member doing a part-time course, exchange student==

**Use cases can be specified at *various levels of detail*.**

> [!example] Example
> Consider the three use cases given below. Clearly, (a) is at a higher level than (b) and (b) is at a higher level than (c).
>
> - System: LearnSys
> - Use cases: a. Conduct a survey b. Take the survey c. Answer survey question

**Tip:** While modeling user-system interactions,

- start with high level use cases and progressively work toward lower level use cases.
- be mindful of which level of detail you are working at and not to mix use cases of different levels.

#### Exercises

> [!question] Exercise: Use case diagram for a ticket vending machine
> Consider a simple movie ticket vending machine application. Every week, the theatre staff will enter the weekly schedule as well as ticket price for each show. A customer sees the schedule and the ticket price displayed at the machine. There is a slot to insert money, a keypad to enter a code for a movie, a code for the show time, and the number of tickets. A display shows the customer's balance inside the machine. A customer may choose to cancel a transaction before pressing the “buy” button. Printed tickets can be collected from a slot at the bottom of the machine. The machine also displays messages such as "Please enter more money”, “Request fewer tickets" or "SOLD OUT!”. Finally, a "Return Change" button allows the customer to get back his unspent money.
>
> **Draw a use case diagram for the above requirements.**

> [!success]- Answer
> ![ticketMachine](assets/specifyingRequirements/ticketMachine.png)
>
> Note that most of the details in the description are better given as part of the use case description rather than as low-level use cases in the diagram.

> [!question] Exercise: Use case diagram for QA system
> A software house wishes to automate its Quality Assurance division.
>
> The system is to be used by Testers, Programmers and System Administrators. Only an administrator can create new users and assign tasks to programmers. Any tester can create a bug report, as well as set the status of a bug report as ‘closed’. Only a programmer can set the state of a bug report to ‘fixed’, but a programmer cannot set the status of a bug report to ‘closed’. Each tester is assigned just one task at a time. A task involves testing of a particular component for a particular customer. Tester must document the bugs they find. Each bug is given a unique identifier. Other information recorded about the bug is component id, severity, date and time reported, programmer who is assigned to fix it, date fixed, date retested and date closed. The system keeps track of which bugs are assigned to which programmer at any given time. It should be able to generate reports on the number of bugs found, fixed and closed e.g. number of bugs per component and per customer; number of bugs found by a particular tester; number of bugs awaiting to be fixed; number of bugs awaiting to be retested; number of bugs awaiting to be assigned to programmers etc.
>
> **Develop a use case diagram to capture their requirements given below.**

> [!success]- Answer
> ![qaSystem](assets/specifyingRequirements/qaSystem.jpg)
>
> **Explanation**: The given description contains information not relevant to use case modeling. Furthermore, the description is not enough to complete the use case diagram. All these are realities of real projects. However, the process of trying to create this use case diagram prompts us to investigate issues such as:
>
> - Is ‘edit bug report’ a use case or is editing the bug report covered by other use cases such as those for setting the status of bug reports? If it is indeed a separate use case, who are the actors of that use case?
> - Does ‘assign task’ simply mean ‘assign bug report’ or are there other types of tasks?
> - There was some mention about Customers and Components. Does the system have to support use cases for creating and maintaining details about those entities? For example, should we have a ‘create customer record’ use case?
> - Which actors can perform the ‘generate report’ use case? Are reports generated automatically by the system at a specific time or generated ‘on demand’ when users request to view them? Do we have to treat different types of reports as different use cases (in case some types of reports are restricted to some types of users)? The above diagram assumes (just for illustration) that the report is generated on demand and only the system admin can generate any report.

### Details

**Writing use case steps**

**The main body of the use case is a sequence of steps that describes the interaction between the system and the actors.** Each step is given as a simple statement describing *who does what*.

> [!example] Example
> An example of the main body of a use case.
>
> 1. Student requests to upload file
> 2. LMS requests for the file location
> 3. Student specifies the file location
> 4. LMS uploads the file

**A use case describes only the externally visible behavior, not internal details, of a system** i.e., should minimize details that are not part of the interaction between the user and the system.

> [!example] Example
> This example use case step refers to a behavior not externally visible (i.e., user is not meant to be aware of).
>
> 1. LMS ==saves the file into the cache== and indicates success.

**A step gives the intention of the actor (not the mechanics).** That means UI details are usually omitted. The idea is to leave as much flexibility to the UI designer as possible. That is, the use case specification should be as general as possible (less specific) about the UI.

> [!example] Example
> The first example below is not a good use case step because it contains UI-specific details. The second one is better because it omits UI-specific details.
>
> **Bad** : User right-clicks the text box and chooses ‘clear’
>
> **Good** : User clears the input

A use case description can show loops too.

> [!example] Example
> An example of how you can show a loop:
>
> Software System: SquareGame
>
> Use case: UC02 *(Each use case can be given a unique identification for easier cross reference.)* - Play a Game
>
> Actors: Player (multiple players)
>
> MSS:
>
> 1. A Player starts the game.
> 2. SquareGame asks for player names.
> 3. Each Player enters his own name.
> 4. SquareGame shows the order of play.
> 5. SquareGame prompts for the current Player to throw a die.
> 6. Current Player adjusts the throw speed.
> 7. Current Player triggers the die throw.
> 8. SquareGame shows the face value of the die.
> 9. SquareGame moves the Player's piece accordingly. ==Steps 5-9 are repeated for each Player, and for as many rounds as required until a Player reaches the 100th square.==
> 10. SquareGame shows the Winner.
>
> Use case ends.

**The ==*Main Success Scenario (MSS)*== describes the most straightforward interaction for a given use case, which assumes that nothing goes wrong.** This is also called the *Basic Course of Action* or the *Main Flow of Events* of a use case.

> [!example] Example
> Note how the MSS in the example below assumes that all entered details are correct and ignores problems such as timeouts, network outages etc. For example, the MSS does not tell us what happens if the user enters incorrect data.
>
> System: Online Banking System (OBS)
>
> Use case: UC23 - Transfer Money
>
> Actor: User
>
> MSS:
>
> 1. User chooses to transfer money.
> 2. OBS requests for details of the transfer.
> 3. User enters the requested details.
> 4. OBS requests for confirmation.
> 5. OBS transfers the money and displays the new account balance.
>
> Use case ends.

**==*Extensions*== are "add-on"s to the MSS that describe *exceptional/alternative flow of events*.** They describe variations of the scenario that can happen if certain things are not as expected by the MSS. Extensions appear below the MSS.

> [!example] Example
> This example adds some extensions to the use case in the previous example.
>
> ```
> System: Online Banking System (OBS)
> Use case: UC23 - Transfer Money
> Actor: User
> MSS:
>   1. User chooses to transfer money.
>   2. OBS requests for details of the transfer.
>   3. User enters the requested details.
>   4. OBS requests for confirmation.
>   5. User confirms.
>   6. OBS transfers the money and displays the new account balance.
>   Use case ends.
> ```
>
> ```
> Extensions:
>   3a. OBS detects an error in the entered data.
>       3a1. OBS requests for the correct data.
>       3a2. User enters new data.
>       Steps 3a1-3a2 are repeated until the data entered are correct.
>       Use case resumes from step 4.
>
>   3b. User requests to effect the transfer in a future date.
>       3b1. OBS requests for confirmation.
>       3b2. User confirms future transfer.
>       Use case ends.
>
>   *a. At any time, User chooses to cancel the transfer.
>       *a1. OBS requests to confirm the cancellation.
>       *a2. User confirms the cancellation.
>       Use case ends.
>
>   *b. At any time, 120 seconds lapse without any input from the User.
>       *b1. OBS cancels the transfer.
>       *b2. OBS informs the User of the cancellation.
>       Use case ends.
> ```

Note that the numbering style is not a universal rule but a widely used convention. Based on that convention,

- either of the extensions marked `3a.` and `3b.` can happen just after step `3` of the MSS.
- the extension marked as `*a.` can happen at any step (hence, the `*`).

When separating extensions from the MSS, keep in mind that the **MSS should be self-contained**. That is, the MSS should give us a complete usage scenario.

Also note that it is not useful to mention events such as power failures or system crashes as extensions because the system cannot function beyond such catastrophic failures.

![extension](assets/specifyingRequirements/extension.png)

In use case diagrams you can use the `<<extend>>` arrows to show extensions. Note the direction of the arrow is from the extension to the use case it extends and the arrow uses a dashed line.

**A use case can ==include== another use case.** Underlined text is used to show an inclusion of a use case.

> [!example] Example
> This use case includes two other use cases, one in step 1 and one in step 2.
>
> - Software System: LearnSys
> - Use case: UC01 - Conduct Survey
> - Actors: Staff, Student
> - MSS:
>   1. Staff ==creates the survey (UC44)==.
>   2. Student ==completes the survey (UC50)==.
>   3. Staff views the survey results. Use case ends.

Inclusions are useful,

- when you don't want to clutter a use case with too many low-level steps.
- when a set of steps is repeated in multiple use cases.

You use a dotted arrow and an `<<include>>` annotation to show use case inclusions in a use case diagram. Note how the arrow direction is different from the `<<extend>>` arrows.

![inclusion](assets/specifyingRequirements/inclusion.png)

**==*Preconditions*== specify the specific state you expect the system to be in before the use case starts.**

> [!note]
> Software System: Online Banking System
>
> Use case: UC23 - Transfer Money
>
> Actor: User
> ==Preconditions: User is logged in==
>
> MSS:
>
> 1. User chooses to transfer money.
> 2. OBS requests for details for the transfer. ...

**==*Guarantees*== specify what the use case promises to give us at the end of its operation.**

> [!note]
> Software System: Online Banking System
>
> Use case: UC23 - Transfer Money
>
> Actor: User
>
> Preconditions: User is logged in.
> ==Guarantees:==
>
> - Money will be deducted from the source account only if the transfer to the destination account is successful.
> - The transfer will not result in the account balance going below the minimum balance required.
>
> MSS:
>
> 1. User chooses to transfer money.
> 2. OBS requests for details for the transfer. ...

#### Exercises

> [!question] Exercise: EZ-Link top-up use case
> Complete the following use case (MSS, extensions, etc.). Note that you should not blindly follow how the existing EZ-Link machine *(A type of a cash card topup machine)* operates because it will prevent you from designing a better system. You should consider all possible extensions without complicating the use case too much.
>
> > [!note]
> > - System: EZ-Link machine
> > - Use case: UC01 top-up EZ-Link card
> > - Actor: EZ-Link card user

> [!success]- Answer
> > [!note]
> > - System: EZ-Link machine (those found at MRTs)
> > - Use case: UC01 top-up EZ-Link card
> > - Actor: EZ-Link card user
> > - Preconditions: All hardware in working order.
> > - Guarantees: MSS → the card will be topped-up.
> > - MSS:
> >   1. User places the card on the reader.
> >   2. System displays card details and prompts for desired action.
> >   3. User selects top-up.
> >   4. System requests for top-up details (amount, payment option, receipt required?).
> >   5. User enters details.
> >   6. System processes cash payment (UC02) or NETS payment (UC03).
> >   7. System updates the card value.
> >   8. System indicates transaction as completed.
> >   9. If requested in step 5, system prints receipt.
> >   10. User removes the card.
> >   11. Use case ends.
> > - Extensions:
> >   1. *a. User removed card or other hardware error detected.
> >     1. *a1. System indicates the transaction has been aborted.
> >     2. Use case ends.
> >
> > Notes:
> >
> > - We assume that the only way to cancel a transaction is by removing the card.
> > - By not breaking step 4 into further steps, we avoid committing to a particular mechanism to enter data. For example, we are free to accept all data in one screen.
> > - In step 5, we assume that the input mechanism does not allow any incorrect data.
>
> > [!note]
> > - System: EZ-Link machine
> > - Use case: UC03 process NETS payment
> > - Actor: EZ-Link card user
> > - Preconditions: A transaction requiring payment is underway.
> > - Guarantees: MSS → Transaction amount is transferred from user account to EZ-Link company account.
> > - MSS:
> >   1. System requests to insert ATM card.
> >   2. User inserts the ATM card.
> >   3. System requests for PIN.
> >   4. User enters PIN.
> >   5. System reports success.
> >   6. Use case ends.
> > - Extensions:
> >   1. 2a. Unacceptable ATM card (damaged or inserted wrong side up).
> >     1. ...
> >   2. 4a. Wrong PIN.
> >     1. ...
> >   3. 4b. Insufficient funds.
> >     1. ...
> >   4. *a. Connection to the NETS gateway is disrupted.
> >     1. ...
> >
> > Note: UC02 can be written along similar lines.

> [!question] Exercise: LearnSys – reply to post use case
> Complete the following use case (MSS, extensions, etc.).
>
> > [!note]
> > - System: LearnSys (an online Learning Management System)
> > - Use case: UC01 reply to post in the forum
> > - Actor: Student

> [!success]- Answer
> > [!note]
> > - System: LearnSys
> > - Use case: UC01 reply to post in the forum
> > - Actor: Student
> > - Preconditions: Student is logged in and has permission to post in the forum. The post to which the Student replies already exists.
> > - MSS:
> >   1. Student chooses to reply to an existing post.
> >   2. LearnSys requests the user to enter post details.
> >   3. Student enters post details.
> >   4. Student submits the post.
> >   5. LearnSys displays the post.
> >   6. Use case ends.
> > - Extensions:
> >   1. *a. Internet connection goes down.
> >     1. ...
> >   2. *b. LearnSys times out.
> >     1. ...
> >   3. 3a. Student chooses to ‘preview’ the post.
> >     1. 3a1. LearnSys shows a preview.
> >     2. 3a2. User chooses to go back to editing.
> >     3. Use case resumes at step 3.
> >   4. 3b. Student chooses to attach picture/file.
> >     1. ...
> >   5. 3c. Student chooses to save the post as a draft.
> >     1. 3c1. LearnSys confirms draft has been saved.
> >     2. Use case ends.
> >   6. 3d. Student chooses to abort the operation.
> >     1. ...
> >   7. 4a. The post being replied to is deleted by the owner while the reply is being entered.
> >     1. ...
> >   8. 4b. Unacceptable data entered.
> >     1. ...

> [!question] Exercise: Parts of a use case description
> Which of these cannot appear as part of a use case description?
>
> - [ ] a. Use case identifier
> - [ ] b. Preconditions
> - [ ] c. Guarantees
> - [ ] d. References to another use case
> - [ ] e. Main Success Scenario
> - [ ] f. Performance requirements
> - [ ] g. Extensions
> - [ ] h. Inclusions

> [!success]- Answer
> (f)
>
> Explanation: Performance requirements are non-functional requirements. They are not captured in use cases.

> [!question] Exercise: What’s wrong with this use case?
> Identify problems with this use case description.
>
> - System: EZ-Link machine (those found at MRTs)
> - Use case: UC01 top-up EZ-Link card
> - Actor: EZ-Link card user
> - Preconditions: All hardware in working order.
> - Guarantees: If MSS completes at least until step 7, the card will be topped-up.
> - MSS:
>   1. User places the card on the reader.
>   2. System displays card details and prompts for desired action.
>   3. User selects top-up.
>   4. System requests for top-up details (amount, payment option, receipt required?).
>   5. User enters details.
>   6. System processes cash payment (UC02) or NETS payment (UC03).
>   7. System updates the card value.
>   8. System indicates transaction as completed.
>   9. If requested in step 5, system prints receipt.
>   10. User removes the card.
>   11. Use case ends.
> - Extensions:
>   1. *a. User removed card or other hardware error detected.
>     1. *a1. System indicates the transaction has been aborted.
>     2. Use case ends.
>
> - [ ] a. It does not consider ‘system crash’ scenario.
> - [ ] b. It does not contain enough UI details.
> - [ ] c. The extension given is in fact an inclusion.
> - [ ] d. No post conditions are given.
> - [ ] e. ‘Use case ends’ is duplicated.

> [!success]- Answer
> None.
>
> Explanation: Catastrophic failures such as ‘system crash’ need not be included in a use case. A use case is not supposed to contain UI details. Post conditions are optional. It is not a problem to have multiple exit points for a use case.

### Usage

**You can use actor generalization in use case diagrams** using a symbol similar to that of UML notation for inheritance.

> [!example] Example
> In this example, actor `Blogger` can do all the use cases the actor `Guest` can do, as a result of the actor generalization relationship given in the diagram.
>
> ![actorGeneralisation](assets/specifyingRequirements/actorGeneralisation.png)

**Tip:** Do not over-complicate use case diagrams by trying to include everything possible. A use case diagram is a brief summary of the use cases that is used as a starting point. Details of the use cases can be given in the use case descriptions.

**Some include ‘System’ as an actor to indicate that something is done by the system itself without being initiated by a user or an external system.**

> [!example] Example
> The diagram below can be used to indicate that the system generates daily reports at midnight.
>
> ![systemAsActor](assets/specifyingRequirements/systemAsActor.jpg)

However, others argue that only use cases providing value to an external user/system should be shown in the use case diagram. For example, they argue that `view daily report` should be the use case and `generate daily report` is not to be shown in the use case diagram because it is simply something the system has to do to support the `view daily report` use case.

You are recommended to follow the latter view (i.e., not to use System as a user). Limit use cases for modeling behaviors that involve an external actor.

**UML is not very specific about the text contents of a use case.** Hence, there are many styles for writing use cases. For example, the steps can be written as a continuous paragraph.

Use cases should be easy to read. Note that there is no strict rule about writing all details of all steps or a need to use all the elements of a use case.

**There are some advantages of documenting system requirements as use cases:**

- Because they use a simple notation and plain English descriptions, they are easy for users to understand and give feedback.
- They decouple user intention from mechanism (note that use cases should not include UI-specific details), allowing the system designers more freedom to optimize how a functionality is provided to a user.
- Identifying all possible extensions encourages us to consider all situations that a software product might face during its operation.
- Separating typical scenarios from special cases encourages us to optimize the typical scenarios.

**One of the main disadvantages of use cases is that they are not good for capturing requirements that do not involve a user interacting with the system.** Hence, they should not be used as the sole means to specify requirements.

#### Exercises

> [!question] Exercise: Advantages of use cases
> What are the advantages of using use cases (the textual form) for requirements modelling?
>
> - [ ] a. They can be fairly detailed but still natural enough for users to understand and give feedback.
> - [ ] b. The UI-independent nature of use case specification allows the system designers more freedom to decide how a functionality is provided to a user.
> - [ ] c. Extensions encourage us to consider all situations a software product might face during its operations.
> - [ ] d. They encourage us to identify and optimize the typical scenario of usage over exceptional usage scenarios.

> [!success]- Answer
> (a) (b) (c) (d)

> [!question] Exercise: Statements about use cases
> Which of these are correct?
>
> - [ ] a. Use cases are not very suitable for capturing non-functional requirements.
> - [ ] b. Use case diagrams are less detailed than textual use cases.
> - [ ] c. Use cases are better than user stories.
> - [ ] d. Use cases can be expressed at different levels of abstraction.

> [!success]- Answer
> (a)(b)(d)
>
> Explanation: It is not correct to say one format is better than the other. It depends on the context.

---

## Glossary

### What

> [!abstract] Definition
> **Glossary**: A glossary serves to ensure that *all stakeholders have a common understanding* of the noteworthy terms, abbreviations, acronyms etc.

> [!example] Example
> Here is a partial glossary from a variant of the *Snakes and Ladders* game:
>
> - Conditional square: A square that specifies a specific face value which a player has to throw before his/her piece can leave the square.
> - Normal square: a normal square does not have any conditions, snakes, or ladders in it.

---

## Supplementary requirements

### What

**A *supplementary requirements* section can be used to capture *requirements that do not fit elsewhere***. Typically, this is where most Non-Functional Requirements will be listed.
