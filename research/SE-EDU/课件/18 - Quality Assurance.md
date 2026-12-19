---
title: "SE-EDU: Quality Assurance"
source: "https://se-education.org/se-book/qualityAssurance/index.html"
book: "Software Engineering for Self-Directed Learners (SE-EDU)"
---

> [!info] Source
> Converted from [SE-EDU: Software Engineering for Self-Directed Learners — Quality Assurance](https://se-education.org/se-book/qualityAssurance/index.html).

# Quality assurance

---

## Introduction

### What

**Software *Quality Assurance* (QA) is the process of ensuring that the software being built has the required levels of quality.**

While testing is the most common activity used in QA, there are other complementary techniques such as *static analysis, code reviews,* and *formal verification*.

### Validation versus verification

**Quality Assurance = Validation + Verification**

QA involves checking two aspects:

1. Validation: are you *building the right system* i.e., are the requirements correct?
2. Verification: are you *building the system right* i.e., are the requirements implemented correctly?

Whether something belongs under validation or verification is not that important. What is more important is that both are done, instead of limiting to only verification (i.e., remember that the requirements can be wrong too).

#### Exercises

> [!question] Exercise: Statements about validation and verification
> Choose the correct statements about validation and verification.
>
> - [ ] a. Validation: Are we building the right product?, Verification: Are we building the product right?
> - [ ] b. It is very important to clearly distinguish between validation and verification.
> - [ ] c. The important thing about validation and verification is to remember to pay adequate attention to both.
> - [ ] d. Developer-testing is more about verification than validation.
> - [ ] e. QA covers both validation and verification.
> - [ ] f. A system crash is more likely to be a verification failure than a validation failure.

> [!success]- Answer
> (a)~~(b)~~(c)(d)(e)(f)
>
> Explanation:
>
> Whether something belongs under validation or verification is not that important. What is more important is that we do both.
>
> Developer testing is more about finding bugs in the code, rather than bugs in the requirements.
>
> In QA, system testing is more about verification (does the system follow the specification?) and acceptance testing is more about validation (does the system solve the user’s problem?).
>
> A system crash is more likely to be a bug in the code, not in the requirements.

---

## Code reviews

### What

**Code review is the systematic examination of code with the intention of finding where the code can be improved.**

Reviews can be done in various forms. Some examples below:

- **Pull Request reviews**
  - Project Management Platforms such as GitHub and BitBucket allow the new code to be proposed as *Pull Requests* and provide the ability for others to review the code in the PR.
- **In pair programming**
  - As pair programming involves two programmers working on the same code at the same time, there is an implicit review of the code by the other member of the pair.

- **Formal inspections**
  - Inspections involve a group of people systematically examining project artifacts to discover defects. Members of the inspection team play various roles during the process, such as:
    - the author - the creator of the artifact
    - the moderator - the planner and executor of the inspection meeting
    - the secretary - the recorder of the findings of the inspection
    - the inspector/reviewer - the one who inspects/reviews the artifact

Advantages of code review over testing:

- It can detect functionality defects as well as other problems such as coding standard violations.
- It can verify non-code artifacts and incomplete code.
- It does not require test drivers or stubs.

Disadvantages:

- It is a manual process and therefore, error prone.

#### Resources

- [**10 tips for reviewing code you don’t like**](https://developers.redhat.com/blog/2019/07/08/10-tips-for-reviewing-code-you-dont-like/) - a blog post by David Lloyd (a Red Hat developer).

---

## Static analysis

### What

> [!abstract] Definition
> **Static analysis**: Static analysis is the analysis of code without actually executing the code.

**Static analysis of code can find useful information such as unused variables**, unhandled exceptions, style errors, and statistics. Most modern IDEs come with some inbuilt static analysis capabilities. For example, an IDE can highlight unused variables as you type the code into the editor.

The term *static* in static analysis refers to the fact that the code is analyzed without executing the code. **In contrast, *dynamic analysis* requires the code to be executed to gather additional information about the code** e.g., performance characteristics.

**Higher-end static analysis tools (static analyzers) can perform more complex analysis such as locating potential bugs**, memory leaks, inefficient code structures, etc.

> [!example] Example
> Some example static analyzers for Java: [CheckStyle](http://checkstyle.sourceforge.net/), [PMD](https://pmd.github.io/), [FindBugs](http://findbugs.sourceforge.net/)

***Linters* are a subset of static analyzers** that specifically aim to locate areas where the code can be made 'cleaner'.

---

## Formal verification

### What

**Formal verification uses mathematical techniques to prove the correctness of a program.**

> [!note] An introduction to Formal Methods
> by [Eric Hehner](http://www.cs.utoronto.ca/~hehner/)

Advantages:

- **Formal verification can be used to prove the absence of errors**. In contrast, testing can only prove the presence of errors, not their absence.

Disadvantages:

- It only proves the compliance with the specification, but not the actual utility of the software.
- It requires highly specialized notations and knowledge which makes it an expensive technique to administer. Therefore, **formal verifications are more commonly used in safety-critical software such as flight control systems**.

#### Exercises

> [!question] Exercise: Absence of errors
> Testing cannot prove the absence of errors. It can only prove the presence of errors. However, formal methods can prove the absence of errors.
>
> - True
> - False

> [!success]- Answer
> True
>
> Explanation: While using formal methods is more expensive than testing, it can indeed prove the correctness of a piece of software conclusively, in certain contexts. Getting such proof via testing requires exhaustive testing, which is not practical to do in most cases.
