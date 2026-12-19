---
title: "SE-EDU: Test Case Design"
source: "https://se-education.org/se-book/testCaseDesign/index.html"
book: "Software Engineering for Self-Directed Learners (SE-EDU)"
---

> [!info] Source
> Converted from [SE-EDU: Software Engineering for Self-Directed Learners — Test Case Design](https://se-education.org/se-book/testCaseDesign/index.html).

# Test case design

---

## Introduction

### What

**Except for trivial SUTs *(Software Under Test)*, exhaustive testing *(testing all possible cases)* is not practical** because such testing often requires a massive/infinite number of test cases.

> [!example] Example
> Consider the test cases for adding a string object to a collection *(Java: `ArrayList`, Python: `list`)*:
>
> - Add an item to an empty collection.
> - Add an item when there is one item in the collection.
> - Add an item when there are 2, 3, .... n items in the collection.
> - Add an item that has an English, a French, a Spanish, ... word.
> - Add an item that is the same as an existing item.
> - Add an item immediately after adding another item.
> - Add an item immediately after system startup.
> - ...
>
> Exhaustive testing of this operation can take many more test cases.

> Program testing can be used to show the presence of bugs, but never to show their absence!
> <sub>--Edsger Dijkstra</sub>

**Every test case adds to the cost of testing.** In some systems, a single test case can cost thousands of dollars e.g. on-field testing of flight-control software. Therefore, **test cases need to be designed to make the best use of testing resources.** In particular:

- **Testing should be *effective*** i.e., it finds a high percentage of existing bugs e.g., a set of test cases that finds 60 defects is more effective than a set that finds only 30 defects in the same system.
- **Testing should be *efficient*** i.e., it has a high rate of success (bugs found/test cases) a set of 20 test cases that finds 8 defects is more efficient than another set of 40 test cases that finds the same 8 defects.

**For testing to be E&E *(Efficient and Effective)*, each new test you add should be targeting a potential fault that is not already targeted by existing test cases.** There are test case design techniques that can help us improve the E&E of testing.

#### Exercises

> [!question] Exercise: Test cases for `TriangleDetector`
> Given below is the sample output from a text-based program `TriangleDetector` that determines whether the three input numbers make up the three sides of a valid triangle. List test cases you would use to test this software. Two sample test cases are given below.
>
> ```
> C:\> java TriangleDetector
> Enter side 1: 34
> Enter side 2: 34
> Enter side 3: 32
> Can this be a triangle?:  Yes
> Enter side 1:
> ```
>
> Sample test cases,
>
> ```
> 34, 34, 34: Yes
> 0, any valid, any valid: No
> ```

> [!success]- Answer
> In addition to obvious test cases such as
>
> - sum of two sides == third,
> - sum of two sides < third ...
>
> We may also devise some interesting test cases such as the ones depicted below.
>
> Note that their applicability depends on the context in which the software is operating.
>
> - Non-integer numbers, negative numbers, `0`, numbers formatted differently (e.g. `13F`), very large numbers (e.g. `MAX_INT`), numbers with many decimal places, empty strings, ...
> - Check many triangles one after the other (will the system run out of memory?)
> - Backspace, Tab, CTRL+C , …
> - Introduce a long delay between entering data (will the program be affected by, say the screensaver?), minimize and restore window during the operation, hibernate the system in the middle of a calculation, start with invalid inputs (the system may perform error handling differently for the very first test case), …
> - Test on different locales.
>
> The main point to note is how difficult it is to test exhaustively, even on a trivial system.

> [!question] Exercise: Exhaustive testing in Minesweeper
> Explain why exhaustive testing is not practical using the example of testing the `newGame()` operation in the `Logic` class of a Minesweeper game.

> [!success]- Answer
> Consider this sequence of test cases:
>
> - Test case 1. Start Minesweeper. Activate `newGame()` and see if it works.
> - Test case 2. Start Minesweeper. Activate `newGame()`. Activate `newGame()` again and see if it works.
> - Test case 3. Start Minesweeper. Activate `newGame()` three times consecutively and see if it works.
> - …
> - Test case 267. Start Minesweeper. Activate `newGame()` 267 times consecutively and see if it works.
>
> Well, you get the idea. Exhaustive testing of `newGame()` is not practical.

> [!question] Exercise: Statements about the E&E of testing
> Improving the efficiency and effectiveness of test case design can,
>
> - [ ] a. improve the quality of the SUT.
> - [ ] b. save money.
> - [ ] c. save time spent on test execution.
> - [ ] d. save effort on writing and maintaining tests.
> - [ ] e. minimize redundant test cases.
> - [ ] f. force us to understand the SUT better.

> [!success]- Answer
> (a)(b)(c)(d)(e)(f)

### Positive versus negative test cases

**A *positive test case* is when the test is designed to produce an expected/valid behavior. On the other hand, a *negative test case* is designed to produce a behavior that indicates an invalid/unexpected situation, such as an error message.**

> [!example] Example
> Consider the testing of the method `print(Integer i)` which prints the value of `i`.
>
> - A positive test case: `i == new Integer(50);`
> - A negative test case: `i == null;`

### Black box versus glass box

**Test case design can be of three types, based on how much of the SUT's internal details are considered when designing test cases:**

- ***Black-box* (aka *specification-based or responsibility-based*) approach**: test cases are designed exclusively based on the SUT’s specified external behavior.
- ***White-box* (aka *glass-box or structured or implementation-based*) approach**: test cases are designed based on what is known about the SUT’s implementation, i.e., the code.
- ***Gray-box* approach**: test case design uses *some* important information about the implementation. For example, if the implementation of a sort operation uses different algorithms to sort lists shorter than 1000 items and lists longer than 1000 items, more meaningful test cases can then be added to verify the correctness of both algorithms.

> [!note] Black-box and white-box testing
> <sub>Note: these videos are from the [Udacity course *Software Development Process* by Georgia Tech](https://www.udacity.com/course/software-development-process--ud805)</sub>

---

## Equivalence partitions

### What

Consider the testing of the following operation.

> [!note]
> `isValidMonth(m)` : returns `true` if `m` (an `int`) is in the range [1..12]

It is inefficient and impractical to test this method for all integer values `[-MIN_INT to MAX_INT]`. Fortunately, there is no need to test all possible input values. For example, if the input value `233` fails to produce the correct result, the input `234` is likely to fail too; there is no need to test both.

In general, **most SUTs do not treat each input in a unique way. Instead, they process all possible inputs in a small number of distinct ways.** That means a range of inputs is treated the same way inside the SUT.
***Equivalence partitioning (EP)* is a test case design technique that uses the above observation to improve the E&E of testing.**

> [!abstract] Definition
> **Equivalence partition (aka equivalence class)**: A group of test inputs that are likely to be processed by the SUT in the same way.

**By dividing possible inputs into equivalence partitions you can,**

- **avoid testing too many inputs from one partition.** Testing too many inputs from the same partition is unlikely to find new bugs. This increases the efficiency of testing by reducing redundant test cases.
- **ensure all partitions are tested.** Missing partitions can result in bugs going unnoticed. This increases the effectiveness of testing by increasing the chance of finding bugs.

### Basic

**Equivalence partitions (EPs) are usually derived from the specifications of the SUT.**

> [!example] Example
> These could be EPs for the isValidMonth *(`isValidMonth(m)` : returns `true` if `m` (an `int`) is in the range [1..12])* example:
>
> - [MIN_INT ... 0]: **below** the range that produces `true` (produces `false`)
> - [1 … 12]: the range that produces `true`
> - [13 … MAX_INT]: **above** the range that produces `true` (produces `false`)

When the SUT has multiple inputs, you should identify EPs for each input.

> [!example] Example
> Consider the method `duplicate(String s, int n): String` which returns a `String` that contains `s` repeated `n` times.
>
> Example EPs for `s`:
>
> - zero-length strings
> - string containing whitespaces
> - ...
>
> Example EPs for `n`:
>
> - `0`
> - negative values
> - ...

An EP may not have adjacent values.

> [!example] Example
> Consider the method `isPrime(int i): boolean` that returns true if `i` is a prime number.
>
> EPs for `i`:
>
> - prime numbers
> - non-prime numbers

Some inputs have only a small number of possible values and a potentially unique behavior for each value. In those cases, you have to consider each value as a partition by itself.

> [!example] Example
> Consider the method `showStatusMessage(GameStatus s): String` that returns a unique `String` for each of the possible values of s (`GameStatus` is an `enum`). In this case, each possible value of `s` will have to be considered as a partition.

Note that the EP technique is merely a heuristic and not an exact science, especially when applied manually (as opposed to using an automated program analysis tool to derive EPs). The partitions derived depend on how one ‘speculates’ the SUT to behave internally. Applying EP under a glass-box or gray-box approach can yield more precise partitions.

> [!example] Example
> Consider the EPs given above for the method `isValidMonth`. A different tester might use these EPs instead:
>
> - [1 … 12]: the range that produces `true`
> - [all other integers]: the range that produces `false`

> [!example] Example
> Some more examples:
>
> | Specification | Equivalence partitions |
> | --- | --- |
> | `isValidFlag(String s): boolean`<br>Returns `true` if `s` is one of [`"F"`, `"T"`, `"D"`]. The comparison is case-sensitive. | [`"F"`] [`"T"`] [`"D"`] [`"f"`, `"t"`, `"d"`] [any other string][null] |
> | `squareRoot(String s): int`<br>Pre-conditions: `s` is a `String` that represents a positive integer e.g., `"23"`.<br>Returns the square root of `s` if the square root is an integer; returns `0` otherwise. | [`s` does not represent a valid number] [`s` is a negative integer] [`s` has an integer square root] [`s` does not have an integer square root] |

#### Exercises

> [!question] Exercise: EPs for `isValidName` method
> Consider this SUT:
>
> > [!note]
> > `isValidName(String s): boolean`
> >
> > Description: returns true if `s` is not `null` and not longer than 50 characters.
>
> A. Which one of these is least likely to be an equivalence partition for the parameter `s` of the `isValidName` method given above?
>
> - a. null.
> - b. strings having more than 50 characters.
> - c. strings having 50 or fewer characters.
> - d. strings consisting of numbers instead of letters.
>
> B. If you had to choose 3 test cases from the 4 given below, which one will you leave out based on the EP technique?
>
> - a. A string that is 50 characters long
> - b. A string that is 51 characters long
> - c. A string that is 40 characters long
> - d. null

> [!success]- Answer
> A. (d)
>
> Explanation: The description does not mention anything about the content of the string. Therefore, the method is unlikely to behave differently for strings consisting of numbers.
>
> B. (a) or (c)
>
> Explanation: both belong to the same EP.

### Intermediate

When deciding EPs of OOP methods, you need to identify the EPs of all data participants that can potentially influence the behaviour of the method, such as,

- the target object of the method call
- input parameters of the method call
- other data/objects accessed by the method such as global variables. This category may not be applicable if using the black box approach (because the test case designer using the black box approach will not know how the method is implemented).

> [!example] Example
> Consider this method in the `DataStack` class:
> `push(Object o): boolean`
>
> - Adds `o` to the top of the stack if the stack is not full.
> - Returns `true` if the push operation was a success.
> - Throws
>   - `MutabilityException` if the global flag `FREEZE==true`.
>   - `InvalidValueException` if `o` is null.
>
> EPs:
>
> - `DataStack` object: [full] [not full]
> - `o`: [null] [not null]
> - `FREEZE`: [true][false]

> [!example] Example
> Consider a simple Minesweeper app. What are the EPs for the `newGame()` method of the `Logic` component?
>
> As `newGame()` does not have any parameters, the only obvious participant is the `Logic` object itself.
>
> Note that if the glass-box or the grey-box approach is used, other associated objects that are involved in the method might also be included as participants. For example, the `Minefield` object can be considered as another participant of the `newGame()` method. Here, the black-box approach is assumed.
>
> Next, let us identify equivalence partitions for each participant. Will the `newGame()` method behave differently for different `Logic` objects? If yes, how will it differ? In this case, yes, it might behave differently based on the game state. Therefore, the equivalence partitions are:
>
> - `PRE_GAME`: before the game starts, minefield does not exist yet
> - `READY`: a new minefield has been created and the app is waiting for the player’s first move
> - `IN_PLAY`: the current minefield is already in use
> - `WON`, `LOST`: let us assume that `newGame()` behaves the same way for these two values

> [!example] Example
> Consider the `Logic` component of the Minesweeper application. What are the EPs for the `markCellAt(int x, int y)` method? The partitions in **bold** represent valid inputs.
>
> - `Logic`: PRE_GAME, **READY**, **IN_PLAY**, WON, LOST
> - `x`: [MIN_INT..-1] **[0..(W-1)]** [W..MAX_INT] (assuming a minefield size of WxH)
> - `y`: [MIN_INT..-1] **[0..(H-1)]** [H..MAX_INT]
> - `Cell` at `(x,y)`: **HIDDEN**, MARKED, CLEARED

---

## Boundary value analysis

### What

***Boundary Value Analysis (BVA)* is a test case design heuristic that is based on the observation that bugs often result from incorrect handling of boundaries of equivalence partitions.** This is not surprising, as the end points of boundaries are often used in branching instructions, etc., where the programmer can make mistakes.

> [!example] Example
> The `markCellAt(int x, int y)` operation could contain code such as `if (x > 0 && x <= (W-1))` which involves the boundaries of x’s equivalence partitions.

**BVA suggests that when picking test inputs from an equivalence partition, values near boundaries (i.e., boundary values) are more likely to find bugs.**

Boundary values are sometimes called *corner cases*.

#### Exercises

> [!question] Exercise: What BVA recommends
> Boundary value analysis recommends testing *only* values that reside on the equivalence class boundary.
>
> - True
> - False

> [!success]- Answer
> False
>
> Explanation: It does not recommend testing *only* those values *on* the boundary. It merely suggests that values on and around a boundary are more likely to cause errors.

### How

**Typically, you should choose three values around the boundary to test: one value from the boundary, one value just below the boundary, and one value just above the boundary.** The number of values to pick depends on other factors, such as the cost of each test case.

> [!example] Example
> Some examples:
>
> | Equivalence partition | Some possible test values (boundaries are in bold) |
> | --- | --- |
> | [1-12] | 0,**1**,2, 11,**12**,13 |
> | [MIN_INT, 0]<br>(MIN_INT is the minimum possible integer value allowed by the environment) | **MIN_INT**, MIN_INT+1, -1, **0** , 1 |
> | [any non-null String]<br>(assuming string length is the aspect of interest) | **Empty String**, **a String of maximum possible length** |
> | [prime numbers]<br>[“F”]<br>[“A”, “D”, “X”] | No specific boundary<br>No specific boundary<br>No specific boundary |
> | [non-empty Stack]<br>(assuming a fixed size stack) | Stack with: no elements, **one element**, two elements, **no empty spaces**, only one empty space |

---

## Combining test inputs

### Why

**An SUT can take multiple inputs.** You can select values for each input (using equivalence partitioning, boundary value analysis, or some other technique).

> [!example] Example
> An SUT that takes multiple inputs and some values chosen for each input:
>
> - Method to test: `calculateGrade(participation, projectGrade, isAbsent, examScore)`
> - Values to test:
>
>   | Input | Valid values to test | Invalid values to test |
>   | --- | --- | --- |
>   | participation | 0, 1, 19, 20 | 21, 22 |
>   | projectGrade | A, B, C, D, F |  |
>   | isAbsent | true, false |  |
>   | examScore | 0, 1, 69, 70, | 71, 72 |

**Testing all possible combinations is effective but not efficient.** If you test all possible combinations for the above example, you need to test 6x5x2x6=360 cases. Doing so has a higher chance of discovering bugs (i.e., effective) but the number of test cases will be too high (i.e., not efficient). Therefore, **you need smarter ways to combine test inputs that are both effective and efficient.**

### Test input combination strategies

Given below are some basic strategies for generating a set of test cases by combining multiple test inputs.

> [!example] Example
> Let's assume the SUT has the following three inputs and you have selected the given values for testing:
>
> SUT: `foo(char p1, int p2, boolean p3)`
>
> Values to test:
>
> | Input | Values |
> | --- | --- |
> | p1 | a, b, c |
> | p2 | 1, 2, 3 |
> | p3 | T, F |

**The *all combinations* strategy generates test cases for each unique combination of test inputs.**

> [!example] Example
> This strategy generates 3x3x2=18 test cases.
>
> | Test Case | p1 | p2 | p3 |
> | --- | --- | --- | --- |
> | 1 | a | 1 | T |
> | 2 | a | 1 | F |
> | 3 | a | 2 | T |
> | ... | ... | ... | ... |
> | 18 | c | 3 | F |

**The *at least once* strategy includes each test input at least once.**

> [!example] Example
> This strategy generates 3 test cases.
>
> | Test Case | p1 | p2 | p3 |
> | --- | --- | --- | --- |
> | 1 | a | 1 | T |
> | 2 | b | 2 | F |
> | 3 | c | 3 | VV/IV |
>
> VV/IV = Any Valid Value / Any Invalid Value

**The *all pairs* strategy creates test cases so that for any given pair of inputs, all combinations between them are tested.** It is based on the observation that a bug is rarely the result of more than two interacting factors. The resulting number of test cases is lower than the *all combinations* strategy, but higher than the *at least once* approach.

> [!example] Example
> This strategy generates 9 test cases:
>
> > [!note] See steps
> > Let's first consider inputs p1 and p2:
> >
> > | Input | Values |
> > | --- | --- |
> > | p1 | a, b, c |
> > | p2 | 1, 2, 3 |
> >
> > These values can generate 3x3=9 combinations *((a,1)(a,2)(a,3)(b,1)(b,2),...)*, and the test cases should cover all of them.
> >
> > Next, let's consider p1 and p3.
> >
> > | Input | Values |
> > | --- | --- |
> > | p1 | a, b, c |
> > | p3 | T, F |
> >
> > These values can generate 3x2=6 combinations *((a,T)(a,F)(b,T)(b,F),...)*, and the test cases should cover all of them.
> >
> > Similarly, inputs p2 and p3 generate another 6 combinations.
> >
> > The 9 test cases given below cover all the above 9+6+6 combinations.
>
> | Test Case | p1 | p2 | p3 |
> | --- | --- | --- | --- |
> | 1 | a | 1 | T |
> | 2 | a | 2 | T |
> | 3 | a | 3 | F |
> | 4 | b | 1 | F |
> | 5 | b | 2 | T |
> | 6 | b | 3 | F |
> | 7 | c | 1 | T |
> | 8 | c | 2 | F |
> | 9 | c | 3 | T |

A variation of this strategy is to test all pairs of inputs but only for inputs that could influence each other.

> [!example] Example
> Testing all pairs between p1 and p3 only while ensuring all p2 values are tested at least once:
>
> | Test Case | p1 | p2 | p3 |
> | --- | --- | --- | --- |
> | 1 | a | 1 | T |
> | 2 | a | 2 | F |
> | 3 | b | 3 | T |
> | 4 | b | VV/IV | F |
> | 5 | c | VV/IV | T |
> | 6 | c | VV/IV | F |

**The *random* strategy generates test cases using one of the other strategies and then picks a subset randomly** (presumably because the original set of test cases is too big).

**There are other strategies that can be used too.**

### Heuristic: Each valid input at least once in a positive test case

Consider the following scenario.

> [!note]
> SUT: `printLabel(String fruitName, int unitPrice)`
>
> **Selected values for** `fruitName` (invalid values are underlined):
>
> | Values | Explanation |
> | --- | --- |
> | Apple | Label format is round |
> | Banana | Label format is oval |
> | Cherry | Label format is square |
> | Dog | Not a valid fruit |
>
> **Selected values for** `unitPrice`:
>
> | Values | Explanation |
> | --- | --- |
> | 1 | Only one digit |
> | 20 | Two digits |
> | 0 | Invalid because 0 is not a valid price |
> | -1 | Invalid because negative prices are not allowed |

Suppose these are the test cases being considered.

> [!note]
> | Case | fruitName | unitPrice | Expected |
> | --- | --- | --- | --- |
> | 1 | Apple | 1 | Print round label |
> | 2 | Banana | 20 | Print oval label |
> | 3 | Cherry | 0 | Error message “invalid price” |
> | 4 | Dog | -1 | Error message “invalid fruit" |

It looks like the test cases were created using the *at least once* strategy. After running these tests, can you confirm that the square-format label printing is done correctly?

- Answer: No.
- Reason: `Cherry` -- the only input that can produce a square-format label -- is in a negative test case which produces an error message instead of a label. If there is a bug in the code that prints labels in square-format, these tests cases will not trigger that bug.

In this case, a useful heuristic to apply is **each valid input must appear at least once in a positive test case**. `Cherry` is a valid test input and you must ensure that it appears at least once in a positive test case. Here are the updated test cases after applying that heuristic.

> [!note]
> | Case | fruitName | unitPrice | Expected |
> | --- | --- | --- | --- |
> | 1 | Apple | 1 | Print round label |
> | 2 | Banana | 20 | Print oval label |
> | ==2.1== | ==Cherry== | VV | Print ==square== label |
> | 3 | VV | 0 | Error message “invalid price” |
> | 4 | Dog | -1 | Error message “invalid fruit" |
>
> VV/IV = Any Invalid or Valid Value VV = Any Valid Value

### Heuristic: Test invalid inputs individually before combining them

**To verify the SUT is handling a certain invalid input correctly, it is better to test that invalid input without combining it with other invalid inputs.** For example, consider the test case 4 of test cases designed in [Heuristic: each valid input at least once in a positive test case]. After running that test case, can you be sure that the error message “invalid fruit” is caused by the invalid fruitName `Dog`?

- Answer: No
- Reason: Because it could have been (incorrectly) triggered by the other invalid unitPrice of `-1` in that test case, due to a bug in the code.

Therefore, if that test case was intended to verify that the invalid fruitName `Dog` triggers the "invalid fruit" error message, it is better not to include the invalid unitPrice `-1` in that test case at the same time. If the invalid value `-1` needs to be tested, we should test it in a separate test case.

After applying the above insight to our running example, you get the following test cases.

> [!note]
> | Case | fruitName | unitPrice | Expected |
> | --- | --- | --- | --- |
> | 1 | Apple | 1 | Print round label |
> | 2 | Banana | 20 | Print oval label |
> | 2.1 | Cherry | VV | Print square label |
> | 3 | VV | 0 | Error message “invalid price” |
> | ==4== | VV | ==-1== | Error message “invalid price" |
> | ==4.1== | ==Dog== | VV | Error message “invalid fruit" |
>
> VV/IV = Any Invalid or Valid Value VV = Any Valid Value

**This is not to say *never* have more than one invalid input in a test case**. In fact, an SUT might work correctly when only one invalid input is given but not when a certain combination of multiple invalid inputs is given. Hence, it is still useful to have test cases with multiple invalid inputs, *after* you already have confirmed that the SUT works when only one invalid input is given.

***Test invalid inputs individually before combining them*** is the heuristic we learned here. As a test case with multiple invalid inputs *by itself* does not confirm that the SUT works for each of those invalid inputs, you are better off testing the SUT with one-invalid-input-at-a-time first, and if you can afford more test cases, also testing with combinations of invalid inputs.

#### Exercises

> [!question] Exercise: Can define test cases precisely
> Applying the heuristics covered so far, we can determine the precise number of test cases required to test any given SUT effectively.
>
> - True
> - False

> [!success]- Answer
> False
>
> Explanation: These heuristics are, well, heuristics only. They will help you to make better decisions about test case design. However, they are speculative in nature (especially, when testing in black-box fashion) and cannot give you the precise number of test cases.

### Mix

Consider the calculateGrade scenario given below:

> [!note]
> - SUT: `calculateGrade(participation, projectGrade, isAbsent, examScore)`
> - Values to test: invalid values are underlined
>   - participation: 0, 1, 19, 20, 21, 22
>   - projectGrade: A, B, C, D, F
>   - isAbsent: true, false
>   - examScore: 0, 1, 69, 70, 71, 72

To get the first cut of test cases, let’s apply the *at least once* strategy.

> [!note]
> **Test cases for calculateGrade V1**
>
> | Case No. | participation | projectGrade | isAbsent | examScore | Expected |
> | --- | --- | --- | --- | --- | --- |
> | 1 | 0 | A | true | 0 | ... |
> | 2 | 1 | B | false | 1 | ... |
> | 3 | 19 | C | VV/IV | 69 | ... |
> | 4 | 20 | D | VV/IV | 70 | ... |
> | 5 | 21 | F | VV/IV | 71 | Err Msg |
> | 6 | 22 | VV/IV | VV/IV | 72 | Err Msg |
>
> VV/IV = Any Valid or Invalid Value, Err Msg = Error Message

Next, let’s apply the *each valid input at least once in a positive test case* heuristic. Test case 5 has a valid value for `projectGrade=F` that doesn't appear in any other positive test case. Let's replace test case 5 with 5.1 and 5.2 to rectify that.

> [!note]
> **Test cases for calculateGrade V2**
>
> | Case No. | participation | projectGrade | isAbsent | examScore | Expected |
> | --- | --- | --- | --- | --- | --- |
> | 1 | 0 | A | true | 0 | ... |
> | 2 | 1 | B | false | 1 | ... |
> | 3 | 19 | C | VV | 69 | ... |
> | 4 | 20 | D | VV | 70 | ... |
> | ==5.1== | VV | F | VV | VV | ... |
> | ==5.2== | 21 | VV/IV | VV/IV | 71 | Err Msg |
> | 6 | 22 | VV/IV | VV/IV | 72 | Err Msg |
>
> VV = Any Valid Value VV/IV = Any Valid or Invalid Value

Next, you have to apply the *no more than one invalid input in a test case* heuristic. Test cases 5.2 and 6 don't follow that heuristic. Let's rectify the situation as follows:

> [!note]
> **Test cases for calculateGrade V3**
>
> | Case No. | participation | projectGrade | isAbsent | examScore | Expected |
> | --- | --- | --- | --- | --- | --- |
> | 1 | 0 | A | true | 0 | ... |
> | 2 | 1 | B | false | 1 | ... |
> | 3 | 19 | C | VV | 69 | ... |
> | 4 | 20 | D | VV | 70 | ... |
> | 5.1 | VV | F | VV | VV | ... |
> | 5.2 | 21 | ==VV== | ==VV== | ==VV== | Err Msg |
> | ==5.3== | 22 | VV | VV | VV | Err Msg |
> | ==6.1== | VV | VV | VV | 71 | Err Msg |
> | ==6.2== | VV | VV | VV | 72 | Err Msg |

Next, you can assume that there is a dependency between the inputs `examScore` and `isAbsent` such that an absent student can only have `examScore=0`. To cater for the hidden invalid case arising from this, you can add a new test case where `isAbsent=true` and `examScore!=0`. In addition, test cases 3-6.2 should have `isAbsent=false` so that the input remains valid.

> [!note]
> **Test cases for calculateGrade V4**
>
> | Case No. | participation | projectGrade | isAbsent | examScore | Expected |
> | --- | --- | --- | --- | --- | --- |
> | 1 | 0 | A | true | 0 | ... |
> | 2 | 1 | B | false | 1 | ... |
> | 3 | 19 | C | ==false== | 69 | ... |
> | 4 | 20 | D | ==false== | 70 | ... |
> | 5.1 | VV | F | ==false== | VV | ... |
> | 5.2 | 21 | VV | ==false== | VV | Err Msg |
> | 5.3 | 22 | VV | ==false== | VV | Err Msg |
> | 6.1 | VV | VV | ==false== | 71 | Err Msg |
> | 6.2 | VV | VV | ==false== | 72 | Err Msg |
> | ==7== | ==VV== | ==VV== | ==true== | ==!=0== | ==Err Msg== |

#### Exercises

> [!question] Exercise: Statements about test input combinations
> Which one of these contradicts the heuristics recommended when creating test cases with multiple inputs?
>
> - a. All invalid test inputs must be tested together.
> - b. It is OK to combine valid values for different inputs.
> - c. No more than one invalid test input should be in a given test case.
> - d. Each valid test input should appear at least once in a test case that doesn’t have any invalid inputs.

> [!success]- Answer
> a
>
> Explanation: If you test all invalid test inputs together, you will not know if each of the invalid inputs is handled correctly by the SUT. This is because most SUTs return an error message upon encountering the first invalid input.

> [!question] Exercise: Combine test inputs for the `consume` method
> Apply heuristics for combining multiple test inputs to improve the E&E of the following test cases, assuming all 6 values in the table need to be tested. Underlines indicate invalid values. Point out where the heuristics are contradicted and how to improve the test cases.
>
> > [!note]
> > SUT: `consume(food, drink)`
> >
> > | Test case | food | drink |
> > | --- | --- | --- |
> > | TC1 | bread | water |
> > | TC2 | rice | lava |
> > | TC3 | rock | acid |

---

## More

### Testing based on use cases

**Use cases can be used for system testing and acceptance testing**. For example, the main success scenario can be one test case while each variation (due to extensions) can form another test case. However, note that use cases do not specify the exact data entered into the system. Instead, it might say something like `user enters his personal data into the system`. Therefore, the tester has to choose data by considering equivalence partitions and boundary values. The combinations of these could result in one use case producing many test cases.

To increase the E&E of testing, high-priority use cases are given more attention. For example, a scripted approach can be used to test high-priority test cases, while an exploratory approach is used to test other areas of concern that could emerge during testing.

---

## Recap

### Recap

### Exercises

#### Exercises

> [!question] Exercise: Matric numbers
> Assume that students are given a matriculation number according to the following format:
>
> [Faculty Alphabet] [Gender Alphabet] [Serial Number] [Check Alphabet]
>
> E.g. CF1234X
>
> The valid value(s) for each part of the matriculation number is given below:
>
> **Faculty Alphabet:**
>
> - Single capital alphabet
> - Only 'C' to 'G' are valid
>
> **Gender Alphabet:**
>
> - Single capital alphabet
> - Either 'F' or 'M' only
>
> **Serial Number:**
>
> - 4-digits number
> - From 1000 to 9999 only
>
> **Check Alphabet:**
>
> - Single capital alphabet
> - Only 'K', 'H', 'S', 'X' and 'Z' are valid
>
> Assume you are testing the operation `isValidMatric(String matric): boolean`. Identify equivalence partitions and boundary values for the matriculation number.

> [!success]- Answer
> String length: (less than 7 characters), (7 characters), (more than 7 characters)
>
> For those with 7 characters,
>
> - [Faculty Alphabet]: (‘C’, ‘G’), (‘c’, ‘g’), (any other character)
> - [Gender Alphabet]: (‘F’, ‘M’), (‘f’, ‘m’), (any other character)
> - [Serial Number]: (1000-9999), (0000-0999), (any other 4-characters string)
> - [Check Alphabet]: ('K', 'H', 'S', ‘X’, 'Z'), ('k', 'h', ’s’, ‘x’, 'z'), (any other character)

> [!question] Exercise: isValidDate
> Identify a set of equivalence partitions for testing the `isValidDate(String date)` method. The method checks if the parameter `date` is a day that falls in the period 1880/01/01 to 2030/12/31 (both inclusive). The date is given in the format yyyy/mm/dd.

> [!success]- Answer
> **Initial partitions**: [null] [10 characters long] [shorter than 10 characters] [longer than 10 characters]
>
> For 10-character strings:
>
> - c1-c4: [not an integer] [less than 1880] [1880-2030 excluding leap years] [leap years within 1880-2030 period] [2030-9999]
> - c5: [‘/’] [not ‘/’]
> - c6-c7: [not an integer] [less than 1] [2] [31-day months: 1,3,5,7,8,10,12] [30-day months: 4,6,9,11] [13-99]
> - c8: [‘/’] [ not ‘/’]
> - c9-c10: [not an integer] [less than 1] [1-28] [29] [30] [31] [more than 31]
>
> In practice, we often use ‘trusted’ library functions (e.g. those that come with the Java JDK or .NET framework) to convert strings into dates. In such cases, our testing need not be as thorough as those suggested by the above analysis. However, this kind of thorough testing is required if you are the person implementing such a trusted component.

> [!question] Exercise: Dispatch resources
> Given below is the overview of the method `dispatch(Resource, Task)`, from an emergency management system (e.g. a system used by those who handle emergency calls from the public about incidents such as fires, possible burglaries, domestic disturbances, etc.). A task might need multiple resources of multiple types. For example, the task ‘fire at Clementi MRT’ might need two fire engines and one ambulance.
>
> - `dispatch(Resource r, Task t): void`
> - Overview: This method dispatches the Resource `r` to the Task `t`. Since this can dispatch only one resource, it needs to be used multiple times should the task need multiple resources.
>
> Imagine you are designing test cases to test the method `dispatch(Resource, Task)`. Taking into account equivalence partitions and boundary values, which different inputs will you combine to test the method?

> [!success]- Answer
> | Test input for r | Test input for t |
> | --- | --- |
> | - A resource required by the task<br>- A resource not required by the task<br>- A resource already dispatched for another task<br>- null | - A fully dispatched task<br>- A task requiring one more resource<br>- A task with no resources dispatched<br>Considering the resource types required<br>- A task requiring only one type of resource<br>- A task requiring multiple types of resources<br>- null |

> [!question] Exercise: transferTable
> Given below is an operation description taken from a restaurant booking system. Use equivalence partitions and the boundary value analysis technique to design a set of test cases for it.
>
> - `boolean transferTable(Booking b, Table t)`
> - Description: Used to transfer a Booking `b` to Table `t`, if `t` has enough room.
> - Preconditions: `t` has room for `b`, `b.getTable() != t`
> - Postconditions: `b.getTable() == t`

> [!success]- Answer
> **Equivalence partitions**
>
> - Booking:
>   - Invalid: null, not null and `b.getTable == t`
>   - Valid: not null and `b.getTable != t`
> - Table:
>   - Invalid: null, not vacant, vacant but doesn’t have enough room
>   - Valid: vacant and has enough room
>
> **Boundary values:**
>
> - Booking:
>   - Invalid: null, not null and `b.getTable == t`
>   - Valid: not null and `b.getTable != t`
> - Table:
>   - Invalid: null, not vacant, (booking size == table size + 1)
>   - Valid: (booking size == table size), (booking size == table size-1)
>
> **Test cases:**
>
> | Test case | Booking | Table |
> | --- | --- | --- |
> | 1 | null | Any valid |
> | 2 | not null and b.getTable==t | Any valid |
> | 3 | Any valid | null |
> | 4 | Any valid | not vacant |
> | 5 | Any valid | (booking size == table size + 1) |
> | 6 | Any valid | (booking size == table size) |
> | 7 | Any valid | (booking size == table size - 1) |
>
> Note: We can use Bookings of different sizes for different test cases so that we increase the chance of finding bugs. If there is a minimum and maximum booking size, we should include them in those test cases.

> [!question] Exercise: add(Item)
> Assume you are testing the `add(Item)` method specified below.
>
> ![itemList](assets/testCaseDesign/itemList.png)
>
> Assume `i` to be the Item being added.
>
> **Preconditions:**
>
> - `i != null` [throws `InvalidItemException` if `i == null`]
> - `contains(i) == false` [throws `DuplicateItemException` if `contains(i) == true`]
> - `count() < 10` [throws `ListFullException` if `count() == 10`]
>
> **Postconditions:**
>
> - `contains(i) == true`
> - `new count() == old count() + 1`
>
> **Invariants:** (an “invariant” is true before and after the method invocation).
>
> - `0 <= count() <= 10`
>
> (a) What are the equivalence partitions relevant to testing the `add(Item)` method?
>
> (b) What are the boundary and non-boundary values you will use to test the `add(Item)` method?
>
> (c) Design a set of test cases to test the `add(Item)` method by considering the equivalence partitions and boundary values from your answers to (a) and (b) above.

> [!success]- Answer
> (a)
>
> `i`: `i != null`, `i == null` `list`: `contains(i) == true`, `contains(i) == false`, `count() < 10`, `count() == 10`
>
> `list == null` should NOT be considered.
>
> (b)
>
> `list`: `count() == 0`, `count() == 9`, `count() == 10`; `count() == [1|2|3|4|5|6|7|8]` (1 preferred)
>
> (c)
>
> ![count](assets/testCaseDesign/count.png)

> [!question] Exercise: setWife
> Use equivalence partitions and boundary values to choose test inputs for testing the `setWife` operation in the `Man` class.
>
> ![manWoman](assets/testCaseDesign/manWoman.png)

> [!success]- Answer
> ![manWomanPartitions](assets/testCaseDesign/manWomanPartitions.png)
>
> Partitioning ‘married’ as ‘to the same woman’ and ‘to a different woman’ seems redundant at first. Arguments for having it:
>
> - The behavior (e.g. the error message shown) may be different in those two situations.
> - The ‘to the same woman’ partition has a risk of misunderstanding between developer and user. For example, the developer might think it is OK to ignore the request while the users might expect to see an error message.

> [!question] Exercise: Pre-Release Game
> If you download a pre-release version of a new game (executable file) to do a test drive and submit bug reports, you would be doing
>
> - [ ] a. white-box exploratory testing
> - [ ] b. gray-box beta testing
> - [ ] c. black-box exploratory testing
> - [ ] d. black-box scripted testing

> [!success]- Answer
> c
>
> Explanation: Since it is an executable only, you are unlikely to have knowledge of its internal workings. Therefore, your testing is most likely to be black-box testing. A ‘test drive’ sounds like exploratory testing rather than scripted testing.

> [!question] Exercise: True or False?
> We can apply the equivalence partitioning technique in white-box fashion.
>
> - True
> - False

> [!success]- Answer
> True
>
> Explanation: In fact, when we know about how the SUT is implemented, we can make more informed decisions about partitioning test inputs into equivalence partitions. White-box equivalence partitioning is less speculative than black-box equivalence partitioning.

> [!question] Exercise: Design test cases for the `day` parameter
> 1. What are the *equivalence partitions* for the parameter `day` of this method?
>
>   ```java
>   /**
>    * Returns true if the three values represent a valid day
>    */
>   boolean isValidDay(int year, int month, int day) {
>
>   }
>   ```
> 2. What are the *boundary values* for the parameter `day` in the question above?
> 3. Give 10 test inputs you would use for the parameter `day` in the question above.
