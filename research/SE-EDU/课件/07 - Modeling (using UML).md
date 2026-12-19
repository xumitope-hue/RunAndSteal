---
title: "SE-EDU: Modeling (using UML)"
source: "https://se-education.org/se-book/modeling/index.html"
book: "Software Engineering for Self-Directed Learners (SE-EDU)"
---

> [!info] Source
> Converted from [SE-EDU: Software Engineering for Self-Directed Learners — Modeling (using UML)](https://se-education.org/se-book/modeling/index.html).

# Modeling

---

## Introduction

### What

**A *model* is a representation of something else.**

> [!example] Example
> A class diagram is a model that represents a software design.

**A *model* provides a simpler view of a complex entity because a model captures only a selected aspect.** This omission of some aspects implies models are abstractions.

> [!example] Example
> A class diagram captures the structure of the software design but not the behavior.

**Multiple models of the same entity may be needed to capture it fully.**

> [!example] Example
> In addition to a class diagram (or even multiple class diagrams), a number of other diagrams may be needed to capture various interesting aspects of the software.

### How

**In software development, models are useful in several ways:**

**a) To analyze a complex entity related to software development.**

> [!example] Example
> Some examples of using models for analysis:
>
> 1. Models of the problem domain *(i.e., the environment in which the software is expected to solve a problem)* can be built to aid the understanding of the problem to be solved.
> 2. When planning a software solution, models can be created to figure out how the solution is to be built. An architecture diagram is such a model.

**b) To communicate information among stakeholders.** Models can be used as a visual aid in discussions and documentation.

> [!example] Example
> Some examples of using models to communicate:
>
> 1. You can use an *architecture diagram* to explain the high-level design of the software to developers.
> 2. A business analyst can use a *use case diagram* to explain to the customer the functionality of the system.
> 3. A *class diagram* can be reverse-engineered from code so as to help explain the design of a component to a new developer.

**c) As a blueprint for creating software.** Models can be used as instructions for building software.

> [!example] Example
> Some examples of using models as blueprints:
>
> 1. A senior developer draws a class diagram to propose a design for an OOP software and passes it to a junior programmer to implement.
> 2. A software tool allows users to draw UML models using its interface and the tool automatically generates the code based on the model.

