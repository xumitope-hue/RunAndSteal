---
title: "SE-EDU: Refactoring"
source: "https://se-education.org/se-book/refactoring/index.html"
book: "Software Engineering for Self-Directed Learners (SE-EDU)"
---

> [!info] Source
> Converted from [SE-EDU: Software Engineering for Self-Directed Learners — Refactoring](https://se-education.org/se-book/refactoring/index.html).

# Refactoring

### What

**The process of restructuring code in small steps without modifying its external behavior is called *refactoring*.** Refactoring is needed because the first version of the code you write may not be of production quality. It is OK to first concentrate on making the code work, rather than worry over the quality of the code, as long as you improve the quality later.

- **Refactoring is not rewriting**: Discarding poorly-written code entirely and re-writing it from scratch is not refactoring because refactoring needs to be done in small steps.
- **Refactoring is not bug fixing**: By definition, refactoring is different from bug fixing or any other modifications that alter the external behavior (e.g. adding a feature) of the component in concern.

**Refactoring code can have many secondary benefits** e.g.

- hidden bugs become easier to spot
- improve performance (sometimes, simpler code runs faster than complex code because simpler code is easier for the compiler to optimize).

Given below are two common refactorings (more).

> [!example] Example
> Refactoring Name: **Consolidate Duplicate Conditional Fragments**
>
> Situation: The same fragment of code is in all branches of a conditional expression.
>
> Method: Move it outside of the expression.
>
> Example:
>
> **Java**
>
> | ```java<br>if (isSpecialDeal()) {<br>total = price * 0.95;<br>send();<br>} else {<br>total = price * 0.98;<br>send();<br>}<br>``` | → | ```java<br>if (isSpecialDeal()) {<br>total = price * 0.95;<br>} else {<br>total = price * 0.98;<br>}<br>send();<br>``` |
> | --- | --- | --- |
>
> **Python**
>
> | ```python<br>if is_special_deal:<br>total = price * 0.95<br>send()<br>else:<br>total = price * 0.98<br>send()<br>``` | → | ```python<br>if is_special_deal:<br>total = price * 0.95<br>else:<br>total = price * 0.98<br>send()<br>``` |
> | --- | --- | --- |

> [!example] Example
> Refactoring Name: **Extract Method**
>
> Situation: You have a code fragment that can be grouped together.
>
> Method: Turn the fragment into a method whose name explains the purpose of the method.
>
> Example:
>
> **Java**
>
> ```java
> void printOwing() {
>     printBanner();
>
>     // print details
>     System.out.println("name:    " + name);
>     System.out.println("amount    " + getOutstanding());
> }
> ```
>
> ```java
> void printOwing() {
>     printBanner();
>     printDetails(getOutstanding());
> }
>
> void printDetails(double outstanding) {
>     System.out.println("name:    " + name);
>     System.out.println("amount    " + outstanding);
> }
> ```
>
> **Python**
>
> ```python
> def print_owing():
>     print_banner()
>
>     # print details
>     print("name:    " + name)
>     print("amount    " + get_outstanding())
> ```
>
> ```python
> def print_owing():
>     print_banner()
>     print_details(get_outstanding())
>
> def print_details(amount):
>     print("name:    " + name)
>     print("amount    " + amount)
> ```

**Tip:** Some IDEs have builtin support for basic refactorings such as automatically renaming a variable/method/class in all places it has been used.

Refactoring, even if done with the aid of an IDE, may still result in regressions. Therefore, each small refactoring should be followed by regression testing.

#### Exercises

> [!question] Exercise: Results of Refactoring
> Choose the correct statements.
>
> - [ ] a. Refactoring can improve understandability
> - [ ] b. Refactoring can uncover bugs
> - [ ] c. Refactoring can result in better performance
> - [ ] d. Refactoring can change the number of methods/classes

> [!success]- Answer
> a, b, c, d
>
> Explanation:
>
> - (a, b, c) Although the primary aim of refactoring is to improve the internal code structure, there are other secondary benefits.
> - (d) Some refactorings result in adding/removing methods/classes.

> [!question] Exercise: Do you agree with the following statement? Refactoring and regression testing
> Do you agree with the following statement? Justify your answer.
>
> Statement: `Whenever you refactor code to fix bugs, you need not do regression testing if the bug fix was minor.`

> [!tip]- Hint
> There are two flaws in the given statement.

> [!success]- Answer
> DISAGREE.
>
> 1. Even a minor change can have major repercussions on the system. You MUST do regression testing after each change, no matter how minor it is.
> 2. Fixing bugs is technically not refactoring.

> [!question] Exercise: Explain Refactoring
> Explain what refactoring is and why it is not the same as rewriting, bug fixing, or adding features.

### How

**There are refactoring catalogs** listing various refactorings. Given below are some commonly used refactorings.

1. [Consolidate Conditional Expression](https://refactoring.com/catalog/consolidateConditionalExpression.html)
2. [Decompose Conditional](https://refactoring.com/catalog/decomposeConditional.html)
3. [Inline Method](https://refactoring.com/catalog/inlineMethod.html)
4. [Remove Double Negative](https://refactoring.com/catalog/removeDoubleNegative.html)
5. [Replace Magic Literal](https://refactoring.com/catalog/replaceMagicLiteral.html)
6. [Replace Nested Conditional with Guard Clauses](https://refactoring.com/catalog/replaceNestedConditionalWithGuardClauses.html)
7. [Replace Parameter with Explicit Methods](https://refactoring.com/catalog/replaceParameterWithExplicitMethods.html)
8. [Reverse Conditional](https://refactoring.com/catalog/reverseConditional.html)
9. [Split Loop](https://refactoring.com/catalog/splitLoop.html)
10. [Split Temporary Variable](https://refactoring.com/catalog/splitVariable.html)

### When

**One way to identify refactoring opportunities is by *code smells*.**

> A *code smell* is a surface indication that usually corresponds to a deeper problem in the system.
> First, a smell is by definition something that's quick to spot. Second, smells don't always indicate a problem.
>
> --adapted from [https://martinfowler.com/bliki/CodeSmell.html](https://martinfowler.com/bliki/CodeSmell.html)

An example (from the same source as above) is the code smell *data class* i.e., a class with all data and no behavior. When you encounter the such a class, you can explore if refactoring it to move the corresponding behavior into that class is appropriate. Some more examples:

- [Long Method](https://refactoring.guru/smells/long-method)
- [Large Class](https://refactoring.guru/smells/large-class)
- [Primitive Obsession](https://refactoring.guru/smells/primitive-obsession)
- [Temporary Field](https://refactoring.guru/smells/temporary-field)
- [Shotgun Surgery](https://refactoring.guru/smells/shotgun-surgery)

**Periodic refactoring is a good way to pay off the *technical debt*** a codebase has accumulated.

> Software systems are prone to the build up of **cruft** - deficiencies in internal quality that make it harder than it would ideally be to modify and extend the system further. Technical Debt is a metaphor, coined by Ward Cunningham, that frames how to think about dealing with this cruft, thinking of it like a financial debt. The extra effort that it takes to add new features is the interest paid on the debt.
>
> --[https://martinfowler.com/bliki/TechnicalDebt.html](https://martinfowler.com/bliki/TechnicalDebt.html)

While it is important to refactor frequently so as to avoid the accumulation of ‘messy’ code (aka technical debt), an important question is how much refactoring is *too much* refactoring? **It is too much refactoring when the benefits no longer justify the cost.** The costs and the benefits depend on the context. That is why some refactorings are ‘opposites’ of each other (e.g., [*extract method*](https://refactoring.com/catalog/extractMethod.html) vs [*inline method*](https://refactoring.com/catalog/inlineMethod.html)).

#### Resources

- A list of code smells, symptoms, and remedies: [https://refactoring.guru/refactoring/smells](https://refactoring.guru/refactoring/smells)

#### Exercises

> [!question] Exercise: ‘Extract method’ and ‘Inline method’ refactorings
> ‘Extract method’ and ‘Inline method’ refactorings
>
> - a. are opposites of each other.
> - b. sound like opposites but are not.

> [!success]- Answer
> a