> [!note]
> > [!note] Model Driven Development **[extra]**
> > ***Model-driven development (MDD)*, also called *Model-driven engineering*, is an approach to software development that strives to exploit models as blueprints.** MDD uses models as primary engineering artifacts when developing software. That is, the system is first created in the form of models. After that, the models are converted to code using code-generation techniques (usually, automated or semi-automated, but can even involve manual translation from model to code). MDD requires the use of a very expressive modeling notation (graphical or otherwise), often specific to a given problem domain. It also requires sophisticated tools to generate code from models and maintain the link between models and the code. One advantage of MDD is that the same model can be used to create software for different platforms and different languages. MDD has a lot of promise, but it is still an emerging technology.
> >
> > Further reading:
> >
> > - [Martin Fowler's view on MDD](https://martinfowler.com/bliki/ModelDrivenSoftwareDevelopment.html) - TLDR: he is sceptical
> > - [5 types of Model Driven Software Development](http://www.theenterprisearchitect.eu/blog/2009/03/31/5-types-of-model-driven-software-development/) - A more optimistic view, although an old article

#### Exercises

> [!question] Exercise: Statements about models
> Choose the correct statements about models.
>
> - [ ] a. Models are abstractions.
> - [ ] b. Models can be used for communication.
> - [ ] c. Models can be used for analysis of a problem.
> - [ ] d. Generating models from code is useless.
> - [ ] e. Models can be used as blueprints for generating code.

> [!success]- Answer
> (a) (b) (c) (e)
>
> Explanation: Models generated from code can be used for understanding, analysing, and communicating about the code.

> [!question] Exercise: Explain usage of models in a class project
> Explain how models (e.g., UML diagrams) can be used in a class project.

> [!tip]- Hint
> Can models be useful in evaluating the design quality of a software written by students?

### UML models

> [!abstract] Definition
> [**Unified Modeling Language (UML)**](http://www.uml.org/#UML2.0) is a graphical notation to describe various aspects of a software system. UML is the brainchild of three software modeling specialists James Rumbaugh, Grady Booch and Ivar Jacobson (also known as the Three Amigos). Each of them had developed their own notation for modeling software systems before joining forces to create a unified modeling language (hence, the term ‘Unified’ in UML). UML is currently the most commonly used modeling notation used in the software industry.

The following diagram uses the class diagram notation to show the different types of UML diagrams.

> [!note]
> ![UML_diagrams_overview](assets/modeling/UML_diagrams_overview.svg)
> <sub>source:[https://en.wikipedia.org/](https://en.wikipedia.org/wiki/Unified_Modeling_Language)</sub>

---

## Modeling structures

### OO structures

An OO solution is basically a network of objects interacting with each other. Therefore, **it is useful to be able to model how the relevant objects are 'networked' together** inside a software i.e., how the objects are connected together.

> [!example] Example
> Given below is an illustration of some objects and how they are connected together. Note: the diagram uses an ad-hoc notation.
>
> ![objectsAdHoc](assets/modeling/objectsAdHoc.png)

Note that these **object structures within the same software can change over time**.

> [!example] Example
> Given below is how the object structure in the previous example could have looked like at a different time.
>
> ![objectsAdHoc2](assets/modeling/objectsAdHoc2.png)

However, object structures do not change at random; they change based on a set of rules set by the designer of that software. Those **rules that object structures need to follow can be illustrated as a *class structure*** i.e., a structure that exists among the relevant classes.

> [!example] Example
> Here is a class structure (drawn using an ad-hoc notation) that matches the object structures given in the previous two examples. For example, note how this class structure does not allow any connection between `Genre` objects and `Author` objects, a rule followed by the two object structures above.
>
> ![classesAdHoc](assets/modeling/classesAdHoc.png)

**UML *Object Diagrams* model object structures. UML *Class Diagrams* model class structures.**

> [!example] Example
> Here is an object diagram for the above example:
>
> ![objectDiagram](assets/modeling/objectDiagram.png)
>
> And here is the class diagram for it:
>
> ![classDiagram](assets/modeling/classDiagram.png)

### Class diagrams - basic

**Classes form the basis of class diagrams.**

#### UML Class Diagrams → Introduction → What

**UML *class diagrams* describe the structure (but not the behavior) of an OOP solution.** These are possibly the most often used diagrams in the industry and are an indispensable tool for an OO programmer.

> [!example] Example
> An example class diagram:
>
> ![classDiagramExample1](assets/modeling/classDiagramExample1.png)

#### UML Class Diagrams → Classes → What

The basic UML notations used to represent a *class*:

![basicNotation](assets/modeling/basicNotation.png)

> [!example] Example
> A `Table` class shown in UML notation:
>
> **Java**
>
> ![operations](assets/modeling/operations.png)
>
> **Python**
>
> ![76c0042ace6f4746fe7b0f3d2d585ec2](assets/modeling/76c0042ace6f4746fe7b0f3d2d585ec2.png)
>
> > [!note] The equivalent code
> > **Java**
> >
> > ```java
> > class Table {
> >
> >     Integer number;
> >     Chair[] chairs = null;
> >
> >     Integer getNumber() {
> >         // ...
> >     }
> >
> >     void setNumber(Integer n) {
> >         // ...
> >     }
> > }
> > ```
> >
> > **Python**
> >
> > ```python
> > class Table:
> >
> >   def __init__(self):
> >     self.number = 0
> >     self.chairs = []
> >
> >   def get_number(self):
> >     # ...
> >
> >   def set_number(self, n):
> >     # ...
> > ```

**The 'Operations' compartment and/or the 'Attributes' compartment may be omitted** if such details are not important for the task at hand. Similarly, *some* attributes/operations can be omitted if not relevant to the purpose of the diagram. 'Attributes' always appear above the 'Operations' compartment. All operations should be in one compartment rather than each operation in a separate compartment. Same goes for attributes.

> [!note]
> ![classes](assets/modeling/classes.png)

**The *visibility* of attributes and operations is used to indicate the level of access allowed for each attribute or operation.** The types of visibility and their exact meanings depend on the programming language used. Here are some common visibilities and how they are indicated in a class diagram:

- `+` : public
- `-` : private
- `#` : protected
- `~` : package private

> [!note] How visibilities map to programming language features
> | Visibility | Java | Python |
> | --- | --- | --- |
> | `-` private | `private` | at least two leading underscores (and at most one trailing underscores) in the name |
> | `#` protected | `protected` | one leading underscore in the name |
> | `+` public | `public` | all other cases |
> | `~` package private | default visibility | not applicable |

> [!example] Example
> `Table` class with visibilities shown:
>
> **Java**
>
> ![operationsVisibility](assets/modeling/operationsVisibility.png)
>
> **Python**
>
> ![1410ea6b2ad07b8eb4795f97d3ac641e](assets/modeling/1410ea6b2ad07b8eb4795f97d3ac641e.png)
>
> > [!note] The equivalent code
> > **Java**
> >
> > ```java
> > class Table {
> >
> >     private Integer number;
> >     private Chair[] chairs = null;
> >
> >     public Integer getNumber() {
> >         //...
> >     }
> >
> >     public void setNumber(Integer n) {
> >         //...
> >     }
> > }
> > ```
> >
> > **Python**
> >
> > ```python
> > class Table:
> >
> >   def __init__(self):
> >     self.__number = 0
> >     self.__chairs = []
> >
> >   def get_number(self):
> >     # ...
> >
> >   def set_number(self, n):
> >     # ...
> > ```

> [!warning] Warning
> **There is no *default* visibility** in UML. If a class diagram does not show the visibility of a member *(i.e., an attribute or an operation)*, it simply means the *visibility is unspecified* (for reasons such as the visibility not being decided yet or it being not important to the purpose of the diagram).

**Java**

**Generic classes can be shown as given below**. The notation format is shown on the left, followed by two examples.

![generic](assets/modeling/generic.png)

#### Exercises

> [!question] Exercise: Which classes are correct?
> Which of these follow the correct UML notation?
>
> ![chooseNotation](assets/modeling/chooseNotation.jpg)
>
> - [ ] 1
> - [ ] 2
> - [ ] 3
> - [ ] 4
> - [ ] 5

> [!success]- Answer
> 1. Incorrect: *Attributes* compartment should be above the *Methods* compartment.
> 2. Incorrect: All attributes should be inside the same compartment.
> 3. Correct
> 4. Correct: Both *Attributes* and *Methods* compartments can be omitted.
> 5. Correct: The *Attributes* and *Methods* compartments can be empty.

> [!question] Exercise: Draw Car class
> Draw a UML diagram to represent the `Car` class as given below. Include visibilities.
>
> **Java**
>
> ```java
> class Car {
>
>     Engine engine;
>     private List<Wheel> wheels = null;
>     public String model;
>
>     public void drive(int speed) {
>         move(speed);
>     }
>
>     private void move(int speed) {
>         ...
>     }
> }
> ```
>
> **Python**
>
> **Tip:** You may omit `self` from method signatures in the class diagram.
>
> ```python
> class Car:
>
>   def __init__(self, model):
>     self._engine = None # type: Engine
>     self.__wheels = []  # type: a list of Wheel objects
>     self.model = model  # type: string
>
>     def drive(self, speed): # speed is an int
>       self.move(speed)
>
>     def __move(self, speed):
>       pass
> ```

#### UML Class Diagrams → Class-Level Members → What

In UML class diagrams, **underlines denote class-level attributes and methods.**

> [!example] Example
> In the class diagram below, the `totalStudents` attribute and the `getTotalStudents` method are class-level.
>
> ![student](assets/modeling/student.png)

***Associations* are the main connections among the classes in a class diagram.**

#### OOP Associations → What

Objects in an OO solution need to be connected to each other to form a network so that they can interact with each other. Such **connections between objects are called *associations*.**

> [!example] Example
> Suppose an OOP program for managing a learning management system creates an object structure to represent the related objects. In that object structure you can expect to have associations between a `Course` object that represents a specific course and `Student` objects that represent students taking that course.

**Associations in an object structure can change over time**.

> [!example] Example
> To continue the previous example, the associations between a `Course` object and `Student` objects can change as students enroll in the course or drop the course over time.

**Associations among objects can be generalized as associations between the corresponding classes too.**

> [!example] Example
> In our example, as some `Course` objects can have associations with some `Student` objects, you can view it as an association between the `Course` class and the `Student` class.

#### Implementing associations

**You use instance level variables to implement associations.**

> [!example] Example
> In our example, the `Course` class can have a `students` variable to keeps track of students associated with a particular course.

#### UML Class Diagrams → Associations → What

You should use a solid line to show an association between two classes.

![notation](assets/modeling/notation_9a2be1.png)

> [!example] Example
> This example shows an association between the `Admin` class and the `Student` class:
>
> ![example](assets/modeling/example_26b88c.png)

#### UML Class Diagrams → Associations as Attributes

**An association can be shown as an attribute instead of a line.**

Association multiplicities and the default value can be shown as part of the attribute using the following notation. Both are optional.

`name: type [multiplicity] = default value`

> [!example] Example
> The diagram below depicts a multi-player *Square Game* being played on a board comprising of 100 squares. Each of the squares may be occupied with any number of pieces, each belonging to a certain player.
>
> A `Piece` may or may not be on a `Square`. Note how that association can be replaced by an `isOn` attribute of the `Piece` class. The `isOn` attribute can either be `null` or hold a reference to a `Square` object, matching the `0..1` multiplicity of the association it replaces. The default value is `null`.
>
> ![squareMultiplicity](assets/modeling/squareMultiplicity.png)
>
> The association that a `Board` has 100 `Square`s can be shown in either of these two ways:
>
> ![board](assets/modeling/board.png)

Show each association as **either an attribute or a line but not both**. A line is preferred as it is easier to spot.

> [!example] Example
> Diagram (a) given below shows the 'author' association between the `Book` class and the `Person` class as a line while (b) shows the same association as an attribute in the `Book` class. Both are correct and the two are equivalent. But (c) is not correct as it uses both a line and an attribute to show the same association.
>
> ✓ (a) ![cd-BookAuthor1](assets/modeling/cd-BookAuthor1.png)
>
> ✓ (b) ![cd-BookAuthor2](assets/modeling/cd-BookAuthor2.png)
>
> ✗ (c) ![cd-BookAuthor3](assets/modeling/cd-BookAuthor3.png)

The most basic class diagram is a bunch of classes with some solid lines among them to represent associations, such as this one.

> [!example] Example
> An example class diagram showing associations between classes.
>
> ![ageListCalculatorPersonMinimal](assets/modeling/ageListCalculatorPersonMinimal.png)

In addition, **associations can show additional decorations such as *association labels*, *association roles*, *multiplicity* and *navigability*** to add more information to a class diagram.

#### UML Class Diagrams → Associations → Labels

***Association labels* describe the meaning of the association.** The arrow head indicates the direction in which the label is to be read.

![notation](assets/modeling/notation_d3821e.png)

> [!example] Example
> In this example, the same association is described using two different labels.
>
> ![adminStudent](assets/modeling/adminStudent.png)
>
> - Diagram on the left: `Admin` class is associated with `Student` class because an `Admin` object *uses* a `Student` object.
> - Diagram on the right: `Admin` class is associated with `Student` class because a `Student` object is *used by* an `Admin` object.

#### UML Class Diagrams → Associations → Roles

***Association Role* are used to indicate the role played by the classes in the association.**

![notation](assets/modeling/notation_9b6d6e.png)

> [!example] Example
> This association represents a marriage between a `Man` object and a `Woman` object. The respective roles played by objects of these two classes are `husband` and `wife`.
>
> ![husbandWife](assets/modeling/husbandWife.png)
>
> Note how the variable names match closely with the association roles.
>
> **Java**
>
> ```java
> class Man {
>     Woman wife;
> }
>
> class Woman {
>     Man husband;
> }
> ```
>
> **Python**
>
> ```python
> class Man:
>   def __init__(self):
>     self.wife = None # a Woman object
>
> class Woman:
>    def __init__(self):
>      self.husband = None # a Man object
> ```

> [!example] Example
> The role of `Student` objects in this association is `charges` (i.e., Admin is in charge of students)
>
> ![adminStudent](assets/modeling/adminStudent_e9dc75.png)
>
> **Java**
>
> ```java
> class Admin {
>     List<Student> charges;
> }
> ```
>
> **Python**
>
> ```python
> class Admin:
>   def __init__(self):
>     self.charges = [] # list of Student objects
> ```

Association roles are optional to show. They are particularly useful for differentiating among multiple associations between the same two classes.

> [!example] Example
> In each the three associations between the `Flight` class and the `Airport` class given below, the `Airport` class plays a different role.
>
> ![flightAirport](assets/modeling/flightAirport.png)

#### OOP Associations → Navigability

When two classes are linked by an association, it does not necessarily mean both objects taking part in an instance of the association *knows about* (i.e., has a reference to) each other. **The concept of *navigability* tells us if an object taking part in association knows about the other.** In other words, it tells us if we can 'navigate' from the one object to the other in a given direction -- because if the object 'knows' about the other, it has a reference to the other object, and we can use that reference to 'navigate to' (i.e., access) that other object.

**Navigability can be *unidirectional* or *bidirectional***. Suppose there is an association between the classes `Box` and `Rope`, and the `Box` object `b` and the `Rope` object `r` is taking part in one instance of that association.

- **Unidirectional**: If the navigability is from `Box` to `Rope`, `b` will have a reference to `r` but `r` will not have a reference to `b`. That is, one can *navigate* from `b` to `r` using the `b`'s object reference of `r` (but not in the other direction). Similarly, if the navigability is in the other direction, `r` will have a reference to `b` but `b` will not have a reference to `r`.
- **Bidirectional**: `b` will have a reference to `r` and `r` will have a reference to `b` i.e., the two objects will be pointing to each other for the same single instance of the association.

Note that two unidirectional associations in opposite directions do not add up to a single bidirectional association.

> [!example] Example
> In the code below, there is a bidirectional association between the `Person` class and the `Cat` class i.e., if `Person` `p` is the owner of the `Cat` `c`, `p` it will result in `p` and `c` having references to each other.
>
> **Java**
>
> ```java
> class Person {
>     Cat pet;
>     //...
> }
>
> class Cat{
>     Person owner;
>     //...
> }
> ```
>
> **Python**
>
> ```python
> class Person:
>
>   def __init__(self):
>     self.pet = None  # a Cat object
>
>
> class Cat:
>
>   def __init__(self):
>     self.owner = None  # a Person object
> ```
>
> The code below has two unidirectional associations between the `Person` class and the `Cat` class (in opposite directions). Because the breeder is not necessarily the same person keeping the cat as a pet, they are two separate associations, not a bidirectional association.
>
> **Java**
>
> ```java
> class Person {
>     Cat pet;
>     //...
> }
>
> class Cat{
>     Person breeder;
>     //...
> }
> ```
>
> **Python**
>
> ```python
> class Person:
>
>   def __init__(self):
>     self.pet = None  # a Cat object
>
>
> class Cat:
>
>   def __init__(self):
>     self.breeder = None  # a Person object
> ```

#### UML Class Diagrams → Associations → Navigability

**Use arrowheads to indicate the navigability of an association.**

> [!example] Example
> In this example, the navigability is unidirectional, and is from the `Logic` class to the `Minefield` class. That means if a `Logic` object `L` is associated with a `Minefield` object `M`, `L` has a reference to `M` but `M` doesn't have a reference to `L`.
>
> ![logicMinefield](assets/modeling/logicMinefield_f00eec.png)
>
> **Java**
>
> ```java
> class Logic {
>     Minefield minefield;
>     // ...
> }
>
> class Minefield {
>     //...
> }
> ```
>
> **Python**
>
> ```python
> class Logic:
>
>   def __init__(self):
>     self.minefield = None
>
>   # ...
>
>
> class Minefield:
>   # ...
> ```
>
> Here is an example of a bidirectional navigability; i.e., if a `Dog` object `d` is associated with a `Man` object `m`, `d` has a reference to `m` and `m` has a reference to `d`.
>
> ![manDog](assets/modeling/manDog.png)
>
> **Java**
>
> ```java
> class Dog {
>     Man man;
>     // ...
> }
>
> class Man {
>     Dog dog;
>     // ...
> }
> ```
>
> **Python**
>
> ```python
> class Dog:
>
>   def __init__(self):
>     self.man = None
>
>   # ...
>
>
> class Man:
>   def __init__(self):
>     self.dog = None
>
>   # ...
> ```

> [!info] Info
> **The arrowhead (not the entire arrow) denotes the navigability.** The line denotes the association, as before. So, the navigability (i.e., the arrowhead) is an extra annotation added to an association line.
>
> For example, both diagrams below show an association between `Foo` and `Bar`. But the one on the right shows the navigability as well.
>
> ![withAndwithoutNavigability](assets/modeling/withAndwithoutNavigability.png)

**Navigability can be shown in class diagrams as well as object diagrams**.

> [!example] Example
> According to this object diagram, the given `Logic` object is associated with and aware of two `MineField` objects.
>
> ![logicMinefieldObjects](assets/modeling/logicMinefieldObjects.png)

#### Exercises

> [!question] Exercise: What does the navigability given by this diagram mean?
> ![unitItem](assets/modeling/unitItem_d16c08.png)
>
> - a. A `Unit` object knows about the `Item` object it is linked to
> - b. An `Item` object knows about the `Unit` object it is linked to
> - c. Depends on the programming language

> [!success]- Answer
> (a)
>
> Explanation: The diagram indicates that the `Unit` object should know about the `Item` object. In the implementation, the `Unit` object will hold an `Item` object in one of its variables.

#### OOP Associations → Multiplicity

***Multiplicity* is the aspect of an OOP solution that dictates how many objects take part in each association.**

> [!example] Example
> The multiplicity of the association between `Course` objects and `Student` objects tells you how many `Course` objects can be associated with one `Student` object and vice versa.

#### Implementing multiplicity

**A normal instance-level variable gives us a `0..1` multiplicity** (also called *optional associations*) because a variable can hold a reference to a single object or `null`.

> [!example] Example
> In the code below, the `Logic` class has a variable that can hold `0..1` i.e., zero or one `Minefield` objects.
>
> **Java**
>
> ```java
> class Logic {
>     Minefield minefield;
>     // ...
> }
>
> class Minefield {
>     //...
> }
> ```
>
> **Python**
>
> ```python
> class Logic:
>
>   def __init__(self):
>     self.minefield = None
>
>   # ...
>
>
> class Minefield:
>   # ...
> ```

**A variable can be used to implement a `1` multiplicity too** (also called *compulsory associations*).

> [!example] Example
> **Java**
>
> In the code below, the `Logic` class will always have a `ConfigGenerator` object, provided the variable is not set to `null` at some point.
>
> ```java
> class Logic {
>     ConfigGenerator cg = new ConfigGenerator();
>     ...
> }
> ```
>
> **Python**
>
> In the `Logic` class, ensure there is a variable that refers to a `ConfigGenerator` object.

**To implement other multiplicities, choose a suitable data structure** such as Arrays, ArrayLists, HashMaps, Sets, etc.

> [!example] Example
> **Java**
>
> This code uses a two-dimensional array to implement a 1-to-many association from the `Minefield` to `Cell`.
>
> ```java
> class Minefield {
>     Cell[][] cell;
>     //...
> }
> ```
>
> **Python**
>
> ```python
> class Minefield:
>
>   def __init__(self):
>     self.cells = {1:[], 2:[], 3:[]}
> ```

#### UML Class Diagrams → Associations → Multiplicity

![notation](assets/modeling/notation_d0b704.png)

Commonly used multiplicities:

- `0..1` : *optional*, can be linked to 0 or 1 objects.
- `1` : *compulsory*, must be linked to one object at all times.
- `*` : can be linked to 0 or more objects.
- `n..m` : the number of linked objects must be within `n` to `m` inclusive e.g., `2..5`, `1..*` (one or more), `*..5` (up to five)

> [!example] Example
> In the diagram below, an `Admin` object administers (is in charge of) any number of students but a `Student` object must always be under the charge of exactly one `Admin` object.
>
> ![adminStudent](assets/modeling/adminStudent_489aa5.png)

> [!example] Example
> In the diagram below,
>
> - Each student must be supervised by exactly one professor. i.e., There cannot be a student who doesn't have a supervisor or has multiple supervisors.
> - A professor cannot supervise more than 5 students but can have no students to supervise.
> - An admin can handle any number of professors and any number of students, including none.
> - A professor/student can be handled by any number of admins, including none.
>
> ![adminProfessorStudent](assets/modeling/adminProfessorStudent.png)

> [!warning] Warning
> **There is no *default* multiplicity** in UML. If a class diagram does not show the multiplicity of an association, it simply means the *multiplicity is unspecified*.

#### Exercises

> [!question] Exercise: Which statement agrees with the multiplicity shown in this diagram?
> ![unitItem](assets/modeling/unitItem.png)
>
> - [ ] a. A `Unit` object can be linked to any number of `Item` objects.
> - [ ] b. An `Item` object must be linked to 1, 2, 3 or 4 `Unit` objects.
> - [ ] c. A `Unit` object must be linked to 1, 2, 3, or 4 `Item` objects.
> - [ ] d. A `Item` object can be linked to 0 or more `Unit` objects.

> [!success]- Answer
> (c)(d)

> [!example] Example
> Here is the same class diagram shown earlier but with some additional information included:
>
> ![ageListCalculatorPerson](assets/modeling/ageListCalculatorPerson.png)

#### Exercises

> [!question] Exercise: Which association notations are shown?
> Which association notations are shown in this diagram?
>
> ![professorStudent](assets/modeling/professorStudent.png)
>
> - [ ] a. association labels
> - [ ] b. association roles
> - [ ] c. association multiplicity

> [!success]- Answer
> (a) (b) (c)
>
> Explanation: '1’ is a *multiplicity*, ‘mentored by’ is a *label*, and ‘mentor’ is a *role*.

> [!question] Exercise: Explain Class Diagram
> Explain the associations, navigabilities, and multiplicities in the class diagram below:
>
> ![typicalClasssStructure](assets/modeling/typicalClasssStructure.png)

> [!question] Exercise: Draw Class Diagram for Box etc.
> Draw a class diagram for the code below. Show the attributes, methods, associations, navigabilities, and multiplicities.
>
> ```java
> class Box {
>     private Item[] parts = new Item[10];
>     private Item spareItem;
>     private Lid lid; // lid of this box
>     private Box outerBox;
>
>     public void open() {
>         // ...
>     }
> }
> ```
>
> ```java
> class Item {
>     public static int totalItems;
> }
> ```
>
> ```java
> class Lid {
>     Box box; // the box for which this is the lid
> }
> ```

### Adding more info to UML models

**UML notes can be used to add more info to any UML model.**

#### UML → Notes

### Notes

**UML notes can augment UML diagrams with additional information.** These notes can be shown connected to a particular element in the diagram or can be shown without a connection. The diagram below shows examples of both.

> [!example] Example
> ![adminProfessor](assets/modeling/adminProfessor.png)

### Class diagrams - intermediate

**A class diagram can also show different types of relationships between classes: inheritance, compositions, aggregations, dependencies.**

#### Modeling inheritance

#### OOP → Inheritance → What

**The OOP concept *Inheritance* allows you to define a new class based on an existing class.**

> [!example] Example
> For example, you can use inheritance to define an `EvaluationReport` class based on an existing `Report` class so that the `EvaluationReport` class does not have to duplicate data/behaviors that are already implemented in the `Report` class. The `EvaluationReport` can inherit the `wordCount` attribute and the `print()` method from the *base class* `Report`.

- Other names for Base class: *Parent* class, *Superclass*
- Other names for Derived class: *Child* class, *Subclass*, *Extended* class

**A superclass is said to be *more general* than the subclass.** Conversely, a subclass is said to be more *specialized* than the superclass.

**Applying inheritance on a group of similar classes can result in the common parts among classes being extracted into more general classes.**

> [!example] Example
> `Man` and `Woman` behave the same way for certain things. However, the two classes cannot be simply replaced with a more general class `Person` because of the need to distinguish between `Man` and `Woman` for certain other things. A solution is to add the `Person` class as a superclass (to contain the code common to men and women) and let `Man` and `Woman` inherit from `Person` class.

**Inheritance implies the derived class can be considered as a *subtype* of the base class (and the base class is a *super-type* of the derived class), resulting in an *is a* relationship.**

Inheritance does not necessarily mean a subtype relationship exists. However, the two often go hand-in-hand. For simplicity, at this point let us assume inheritance implies a subtype relationship.

> [!example] Example
> To continue the previous example,
>
> - `Woman` *is a* `Person`
> - `Man` *is a* `Person`

**Inheritance relationships through a chain of classes can result in inheritance *hierarchies* (aka inheritance *trees*).**

> [!example] Example
> Two inheritance hierarchies/trees are given below. Note that the triangle points to the parent class. Observe how the `Parrot` *is a* `Bird` as well as it *is an* `Animal`.
>
> ![inheritanceTreesExamples](assets/modeling/inheritanceTreesExamples.png)

***Multiple Inheritance* is when a class inherits *directly* from multiple classes.** Multiple inheritance among classes is allowed in some languages (e.g., Python, C++) but not in other languages (e.g., Java, C#).

> [!example] Example
> The `Honey` class inherits from the `Food` class *and* the `Medicine` class because honey can be consumed as a food as well as a medicine (in some oriental medicine practices). Similarly, a `Car` is a `Vehicle`, an `Asset` and a `Liability`.
>
> ![multipleInheritanceExamples](assets/modeling/multipleInheritanceExamples.png)

#### Exercises

> [!question] Exercise: Which statements are correct?
> Which of these are correct?
>
> - [ ] a. Superclass is more general than the subclass.
> - [ ] b. Child class is more specialized than the parent class.
> - [ ] c. A class can inherit behavior from its ancestor classes (ancestor classes = classes above it in the inheritance hierarchy).
> - [ ] d. Code reuse can be one benefit of inheritance.
> - [ ] e. A change to the superclass will not affect its subclasses.

> [!success]- Answer
> (a) (b) (c) (d)
>
> Explanation: (e) is incorrect. Because subclasses inherit behavior from the superclass, any changes to the superclass could affect subclasses.

#### UML → Class Diagrams → Inheritance → What

You can use a triangle and a solid line (not to be confused with an arrow) to indicate class inheritance.

Notation:

![notation](assets/modeling/notation_67983e.png)

> [!example] Example
> Examples: The `Car` class *inherits* from the `Vehicle` class. The `Cat` and `Dog` classes *inherit* from the `Pet` class.
>
> ![examples](assets/modeling/examples.png)

**It does not matter whether the triangle is filled or empty.**

**Java**

> [!example] Example
> Here's an example that combines inheritance with generics:
>
> ```java
> class Foo<T> {
> }
>
> class Bar<T> extends Foo<T> {
> }
>
> class Goo extends Foo<String> {
> }
> ```
>
> ![cd-inheritance-and-generics](assets/modeling/cd-inheritance-and-generics.png)

#### Modeling composition

#### OOP → Associations → Composition

**A composition is an association that represents a strong *whole-part* relationship.**

> [!example] Example
> A `Board` (used for playing board games) consists of `Square` objects.

**Composition implies**,

1. **when the *whole* is destroyed, *parts* are destroyed too** i.e., the *part* cannot exist without being attached to a *whole*.
2. **there cannot be cyclical links**.

> [!example] Example
> The ‘sub-folder’ association between `Folder` objects is a composition type association. Consider the case of `Folder` object `subF` is a sub-folder of `Folder` object `F`. In this case,
>
> 1. if `F` is deleted, `subF` will be deleted with it.
> 2. `F` cannot be a sub-folder of `subF` (i.e., no cyclical 'sub-folder' association between the two objects).

**Whether a relationship is a composition can depend on the context**.

> [!example] Example
> Is the relationship between `Email` and `EmailSubject` composition? That is, is the email subject *part* of an email to the extent that an email subject cannot exist without an email?
>
> - When modeling an application that sends emails, the answer is 'yes'.
> - When modeling an application that gather analytics about email traffic, the answer may be 'no' (e.g., the application might collect just the email subjects for text analysis).

**A common use of composition is when parts of a big class are carved out as smaller classes** for the ease of managing the internal design. In such cases, the classes extracted out still act as *parts* of the bigger class and the outside world has no business knowing about them.

***Cascading deletion* alone is not sufficient for composition.** Suppose there is a design in which `Person` objects are attached to `Task` objects and the former get deleted whenever the latter is deleted. This fact alone does not mean there is a composition relationship between the two classes. For it to be composition, a `Person` must be an integral *part* of a `Task` in the context of that association, at the concept level (not simply at implementation level).

**Identifying and keeping track of composition relationships in the design has benefits** such as helping to maintain the data integrity of the system. For example, when you know that a certain relationship is a composition, you can take extra care in your implementation to ensure that when the *whole* object is deleted, all its *parts* are deleted too.

#### Implementing composition

**Composition is implemented using a normal variable.** If correctly implemented, the ‘part’ object will be deleted when the ‘whole’ object is deleted. Ideally, the ‘part’ object may not even be visible to clients of the ‘whole’ object.

> [!example] Example
> Here is one way to implement the composition between `Email` and `Subject`:
>
> **Java**
>
> ```java
> class Email {
>     private Subject subject;
>   ...
> }
> ```
>
> **Python**
>
> ```python
> class Email:
>
>   def __init__(self):
>     self.__subject = Subject()
> ```
>
> In this code, the `Email` has a composition type relationship with the `Subject` class, in the sense that the subject is part of the email.

#### UML → Class Diagrams → Composition → What

**UML uses a solid diamond symbol to denote composition.**

Notation:

![notation](assets/modeling/notation_8fcfbc.png)

> [!example] Example
> A `Book` is *composed* of `Chapter` objects. As a result, when the `Book` object is destroyed, its `Chapter` objects are destroyed too.
>
> ![bookChapter](assets/modeling/bookChapter.png)

#### Modeling aggregation

#### OOP → Associations → Aggregation

***Aggregation* represents a *container-contained* relationship.** It is a weaker relationship than composition.

> [!example] Example
> `SportsClub` can act as a *container* for `Person` objects who are members of the club. `Person` objects can survive without a `SportsClub` object.

#### Implementing aggregation

Implementation is similar to that of composition except the *containee* object can exist even after the *container* object is deleted.

> [!example] Example
> In the code below, there is an aggregation association between the `Team` class and the `Person` class in that a `Team` contains a `Person` object who is the leader of the team.
>
> **Java**
>
> ```java
> class Team {
>     Person leader;
>     ...
>     void setLeader(Person p) {
>         leader = p;
>     }
> }
> ```
>
> **Python**
>
> ```python
> class Team:
>
>   def __init__(self):
>     self.__leader = None
>
>   def set_leader(self, person):
>     self.__leader = person
> ```

#### UML → Class Diagrams → Aggregation → What

**UML uses a hollow diamond to indicate an aggregation.**

Notation:

![notation](assets/modeling/notation_954ec5.png)

> [!example] Example
> ![clubPerson](assets/modeling/clubPerson.png)

> [!tip] Tip
> **Aggregation vs Composition**
>
> **Tip:** The distinction between composition (◆) and aggregation (◇) is rather blurred. Martin Fowler’s famous book *UML Distilled* advocates omitting the aggregation symbol altogether because using it adds more confusion than clarity.

#### Exercises

> [!question] Exercise: Which one is not recommended to use?
> Which one of these is not recommended to use in UML diagrams because it adds more confusion than clarity?
>
> - a. Composition symbol
> - b. Aggregation symbol

> [!success]- Answer
> (b)

#### Modeling dependencies

#### OOP → Associations → Dependencies

In the context of OOP associations, **a *dependency* is a need for one class to depend on another without having a direct association in the same direction.** Reason for the exclusion: If there is an association from class `Foo` to class `Bar` (i.e., navigable from `Foo` to `Bar`), that means `Foo` is *obviously* dependent on `Bar` and hence there is no point in mentioning *dependency* specifically. In other words, we are specifically focusing on *non-obvious* dependencies here. One cause of such dependencies is interactions between objects that do not have a long-term link between them.

> [!example] Example
> A `Course` class can have a dependency on a `Registrar` class because the `Course` class needs to refer to the `Registrar` class to obtain the maximum number of students it can support (e.g., `Registrar.MAX_COURSE_CAPACITY`).

> [!example] Example
> In the code below, `Foo` has a dependency on `Bar` but it is not an association because it is only a transient *(temporary)* interaction and there is no long term relationship between a `Foo` object and a `Bar` object. i.e., the `Foo` object does not keep the `Bar` object it receives as a parameter.
>
> **Java**
>
> ```java
> class Foo {
>
>     int calculate(Bar bar) {
>         return bar.getValue();
>     }
> }
>
> class Bar {
>     int value;
>
>     int getValue() {
>         return value;
>     }
> }
> ```
>
> **Python**
>
> ```python
> class Foo:
>
>     def calculate(self, bar):
>         return bar.value;
>
> class Bar:
>
>     def __init__(self, value):
>       self.value = value
> ```

#### UML → Class Diagrams → Dependencies → What

**UML uses a dashed arrow to show dependencies.**

![notation](assets/modeling/notation_0005a6.png)

> [!example] Example
> Two examples of dependencies:
>
> ![examples](assets/modeling/examples_1c33d7.png)

**Dependencies vs associations:**

- An association is a relationship resulting from one object keeping a reference to another object (i.e., storing an object in an instance variable). While such a relationship forms a *dependency*, we need not show that as a dependency arrow in the class diagram if the association is already indicated in the diagram. That is, showing a dependency arrow does not add any value to the diagram. Similarly, an inheritance results in a dependency from the child class to the parent class but we don't show it as a dependency arrow either, for the same reason as above.
- **Use a dependency arrow to indicate a dependency only if that dependency is not already captured by the diagram in another way** (for instance, as an association or an inheritance) e.g., class `Foo` accessing a constant in `Bar` but there is no association/inheritance from `Foo` to `Bar`.

**A class diagram can also show different types of class-like entities:**

#### Modeling enumerations

#### OOP → Classes → Enumerations

**An *Enumeration* is a fixed set of values that can be considered as a data type.** An enumeration is often useful when using a regular data type such as `int` or `String` would allow invalid values to be assigned to a variable.

> [!example] Example
> Suppose you want a variable called `priority` to store the priority of something. There are only three priority levels: high, medium, and low. You can declare the variable `priority` as of type `int` and use only values `2`, `1`, and `0` to indicate the three priority levels. However, this opens the possibility of an invalid value such as `9` being assigned to it. But if you define an enumeration type called `Priority` that has three values `HIGH`, `MEDIUM` and `LOW` only, a variable of type `Priority` will never be assigned an invalid value because the compiler is able to catch such an error.
>
> `Priority`: `HIGH`, `MEDIUM`, `LOW`

#### UML → Class Diagrams → Enumerations → What

Notation:

![notation](assets/modeling/notation_6f58a1.png)

> [!example] Example
> In the class diagram below, there are two enumerations in use:
>
> ![playerTurn](assets/modeling/playerTurn_b170e5.png)

#### Exercises

> [!question] Exercise: Define WeekDay Enum
> Show (in UML notation) an enumeration called `WeekDay` where the value can only be `Monday` ... `Friday`.

#### Modeling abstract classes

#### OOP → Inheritance → Abstract Classes

> [!abstract] Definition
> **Abstract class**: A class declared as an *abstract class* cannot be instantiated, but it can be subclassed.

**You can declare a class as *abstract* when a class is merely a representation of commonalities among its subclasses** in which case it does not make sense to instantiate objects of that class.

> [!example] Example
> The `Animal` class that exists as a generalization of its subclasses `Cat`, `Dog`, `Horse`, `Tiger` etc. can be declared as abstract because it does not make sense to instantiate an `Animal` object.

> [!abstract] Definition
> **Abstract method**: An *abstract method* is a method signature without a method implementation.

> [!example] Example
> The `move` method of the `Animal` class is likely to be an abstract method as it is not possible to implement a `move` method at the `Animal` class level to fit all subclasses because each animal type can move in a different way.

**A class that has an abstract method becomes an abstract class** because the class definition is incomplete (due to the missing method body) and it is not possible to create objects using an incomplete class definition.

#### UML → Class Diagrams → Abstract Classes → What

**You can use *italics* or `{abstract}` (preferred) keyword to denote abstract classes/methods.**

![notation](assets/modeling/notation_6a79ac.png)

> [!example] Example
> ![staff](assets/modeling/staff.png)

#### Modeling interfaces

#### OOP → Inheritance → Interfaces

**An *interface* is a behavior specification** i.e., a collection of method specifications *(Just the method signature without any implementation)*. If a class implements the interface *(implements all methods specified in an interface)*, it means the class is able to support the behaviors specified by the said interface.

> There are a number of situations in software engineering when it is important for disparate groups of programmers to agree to a "contract" that spells out how their software interacts. Each group should be able to write their code without any knowledge of how the other group's code is written. Generally speaking, interfaces are such contracts. <sub>--[Oracle Docs on Java](https://docs.oracle.com/javase/tutorial/java/IandI/createinterface.html)</sub>

> [!example] Example
> Suppose `SalariedStaff` is an interface that contains two methods `setSalary(int)` and `getSalary()`. `AcademicStaff` can declare itself as *implementing* the `SalariedStaff` interface, which means the `AcademicStaff` class must implement all the methods specified by the `SalariedStaff` interface i.e., `setSalary(int)` and `getSalary()`.

**A class implementing an interface results in an *is-a* relationship**, just like in class inheritance.

> [!example] Example
> In the example above, `AcademicStaff` *is a* `SalariedStaff`. An `AcademicStaff` object can be used anywhere a `SalariedStaff` object is expected e.g., `SalariedStaff ss = new AcademicStaff()`.

#### UML → Class Diagrams → Interfaces → What

**An interface is shown similar to a class with an additional keyword `<<interface>>`. When a class implements an interface, it is shown similar to class inheritance except a dashed line is used instead of a solid line.**

> [!example] Example
> The `AcademicStaff` and the `AdminStaff` classes *implement* the `SalariedStaff` interface.
>
> ![staff](assets/modeling/staff_31d0b4.png)

#### Exercises

> [!question] Exercise: Statements about class diagrams
> Which of these statements match the class diagram?
>
> ![snakes-board-piece](assets/modeling/snakes-board-piece.png)
>
> - [ ] a. A `Snake` must belong to exactly one `Board`.
> - [ ] b. A `Piece` can be not on a `Board`.
> - [ ] c. A `Board` can have up to two `Piece`s.
> - [ ] d. A `SnakeHeadSquare` contains exactly one `Snake`'s head.
> - [ ] e. A `Board` can have 100 or fewer `Square`s.
> - [ ] f. A `SnakeTailSquare` may or may not contain a tail of a `Snake`
> - [ ] g. The `Board` can have two `Snake`s.

> [!success]- Answer
> (a)(b)(c)(d)~~(e)(f)(g)~~
>
> Explanation:
>
> (a) matches (multiplicity is `1`)
>
> (b) matches (multiplicity is `0..1` which means a `Piece` can be on `0` `Board`s)
>
> (c) matches (multiplicity is `0..2`)
>
> (d) matches (multiplicity is `1`)
>
> (e) doesn't match (a `Board` must have exactly 100 `Square`s)
>
> (f) doesn't match (multiplicity is `1`, not `0..1`)
>
> (g) doesn't match (multiplicity is `3..5`, which doesn't include `2`)

> [!question] Exercise: Explain notations in the class diagram
> Explain the meaning of various class diagram notations in the following class diagram:
>
> ![classDiagramExample1](assets/modeling/classDiagramExample1.png)

> [!question] Exercise: Draw a Class Diagram for the code (`StockItem`, `Inventory`, `Review`, etc.)
> Consider the code below:
>
> ```java
> public interface Billable {
>     void bill();
> }
> ```
>
> ```java
> public abstract class Item
>          implements Billable {
>     public abstract void print();
> }
> ```
>
> ```java
> public class StockItem extends Item {
>     private Review review;
>     private String name;
>
>     public StockItem(
>         String name, Rating rating) {
>
>         this.name = name;
>         this.review = new Review(rating);
>     }
>
>     @Override
>     public void print() {
>         //...
>     }
>
>     @Override
>     public void bill() {
>         //...
>     }
> }
> ```
>
> ```java
> public enum Rating {
>     GOOD, OK, POOR
> }
> ```
>
> ```java
> public class Review {
>     private final Rating rating;
>
>     public Review(Rating rating) {
>         this.rating = rating;
>     }
> }
> ```
>
> ```java
> import java.util.List;
>
> public class Inventory {
>     private List<Item> items;
>
>     public int getItemCount() {
>         return items.size();
>     }
>
>     public void generateBill(Billable b) {
>         // ...
>     }
>
>     public void add(Item s) {
>         items.add(s);
>     }
> }
> ```
>
> (a) Draw a class diagram to represent the code. Show all attributes, methods, associations, navigabilities, visibilities, known multiplicities, and association roles. Show associations as lines.
>
> (b) Draw an object diagram to represent the situation where the inventory has one item named `spanner` and a review of `POOR` rating
>
> i.e., `new Inventory().add(new StockItem("spanner", Rating.POOR))`.

### Class diagrams - advanced

**A class diagram can show association classes too.**

#### OOP → Associations → Association Classes

**An *association class* represents additional information about an association.** It is a normal class but plays a special role from a design point of view.

> [!example] Example
> A `Man` class and a `Woman` class are linked with a ‘married to’ association and there is a need to store the date of marriage. However, that data is related to the association rather than specifically owned by either the `Man` object or the `Woman` object. In such situations, an additional association class can be introduced, e.g., a `Marriage` class, to store such information.

#### Implementing association classes

There is no special way to implement an association class. It can be implemented as a normal class that has variables to represent the endpoint of the association it represents.

> [!example] Example
> In the code below, the `Transaction` class is an association class that represents a transaction between a `Person` who is the seller and another `Person` who is the buyer.
>
> ```java
> class Transaction {
>
>     //all fields are compulsory
>     Person seller;
>     Person buyer;
>     Date date;
>     String receiptNumber;
>
>     Transaction(Person seller, Person buyer, Date date, String receiptNumber) {
>         //set fields
>     }
> }
> ```

#### Exercises

> [!question] Exercise: Which are suitable as an Association Class?
> Which of these are suitable as an Association Class? Note: the orange color class in the middle is the one being proposed as an association class.
>
> ![exerciseDiagram](assets/modeling/exerciseDiagram_43f631.png)
>
> - [ ] a
> - [ ] b
> - [ ] c
> - [ ] d

> [!success]- Answer
> (a)(b)~~(c)~~(d)
>
> Explanation: `Mileage` is a property of the car, and not specifically about the association between the `Driver` and the `Car`. If `Mileage` was defined as the total number of miles that car was driven by that driver, then it would be suitable as an association class.

#### UML → Class Diagrams → Association Classes → What

Association classes are denoted as a connection to an association link using a dashed line as shown below.

![notation](assets/modeling/notation_4d0610.png)

> [!example] Example
> In this example `Loan` is an association class because it stores information about the `borrows` association between the `User` and the `Book`.
>
> ![bookLoan](assets/modeling/bookLoan.png)

#### Exercises

> [!question] Exercise: Draw class diagram: `Player`, `Bot`, etc.
> (a) Draw a class diagram to represent the following code.
>
> ```java
> interface Player {
>     public void challenge();
> }
>
> interface Trainable {
>     public void train();
> }
>
> abstract class Bot implements Player {
>
> }
>
> class TrainableBot extends Bot implements Trainable {
>
>     @Override
>     public void challenge() {
>
>     }
>
>     @Override
>     public void train() {
>
>     }
> }
>
> class Human implements Player {
>
>     @Override
>     public void challenge() {
>
>     }
> }
> ```
>
> (b) Add these association classes to the diagram:
>
> i. A `Player` object can *challenge* another `Player` object. The `Challenge` class keeps track of the association between the two `Player` objects: the *challenger* and the *target* of the challenge.
>
> ii. A `Human` object can *train* a `SmartBot` object. The `Lesson` class keeps track of that association.
>
> (c) Convert the two association classes to normal classes.
>
> > [!note] 🔑 (a)
> > ![playerBotA](assets/modeling/playerBotA.png)
>
> > [!note] 🔑 (b)
> > ![playerBotB](assets/modeling/playerBotB.png)
>
> > [!note] 🔑 (c)
> > ![playerBotC](assets/modeling/playerBotC.png)

> [!success]- Answer

### Object diagrams

#### UML → Object Diagrams → Introduction

**An object diagram shows an object structure at a given point of time.**

> [!example] Example
> An example object diagram:
>
> ![objectDiagram](assets/modeling/objectDiagram.png)

**Object diagrams can be used to complement class diagrams.** For example, you can use object diagrams to model different object structures that can result from a design represented by a given class diagram.

#### UML → Object Diagrams → Objects

Notation:

![notation](assets/modeling/notation_1dc7ed.png)

Notes:

- The class name and object name are underlined e.g., `car1:Car`.
- `objectName:ClassName` is meant to say 'an instance of `ClassName` identified as `objectName`'.
- Unlike classes, there is no compartment for methods.
- *Attributes* compartment can be omitted if it is not relevant to the purpose of the diagram.
- Object name can be omitted too e.g., `:Car` which is meant to say 'an *unnamed* instance of a `Car` object'.

> [!example] Example
> Some example objects:
>
> ![professorStudent](assets/modeling/professorStudent_8703e1.png)

#### Exercises

> [!question] Exercise: Draw Book object
> Draw a UML diagram to represent the `Book` object created by the following code.
>
> **Java**
>
> ```java
> class Book {
>
>     private double price;
>     private int pageCount;
>
>     Book(double price, int pageCount) {
>         // ...
>     }
> }
>
> // somewhere else in the code
>
> Book myBook = new Book(13.5, 200);
> ```
>
> **Python**
>
> ```python
> class Book:
>
>   def __init__(self, price, page_count):
>     self.__price = price # type: float
>     self.__page_count = page_count # type: int
>
>
> # somewhere else in the code
> my_book = Book(13.5, 200)
> ```

#### UML → Object Diagrams → Associations

A solid line indicates an association between two objects.

![notation](assets/modeling/notation_1e18d3.png)

> [!example] Example
> An example object diagram showing two associations:
>
> ![example](assets/modeling/example_d2ffec.png)

#### Exercises

> [!question] Exercise: Draw an Object Diagram for Box etc.
> This question is based on the following question from another topic:
>
> > [!question] Exercise: Draw Class Diagram for Box etc.
> > Draw a class diagram for the code below. Show the attributes, methods, associations, navigabilities, and multiplicities.
> >
> > ```java
> > class Box {
> >     private Item[] parts = new Item[10];
> >     private Item spareItem;
> >     private Lid lid; // lid of this box
> >     private Box outerBox;
> >
> >     public void open() {
> >         // ...
> >     }
> > }
> > ```
> >
> > ```java
> > class Item {
> >     public static int totalItems;
> > }
> > ```
> >
> > ```java
> > class Lid {
> >     Box box; // the box for which this is the lid
> > }
> > ```
>
> Draw an object diagram to match the code. Include objects of all three classes in your object diagram.

### Conceptual Class Diagrams (aka OODMs)

> The analysis process for identifying objects and object classes is recognized as one of the most difficult areas of object-oriented development. <sub>--[Ian Sommerville, in the book *Software Engineering*](http://www.software-engin.com/)</sub>

> [!info] Info
> **Sidebar: Domain Modeling**
>
> ***Domain modeling* is modeling the problem domain *(the relevant information that needs to be examined to understand a problem)*** i.e., to model how things actually work in the real world. Domain modeling is useful in understanding the problem domain, which is essential to the success of a project.
>
> **Domain modeling can be done using**,
>
> - **a *domain-specific* modeling notation** if such a notation exists (e.g., a modeling notation specific to the banking domain might have elements to represent loans, accounts, transactions etc.),
> - **or a general purpose modeling notation**, such as UML (e.g., you can use an activity diagram to model the workflow of processing a loan application),
> - **or even other general purpose notations** (e.g., you can use an organization chart to model the employee hierarchy of a company).

When building an OOP system, it makes sense to build OOP models of the problem domain, given OOP aspires to emulate the objects in the real world.

**The UML model that captures class structures in the problem domain are called *conceptual class diagrams*.** They are in fact a lighter version of class diagrams, and sometimes also called *OO domain models (OODMs)*. The latter name is somewhat misleading as conceptual class diagrams (CCDs) are actually only one type of domain models that can model an OOP problem domain.

> [!example] Example
> The CCD of a snakes and ladders game is given below.
>
> Description: The snakes and ladders game is played by two or more players using a board and a die. The board has 100 squares marked 1 to 100. Each player owns one piece. Players take turns to throw the die and advance their piece by the number of squares they earned from the die throw. The board has a number of snakes. If a player’s piece lands on a square with a snake head, the piece is automatically moved to the square containing the snake’s tail. Similarly, a piece can automatically move from a ladder foot to the ladder top. The player whose piece is the first to reach the 100th square wins.
>
> ![diagram](assets/modeling/diagram_b649dc.png)

**CCDs do not contain solution-specific classes** (i.e., classes that are used in the solution domain but do not exist in the problem domain). For example, a class called DatabaseConnection could appear in a class diagram but not usually in a CCD because DatabaseConnection is something related to a software solution but not an entity in the problem domain.

**CCDs represents the class *structure* of the problem domain** and not their behavior, just like class diagrams. To show behavior, use other diagrams such as sequence diagrams.

**CCD notation is a subset of the class diagram notation (omits methods and navigability).**

#### Exercises

> [!question] Exercise: This diagram is,...
> This diagram,
>
> - [ ] a. is a class diagram.
> - [ ] b. is an object diagram.
> - [ ] c. is a conceptual class diagram (CCD), also known as an OO domain model (OODM).
> - [ ] d. can be both a class diagram and a CCD.
>
> ![playerTurn](assets/modeling/playerTurn.png)

> [!success]- Answer
> (a)
>
> Explanation: The diagram shows navigability which is not shown in a CCD. Hence, it has to be a class diagram.

> [!question] Exercise: Difference between a class diagram and CCD?
> What is the main difference between a class diagram and a CCD (aka OODM)?
>
> - a. One is about the problem domain while the other is about the solution domain.
> - b. One has more classes than the other.
> - c. One shows more details than the other.
> - d. One is a UML diagram, while the other is not a UML diagram.

> [!success]- Answer
> (a)
>
> Explanation: Both are UML diagrams, and use the class diagram notation. While it is true that often a class diagram may have more classes and more details, the main difference is that a CCD describes the problem domain while the class diagram describes the solution.

### Deployment diagrams

**A *deployment diagram* shows a system's physical layout, revealing which pieces of software run on which pieces of hardware.**

> [!example] Example
> An example deployment diagram:
>
> ![diagram](assets/modeling/diagram_b8b487.png)
>
> <sub>source:[https://commons.wikimedia.org](https://en.wikipedia.org/wiki/Deployment_diagram)</sub>

### Component diagrams

**A *component diagram* is used to show how a system is divided into components and how they are connected to each other through interfaces.**

> [!example] Example
> An example component diagram:
>
> ![diagram](assets/modeling/diagram_69d5b5.png)
>
> <sub>source:[https://commons.wikimedia.org](https://en.wikipedia.org/wiki/Component_diagram)</sub>

### Package diagrams

**A *package diagram* shows packages and their dependencies.** A package is a grouping construct for grouping UML elements (classes, use cases, etc.).

> [!example] Example
> Here is an example package diagram:
>
> ![diagram](assets/modeling/diagram_0cf4b1.png)
> <sub>source:[https://commons.wikimedia.org](https://en.wikipedia.org/wiki/Package_diagram)</sub>

### Composite structure diagrams

**A *composite structure diagram* hierarchically decomposes a class into its internal structure.**

> [!example] Example
> Here is an example composite structure diagram:
>
> ![diagram](assets/modeling/diagram_12224e.png)
>
> <sub>source:[https://commons.wikimedia.org](https://en.wikipedia.org/wiki/Composite_structure_diagram)</sub>

---

## Modeling behaviors

### Activity diagrams - basic

**Software projects often involve *workflows*.** Workflows define the *(a connected sequence of steps)*flow in which a process or a set of tasks is executed.
Understanding such workflows is important for the success of the software project.

> [!example] Example
> Some examples in which a certain workflow is relevant to software project:
>
> A software that automates the work of an insurance company needs to take into account the workflow of processing an insurance claim.
>
> The algorithm of a piece of code represents the workflow (i.e., the execution flow) of the code.

#### UML Activity Diagrams → Introduction → What

**UML * activity diagrams* (AD) can model workflows. ** *Flow charts* are another type of diagram that can model workflows. Activity diagrams are the UML equivalent of flow charts.

An example activity diagram:

![Activity_conducting](assets/modeling/Activity_conducting.svg)

#### UML Activity Diagrams → Basic Notation → Linear Paths

An activity diagram (AD) captures an *activity* through the *actions* and *control flows* that make up the activity.

- An *action* is a single step in an activity. It is shown as a rectangle with ==rounded corners==.
- A *control flow* shows the flow of control from one action to the next. It is shown by drawing a line with an arrow-head to show the direction of the flow.

![notation](assets/modeling/notation_f9435a.png)

Note the slight difference between the *start node* and the *end node* which represent the start and the end of the activity, respectively.

> [!example] Example
> This activity diagram shows the action sequence of the activity *a passenger rides the bus*:
>
> ![example](assets/modeling/example_7ebeb2.png)

#### Exercises

> [!question] Exercise: Which activity diagrams are correct?
> Which of these activity diagrams use the correct UML notation?
>
> - [ ] i
> - [ ] ii
> - [ ] iii
> - [ ] iv
> - [ ] v
>
> ![q-correctNotation](assets/modeling/q-correctNotation.png)

> [!success]- Answer
> - i: 👍 Correct. The arrow-head type does not matter.
> - ii: Incorrect. The start and end node notations are swapped.
> - iii: Incorrect. Action boxes should have rounded corners.
> - iv: 👍 Correct. An activity can have only one action.
> - v: Incorrect. There cannot be any double-headed arrows.

#### UML Activity Diagrams → Basic Notation → Alternate Paths

**A *branch node* shows the start of alternate paths.** Each control flow exiting a branch node has a *guard condition*: a boolean condition that should be true for execution to take that path. ***Exactly one* of the guard conditions should be true** at any given branch node.

**A *merge node* shows the end of alternate paths.**

Both branch nodes and merge nodes are ==diamond shapes==. Guard conditions must be in ==square brackets==.

![notation](assets/modeling/notation.png)

> [!example] Example
> The AD below shows alternate paths involved in the workflow of the activity *shop for product*:
>
> ![example](assets/modeling/example.png)

Some acceptable simplifications (by convention):

- Omitting the merge node if it doesn't cause any ambiguities.
- Multiple arrows can start from the same corner of a branch node.
- Omitting the `[Else]` condition.

> [!example] Example
> The AD below illustrates the simplifications mentioned above:
>
> ![simplifications](assets/modeling/simplifications.png)

#### Exercises

> [!question] Exercise: Which activity diagrams are correct?
> Which of these activity diagrams use the correct UML notation?
>
> - [ ] i
> - [ ] ii
> - [ ] iii
> - [ ] iv
> - [ ] v
> - [ ] vi
>
> ![q-correctNotation1](assets/modeling/q-correctNotation1.png)
>
> ![q-correctNotation2](assets/modeling/q-correctNotation2.png)

> [!success]- Answer
> - i: 👍 Correct. There can be more than two alternate paths.
> - ii: 👍 Correct. An alternate path can divide into more branches.
> - iii: 👍 Correct. A branch can join other branches.
> - iv: Incorrect. At `x = 5` both guard conditions become true.
> - v: 👍 Correct. It is fine for a branch to form a loop by going back to the original branch node.
> - vi: Incorrect. Guard conditions should be given in square brackets.

#### UML Activity Diagrams → Basic Notation → Parallel Paths

***Fork* nodes indicate the start of concurrent *(parallel)* flows of control.**

***Join* nodes indicate the end of parallel paths.**

Both have the same notation: a bar.

In a set of parallel paths *(paths within a matching fork-join pair)*, execution along **all parallel paths should be complete before the execution can start on the outgoing control flow of the *join*.**

![notation](assets/modeling/notation_c31b2e.png)

> [!example] Example
> In this activity diagram (from an online shop website) the actions *User browses products* and *System records browsing data* happen in parallel. Both of them need to finish before the *log out* action can take place.
>
> ![example](assets/modeling/example_c6231d.png)

#### Exercises

> [!question] Exercise: Which activity diagrams are correct?
> Which of these activity diagrams use the correct UML notation?
>
> - [ ] i
> - [ ] ii
> - [ ] iii
> - [ ] iv
>
> ![q-correctNotation](assets/modeling/q-correctNotation_eb7190.png)

> [!success]- Answer
> - i: 👍 Correct. There can be more than two parallel paths.
> - ii: Incorrect. All parallel paths that started from a fork should end in the same join node.
> - iii: Incorrect. Parallel paths must end with a join node.
> - iv: 👍 Correct. A parallel path can have multiple actions.

> [!question] Exercise: Which sequence of actions are supported?
> Which sequence of actions are supported by this activity diagram?
>
> ![bdcc6c306f8f0813fdb8e1be062edcb4](assets/modeling/bdcc6c306f8f0813fdb8e1be062edcb4.png)
>
> - [ ] G1 G2 H1 H2
> - [ ] G1 H1 G2 H2
> - [ ] G1 H1 H2 G2

> [!success]- Answer
> All three are supported.
>
> Reason: actions in parallel paths can interleave with each other, provided,
>
> 1. all paths are completed eventually (e.g., G1 H1 G2 is not compliant), and,
> 2. actions in each path follow the given order (e.g., G1 H2 G2 H1 is not compliant).

#### Exercises

> [!question] Exercise: Which sequences are not allowed?
> Which of these sequences of actions is not allowed by the given activity diagram?
>
> - [ ] i. start a b c d end
> - [ ] ii. start a b c d e f g c d end
> - [ ] iii. start a b c d e g f c d end
> - [ ] iv. start a b c d g c d end
>
> ![sequence](assets/modeling/sequence.png)

> [!success]- Answer
> (iv)
>
> Explanation: `-e-f-` and `-g-` are parallel paths. Both paths should complete before the execution reaches `c` again.

> [!question] Exercise: Model the algorithms of calculating grades
> (a) Draw an activity diagram to represent the following algorithm used for calculating the grade of a student.
>
> 1. Read project score from keyboard
> 2. Read exam score from keyboard
> 3. Calculate the total
> 4. Calculate the grade
> 5. Print total and grade
>
> (b) Update the activity diagram you drew above to also include the following logic that is used when calculating the grade.
>
> - `A`: at least 25 marks for each component and at least 60 in total (for brevity, you can call this `condition-A` -- i.e., if `condition-A` is met, give grade `A`)
> - `B`: at least one component has 25 or more marks and at least 50 in total (i.e., `condition-B`)
> - `C`: otherwise
>
> (c) Update the diagram you drew above to incorporate the following information.
>
> - At the very beginning, ask the user how many grades need to be calculated.
> - Repeat the whole grade calculation process for the number of times specified by the user.

> [!note]- Example Activity Diagram
> ![Activity_conducting](assets/modeling/Activity_conducting.svg)

> [!question] Exercise: Model workflow of a Burger shop
> Draw an activity diagram to represent the following workflow a burger shop uses when processing an order by a customer.
>
> - First, a cashier takes the order.
> - Then, three workers start preparing the order at the same time; one prepares the drinks, one prepares the burgers, and one prepares the desserts.
> - In the meantime, the customer pays for the order. If the customer has a voucher, she pays using the voucher; otherwise she pays using cash.
> - After paying, the customer collects the food after all three parts of the order are ready.

> [!note]- Example Activity Diagram
> ![Activity_conducting](assets/modeling/Activity_conducting.svg)

### Activity diagrams - intermediate

#### UML Activity Diagrams → Intermediate Notation → Rakes

**The rake notation is used to indicate that a part of the activity is given as a separate diagram.**

> [!example] Example
> Here is the AD for a game of ‘Snakes and Ladders’.
>
> ![snakesAndLadders](assets/modeling/snakesAndLadders.png)
>
> The *rake* symbol (in the `Move piece` action above) is used to show that the action is described in another subsidiary activity diagram elsewhere. That diagram is given below.
>
> ![movePiece](assets/modeling/movePiece.png)

#### UML Activity Diagrams → Intermediate Notation → Swim Lanes

**It is possible to *partition* an activity diagram to show who is doing which action. Such partitioned activity diagrams are sometime called *swimlane diagrams*.**

> [!example] Example
> A simple example of a swimlane diagram:
>
> ![diagram](assets/modeling/diagram_03deae.png)

### Sequence diagrams - basic

**Sequence diagrams model the interactions between various entities in a system, in a specific scenario.** Modelling such scenarios is useful, for example, to verify the design of the internal interactions is able to provide the expected outcomes.

> [!example] Example
> Some examples where a sequence diagram can be used:
>
> To model how components of a system interact with each other to respond to a user action.
>
> To model how objects inside a component interact with each other to respond to a method call it received from another component.

#### UML Sequence Diagrams → Introduction

**A UML sequence diagram *captures the interactions between multiple entities for a given scenario.***

> [!example] Example
> Consider the code below.
>
> ```java
> class Machine {
>
>     Unit producePrototype() {
>         Unit prototype = new Unit();
>         for (int i = 0; i < 5; i++) {
>             prototype.stressTest();
>         }
>         return prototype;
>     }
> }
>
> class Unit {
>
>     public void stressTest() {
>
>     }
> }
> ```
>
> Here is the sequence diagram to model the interactions for the method call `producePrototype()` on a `Machine` object.
>
> ![Machine](assets/modeling/Machine.png)

#### UML Sequence Diagrams → Basic Notation

Notation:

![notation](assets/modeling/notation_3b12f5.png)

> [!example] Example
> This sequence diagram shows some interactions between a human user and the Text UI of a CLI *(Command Line Interface)* Minesweeper game.
>
> ![playerText](assets/modeling/playerText_81a066.png)
>
> The player runs the `newgame` action on the `TextUi` object which results in the `TextUi` showing the minefield to the player. Then, the player runs the `clear x y` command; in response, the `TextUi` object shows the updated minefield.

The `:TextUi` in the above example denotes *an unnamed instance of the class TextUi*. If there were two instances of `TextUi` in the diagram, they can be distinguished by naming them e.g., `TextUi1:TextUi` and `TextUi2:TextUi`.

**Arrows representing method calls should be solid arrows while those representing method returns should be dashed arrows**.

Note that unlike in object diagrams, the **class/object name is not underlined in sequence diagrams**.

**The arrowhead style depends on the type of method call.** Arrows showing *synchronous* (i.e., the caller method is blocked from doing anything else until the called method returns) should use *filled* arrowheads (e.g., ![filled-arrowhead](assets/modeling/filled-arrowhead.png)). Most method calls (e.g., normal Java method calls) are synchronous. *Asynchronous* method calls (i.e., the caller method does not have to wait till the called method returns) are shown using *lined* arrowheads (e.g., ![lined-arrowhead](assets/modeling/lined-arrowhead.png)). As the latter is out of scope for this textbook, all sequence diagram arrow heads you encournter in this textbook will be of the first type.

> [!note]
> ✗ **[Common notation error] Activation bar too long:** The activation bar of a method cannot start before the method call arrives and a method cannot remain active after the method has returned. In the two sequence diagrams below, the one on the left commits this error because the activation bar starts *before* the method `Foo#xyz()` is called and remains active *after* the method returns.
>
> ![commonError-activationBarTooLong](assets/modeling/commonError-activationBarTooLong.png)
>
> ✗ **[Common notation error] Broken activation bar:** The activation bar should remain unbroken while the method is being executed, from the point the method is called until the method returns. In the two sequence diagrams below, the one on the left commits this error because the activation bar for the method `Foo#abc()` is broken in the middle.
>
> ![commonError-brokenActivationBar](assets/modeling/commonError-brokenActivationBar.png)

#### UML Sequence Diagrams → Loops

Notation:

![notation](assets/modeling/notation_9a710f.png)

> [!example] Example
> The `Player` calls the `mark x,y` command or `clear x y` command repeatedly until the game is won or lost.
>
> ![playerText](assets/modeling/playerText_0ffb25.png)

#### UML Sequence Diagrams → Object Creation

Notation:

![notation](assets/modeling/notation_814878.png)

- The arrow that represents the constructor arrives at the side of the box representing the instance.
- The activation bar represents the period the constructor is active.

> [!example] Example
> The `Logic` object creates a `Minefield` object.
>
> ![logicMinefield](assets/modeling/logicMinefield_a6a419.png)

#### UML Sequence Diagrams → Minimal Notation

To reduce clutter, **optional elements (e.g, activation bars, return arrows) may be omitted** if the omission does not result in ambiguities or loss of *relevant* information *(i.e., information relevant to the purpose of the diagram)*. Informal operation descriptions such as those given in the example below can be used, if more precise details are not required for the task at hand.

> [!example] Example
> A minimal sequence diagram
>
> ![textLogic](assets/modeling/textLogic.png)

**Tip:** If method parameters don't matter to the purpose of the sequence diagram, you can omit them using `...` e.g., use `foo(...)` instead of `foo(int size, double weight)`.

#### Exercises

> [!question] Exercise: Explain Sequence Diagram about Machine
> Explain in your own words the interactions illustrated by this sequence diagram:
>
> ![Machine](assets/modeling/Machine.png)

> [!question] Exercise: Draw a Sequence Diagram for the code (`PersonList`, `Person`, `Tag`)
> Consider the code below:
>
> ```java
> class Person {
>     Tag tag;
>     String name;
>
>     Person(String personName, String tagName) {
>         name = personName;
>         tag = new Tag(tagName);
>     }
> }
> ```
>
> ```java
> class Tag {
>     Tag(String value) {
>         // ...
>     }
> }
>
> class PersonList {
>     void addPerson(Person p) {
>         // ...
>     }
> }
> ```
>
> Draw a sequence diagram to illustrate the object interactions that happen in the code snippet below:
>
> ```java
> PersonList personList = new PersonList();
> while (hasRoom) {
>     Person p = new Person("Adam", "friend");
>     personList.addPerson(p);
> }
> ```

> [!question] Exercise: Find notation errors in Sequence Diagram
> Find notation mistakes in the sequence diagram below:
>
> ![notationMistakes](assets/modeling/notationMistakes.png)

### Sequence diagrams - intermediate

#### UML Sequence Diagrams → Object Deletion

**UML uses an `X` at the end of the lifeline of an object to show its deletion.**

Notation:

![notation](assets/modeling/notation_23ceff.png)

> [!example] Example
> Note how the below diagram shows the deletion of the `Minefield` object.
>
> ![logicMinefield](assets/modeling/logicMinefield_ffe67d.png)

Although languages such as Java do not support a `delete` operation (because they use automatic memory management), **you can use the object deletion notation to indicate the point at which the object becomes *ready to be garbage-collected*** (i.e., the point at which it ceases to be referenced).

> [!example] Example
> Note how `d` lifeline ends with an `X` to show that it is 'deleted' (i.e., ready to be garbage collected) after the `cook()` method returns.
>
> ```java
> class Chef {
>     void cook() {
>         Dish d = new Dish();
>     }
> }
> ```
>
> ![chefCookDish](assets/modeling/chefCookDish.png)

#### UML Sequence Diagrams → Self-Invocation

**UML can show a method of an object calling another of its own methods.**

Notation:

![notation](assets/modeling/notation_546082.png)

> [!example] Example
> The `markCellAt(...)` method of a `Logic` object is calling its own `updateState(...)` method.
>
> ![logic](assets/modeling/logic.png)
>
> In this variation, the `Book#write()` method is calling the `Chapter#getText()` method which in turn does a *call back* by calling the `getAuthor()` method of the calling object.
>
> ![callBack](assets/modeling/callBack.png)

**Tip:** **'Unroll' chained/compound method calls before drawing sequence diagram.** Consider the Java statement `new Book().add(new Chapter());`. How do we show it as a sequence diagram? First, 'unroll' it into a simpler series of statements, which can then be drawn as a sequence diagram easily. For example, that statement is equivalent to the following:

```java
Book b = new Book();
Chapter c = new Chapter();
b.add(c);
```

#### UML Sequence Diagrams → Alternative Paths

**UML uses `alt` frames to indicate alternative paths.**

Notation:

![notation](assets/modeling/notation_4014c4.png)

> [!example] Example
> `Minefield` calls the `Cell#setMine` method if the cell is supposed to be a mined cell, and calls the `Cell:setMineCount(...)` method otherwise.
>
> ![minefieldCell](assets/modeling/minefieldCell.png)

**No more than one alternative partitions be executed** in an `alt` frame. That is, it is acceptable for none of the alternative partitions to be executed but it is not acceptable for multiple partitions to be executed.

#### UML Sequence Diagrams → Optional Paths

**UML uses `opt` frames to indicate optional paths.**

Notation:

![notation](assets/modeling/notation_852838.png)

> [!example] Example
> `Logic#markCellAt(...)` calls `Timer#start()` only if it is the first move of the player.
>
> ![logicTimer](assets/modeling/logicTimer.png)

#### UML Sequence Diagrams → Calls to Static Methods

Method calls to `static` (i.e., class-level) methods are received by the class itself, not an instance of that class. You can use `<<class>>` to show that a participant is the class itself.

> [!example] Example
> In this example, `m` calls the static method `Person.getMaxAge()` and also the `setAge()` method of a `Person` object `p`.
>
> ![staticMethodCall](assets/modeling/staticMethodCall.png)
>
> Here is the `Person` class, for reference:
>
> ![personClass](assets/modeling/personClass.png)

#### Exercises

> [!question] Exercise: What’s going on here?
> What’s going on here?
>
> ![exerciseDiagram](assets/modeling/exerciseDiagram.png)
>
> - [ ] a. `Logic` object is executing a parallel thread.
> - [ ] b. `Logic` object is executing a loop.
> - [ ] c. `Logic` object is creating another `Logic` instance.
> - [ ] d. One of `Logic` object’s methods is calling another of its methods.
> - [ ] e. `Minefield` object is calling a method of `Logic`.

> [!success]- Answer
> (d)

> [!question] Exercise: Explain Sequence Diagram (`ParserFactory`)
> Explain the interactions depicted in this sequence diagram.
>
> ![parserFactory](assets/modeling/parserFactory.png)

> [!tip]- Hint
> First, the `createParser()` method of an existing `ParserFactory` object is called. Then, ...

> [!question] Exercise: Draw Sequence Diagram for printing a quote
> Draw a sequence diagram to represent this code snippet.
>
> ```java
> if (isFirstPage) {
>     new Quote().print();
> }
> ```
>
> The `Quote` class:
>
> ```java
> class Quote {
>
>     String q;
>
>     Quote() {
>         q = generate();
>     }
>
>     String generate() {
>         // ...
>     }
>
>     void print() {
>         System.out.println(q);
>     }
>
> }
> ```

> [!tip]- Hint
> - To draw `new Quote().print();`, first 'unroll' it into two method calls (refer to the tip given in [here](https://se-education.org/se-book/uml/sequenceDiagrams/selfInvocation)).
> - As the created Quote object is not assigned to a variable, it can be considered as 'deleted' soon after its `print()` method is called.

### Sequence diagrams - advanced

#### UML: Sequence Diagrams: Parallel Paths

**UML uses `par` frames to indicate parallel paths.**

Notation:

![notation](assets/modeling/notation_57e7de.png)

> [!example] Example
> `Logic` is calling methods `CloudServer#poll()` and `LocalData#poll()` in parallel.
>
> ![logicServerData](assets/modeling/logicServerData.png)

**Tip:** If you show parallel paths in a sequence diagram, the corresponding Java implementation is likely to be *multi-threaded* because a normal Java program cannot do multiple things at the same time.

#### UML: Sequence Diagrams: Reference Frames

**UML uses *ref frame* to allow a segment of the interaction to be omitted and shown as a separate sequence diagram.** Reference frames help you to break complicated sequence diagrams into multiple parts or simply to omit details you are not interested in showing.

Notation:

![notation](assets/modeling/notation_5a637e.png)

> [!example] Example
> The details of the `get minefield appearance` interactions have been omitted from the diagram.
>
> ![playerTextLogic](assets/modeling/playerTextLogic_fd5bd7.png)
>
> Those details are shown in a separate sequence diagram given below.
>
> ![textLogic](assets/modeling/textLogic_2123e9.png)

### Use case diagrams

**Use case diagrams model the mapping between *features* of a system and its user *roles*** i.e., which user roles can perform which tasks using the software.

> [!example] Example
> A simple use case diagram:
>
> ![ticketMachine](assets/modeling/ticketMachine.png)

### Timing diagrams

**A *timing diagram* focuses on timing constraints.**

> [!example] Example
> Here is an example timing diagram:
>
> ![diagram](assets/modeling/diagram_5bb053.png)
>
> <sub>Adapted from: *UML Distilled* by Martin Fowler</sub>

### Interaction overview diagrams

***Interaction overview* diagrams are a combination of activity diagrams and sequence diagrams**.

> [!example] Example
> An example:
>
> ![diagram](assets/modeling/diagram_f07e57.png)
>
> <sub>source: [https://commons.wikimedia.org](https://en.wikipedia.org/wiki/Interaction_overview_diagram)</sub>

### Communication diagrams

***Communication diagrams* are like sequence diagrams but emphasize the data links between the various participants in the interaction rather than the sequence of interactions.**

> [!example] Example
> An example:
>
> ![diagram](assets/modeling/diagram.png)
>
> <sub>Adapted from: *UML Distilled* by Martin Fowler</sub>

### State machine diagrams

**A *State Machine Diagram* models state-dependent behavior.**

> [!example] Example
> Consider how a CD player responds when the “eject CD” button is pushed:
>
> - If the CD tray is already open, it does nothing.
> - If the CD tray is already in the process of opening (opened half-way), it continues to open the CD tray.
> - If the CD tray is closed and the CD is being played, it stops playing and opens the CD tray.
> - If the CD tray is closed and CD is not being played, it simply opens the CD tray.
> - If the CD tray is already in the process of closing (closed half-way), it waits until the CD tray is fully closed and opens it immediately afterwards.
>
> What this means is that the CD player’s response to pushing the “eject CD” button depends on what it was doing at the time of the event. More generally, the CD player’s response to the event received depends on its internal state. Such a behavior is called a *state-dependent behavior*.

Often, state-dependent behavior displayed by an object in a system is simple enough that it needs no extra attention; such a behavior can be as simple as a *conditional* behavior like `if x > y, then x = x - y`.

Occasionally, objects may exhibit state-dependent behavior that is complex enough such that it needs to be captured in a separate model. Such state-dependent behavior can be modeled using UML *state machine diagrams* (SMD for short, sometimes also called ‘state charts’, ‘state diagrams’ or ‘state machines’).

An SMD views the life-cycle of an object as consisting of a finite number of states where each state displays a unique behavior pattern. SMDs capture information such as the states an object can be in during its lifetime, how the object responds to various events while in each state, and how the object transits from one state to another. In contrast to sequence diagrams that capture object behavior one scenario at a time, SMDs capture the object’s behavior over its full life-cycle.

> [!example] Example
> An SMD for the Minesweeper game.
>
> ![minesweeper](assets/modeling/minesweeper.png)

---

## Modeling a solution

### Introduction

**You can use models to analyze and design software before you start coding.**

Suppose you are planning to implement a simple minesweeper game that has a text based UI and a GUI. Given below is a possible OOP design for the game.

![textLogicMinefieldCell](assets/modeling/textLogicMinefieldCell_d4602e.png)

Before jumping into coding, you may want to find out things such as,

- Is this class structure able to produce the behavior you want?
- What API should each class have?
- Do you need more classes?

To answer these questions, you can analyze how the objects of these classes will interact with each other to produce the behavior you want.

### Basic

As mentioned in [Design → Modeling → Modeling a Solution → Introduction], this is the Minesweeper design you have come up with so far. Our objective is to analyze, evaluate, and refine that design.

![textLogicMinefieldCell](assets/modeling/textLogicMinefieldCell_d4602e.png)

Let us start by modeling a sample interaction between the person playing the game and the `TextUi` object.

> [!note]
> ![playerText](assets/modeling/playerText.png)
>
> `newgame` and `clear x y` represent commands typed by the `Player` on the `TextUi`.

How does the `TextUi` object carry out the requests it has received from the player? It would need to interact with other objects of the system. Because the `Logic` class is the one that controls the game logic, the `TextUi` needs to collaborate with `Logic` to fulfill the `newgame` request. Let us extend the model to capture that interaction.

> [!note]
> ![playerTextLogic](assets/modeling/playerTextLogic.png)
>
> `W` = Width of the minefield; `H` = Height of the minefield

The above diagram assumes that `W` and `H` are the only information `TextUi` requires to display the minefield to the `Player`. Note that there could be other ways of doing this.

The `Logic` methods you conceptualized in our modeling so far are:

> [!note]
> ![textLogicMinefieldCell](assets/modeling/textLogicMinefieldCell.png)

Now, let us look at what other objects and interactions are needed to support the `newGame()` operation. It is likely that a new `Minefield` object is created when the `newGame()` method is called.

> [!note]
> ![logicMinefield](assets/modeling/logicMinefield.png)

Note that the behavior of the `Minefield` constructor has been abstracted away. It can be designed at a later stage.

Given below are the interactions between the player and the `TextUi` for the whole game.

> [!note]
> ![playerTextLoop](assets/modeling/playerTextLoop.png)

> [!tip] Tip
> **Tip:** Note that a similar technique *(using sequence diagrams)* can be used when discovering/defining the architecture-level APIs.
>
> Defining the architecture-level APIs for a small Tic-Tac-Toe game:

### Intermediate

Continuing with the example in [Design → Modeling → Modeling a Solution → Basic], next let us model how the `TextUi` interacts with the `Logic` to support the mark and clear operations until the game is won or lost.

> [!note]
> ![playerTextLogicRef](assets/modeling/playerTextLogicRef.png)
>
> ![textLogicSd](assets/modeling/textLogicSd.png)

This interaction adds the following methods to the `Logic` class:

- `clearCellAt(int x, int y)`
- `markCellAt(int x, int y)`
- `getGameState(): GAME_STATE (GAME_STATE: READY, IN_PLAY, WON, LOST, …)`

And it adds the following operation to Logic API:

- `getAppearanceOfCellAt(int,int): CELL_APPEARANCE (CELL_APPEARANCE: HIDDEN, ZERO, ONE, TWO, THREE, …, MARKED, INCORRECTLY_MARKED, INCORRECTLY_CLEARED)`

In the above design, `TextUi` does not access `Cell` objects directly. Instead, it gets values of type `CELL_APPEARANCE` from `Logic` to be displayed as a minefield to the player. Alternatively, each cell or the entire minefield can be passed directly to `TextUi`.

Here is the updated class diagram:

> [!note]
> ![textLogicMinefieldCell](assets/modeling/textLogicMinefieldCell_132377.png)

The above is for the case when Actor `Player` interacts with the system using a text UI. Additional operations (if any) required for the GUI can be discovered similarly.
Suppose `Logic` supports a `reset()` operation. You can model it like this:

> [!note]
> ![logicMinefieldReset](assets/modeling/logicMinefieldReset.png)

Our current model assumes that the `Minefield` object has enough information (i.e., H, W, and mine locations) to create itself.

> [!note]
> ![logicMinefieldNewGame](assets/modeling/logicMinefieldNewGame.png)

An alternative is to have a `ConfigGenerator` object that generates a string containing the minefield information as shown below.

> [!note]
> ![logicConfigGenerator](assets/modeling/logicConfigGenerator.png)

In addition, `getWidth()`, `getHeight()`, `markCellAt(x,y)` and `clearCellAt(x,y)` can be handled like this.

> [!note]
> ![logicMinefieldFunctions](assets/modeling/logicMinefieldFunctions.png)

The updated class diagram:

> [!note]
> ![textLogicMinefieldCellConfigGenerator](assets/modeling/textLogicMinefieldCellConfigGenerator.png)

How is the `getGameState()` operation supported? Given below are two ways (there could be other ways):

1. The `Minefield` class knows the state of the game at any time. The `Logic` class retrieves it from the `Minefield` class as and when required.
2. The `Logic` class maintains the state of the game at all times.

Here’s the SD for option 1.

> [!note]
> ![logicMinefieldGetGameState](assets/modeling/logicMinefieldGetGameState.png)

Here’s the SD for option 2. Assume that the game state is updated after every mark/clear action.

> [!note]
> ![logicMinefieldUpdateState](assets/modeling/logicMinefieldUpdateState.png)

It is now time to explore what happens inside the `Minefield` constructor. One way is to design it as follows.

> [!note]
> ![minefieldCellAlt](assets/modeling/minefieldCellAlt.png)

Now let us assume that `Minesweeper` supports a ‘timing’ feature.

> [!note]
> ![logicTimerOpt](assets/modeling/logicTimerOpt.png)

Updated class diagram:

> [!note]
> ![fullClassDiagram](assets/modeling/fullClassDiagram.png)

> [!tip] Tip
> **Tip:** When designing components, it is not necessary to draw elaborate UML diagrams capturing all details of the design. They can be done as rough sketches. For example, draw sequence diagrams only when you are not sure which operations are required by each class, or when you want to verify that your class structure can indeed support the required operations.
