---
title: "SE-EDU: Integration"
source: "https://se-education.org/se-book/integration/index.html"
book: "Software Engineering for Self-Directed Learners (SE-EDU)"
---

> [!info] Source
> Converted from [SE-EDU: Software Engineering for Self-Directed Learners — Integration](https://se-education.org/se-book/integration/index.html).

# Integration

---

## Introduction

### What

**Combining parts of a software product to form a whole is called *integration***. It is also one of the most troublesome tasks and it rarely goes smoothly.

---

## Approaches

### Late and one time versus early and frequent

**In terms of timing and frequency, there are two general approaches to integration: *late and one-time*, *early and frequent*.**

***Late and one-time*: wait till all components are completed and integrate all finished components near the end of the project.**

> [!important] Important
> This approach is not recommended because integration often causes many component incompatibilities (due to previous miscommunications and misunderstandings) to surface which can lead to delivery delays i.e., Late integration → incompatibilities found → major rework required → cannot meet the delivery date.

***Early and frequent*: integrate early and evolve each part in parallel, in small steps, re-integrating frequently.**

> [!example] Example
> A *walking skeleton *(it has all the high-level components needed for the first version in their minimal form, compiles, and runs but may not produce any useful output yet)** can be written first. This can be done by one developer, possibly the one in charge of integration. After that, all developers can flesh out the skeleton in parallel, adding one feature at a time. After each feature is done, simply integrate the new code into the main system.

### Big-bang versus incremental integration

***Big-bang integration*: integrate all (or too many) components at the same time.** More generally, integrating too many changes at the same time.

> [!important] Important
> Big-bang is not recommended because it will uncover too many problems at the same time which could make debugging and bug-fixing more complex than when problems are uncovered incrementally.

***Incremental integration*: integrate a few components at a time.** More generally, integrating changes gradually. This approach is better than big-bang integration because it surfaces integration problems in a more manageable way.

#### Exercises

> [!question] Exercise: Big-bang integration in school projects
> Give two arguments in support and two arguments against the following statement.
>
> *Because there is no external client, it is OK to use big bang integration for a school project.*

> [!success]- Answer
> Arguments for:
>
> - It is relatively simple; even big-bang can succeed.
> - Project duration is short; there is not enough time to integrate in steps.
> - The system is non-critical, non-production (demo only); the cost of integration issues is relatively small.
>
> Arguments against:
>
> - Inexperienced developers; big-bang more likely to fail.
> - Too many problems may be discovered too late. Submission deadline (fixed) can be missed.
> - Team members have not worked together before; increases the probability of integration problems.

### Top-down versus bottom-up integration

![approaches](assets/integration/approaches.png)

**Based on the order in which components are integrated, incremental integration can be done in three ways.**

***Top-down* integration: higher-level components are integrated before bringing in the lower-level components.** One advantage of this approach is that higher-level problems can be discovered early. One disadvantage is that this requires the use of stubs in place of lower level components until the real lower-level components are integrated into the system. Otherwise, higher-level components cannot function as they depend on lower level ones.

***Bottom-up* integration: the reverse of top-down integration.** Note that when integrating lower level components, drivers *(additional code written to provide inputs to a component via an API)* may be needed to test the integrated components because the UI may not be integrated yet, just like how top-down integration needs stubs.

***Sandwich* integration: a mix of the top-down and bottom-up approaches.** The idea is to do both top-down and bottom-up so as to 'meet' in the middle.

#### Exercises

> [!question] Exercise: Suggest an integration strategy
> Suggest an integration strategy for the system represented by the following diagram. You need not follow a strict top-down, bottom-up, sandwich, or big bang approach. Dashed arrows represent dependencies between classes.
>
> Also take into account the following facts in your test strategy:
>
> - `HospitalUI` will be developed early, so as to get customer feedback early.
> - `HospitalFacade` shields the UI from the complexities of the application layer. It simply redirects the method calls received to the appropriate classes below.
> - `IO_Helper` is to be reused from an earlier project, with minor modifications.
> - Development of the `OutPatient` component has been outsourced, and its delivery is not expected until the 2nd half of the project.
>
> ![hospital](assets/integration/hospital.png)

> [!success]- Answer
> There can be many acceptable answers to this question. But any good strategy should consider at least some of the following:
>
> - Because `HospitalUI` will be developed early, it’s OK to integrate it early, using stubs, rather than wait for the rest of the system to finish. (i.e., a top-down integration is suitable for `HospitalUI`)
> - Because `HospitalFacade` is unlikely to have a lot of business logic, it may not be worth to write stubs to test it (i.e., a bottom-up integration is better for `HospitalFacade`).
> - Because `IO_Helper` is to be reused from an earlier project, you can finish it early. This is especially suitable since there are many classes that use it. Therefore `IO_Helper` can be integrated with the dependent classes in bottom-up fashion.
> - Because the `OutPatient` class may be delayed, you may have to integrate `PatientMgr` using a stub.
> - `TypeA`, `TypeB`, and `TypeC` seem to be tightly coupled. It may be a good idea to test them together.
>
> Given below is one possible integration test strategy. The relative positioning of items is used to indicate a rough timeline.
>
> ![hospitalIntegration](assets/integration/hospitalIntegration.png)

> [!question] Exercise: Integration order
> Consider the architecture given below. Describe the order in which components will be integrated with one another if the following integration strategies were adopted.
>
> a) top-down
>
> b) bottom-up
>
> c) sandwich
>
> Note that dashed arrows show dependencies (e.g., A depends on B, C and D, and is therefore higher-level than B, C and D).
>
> ![abc](assets/integration/abc.png)

> [!success]- Answer
> a) Diagram:
>
> ![aAnswer](assets/integration/aAnswer.png)
>
> b) Diagram:
>
> ![bAnswer](assets/integration/bAnswer.png)
>
> c) Diagram:
>
> ![cAnswer](assets/integration/cAnswer.png)

---

## Build Automation

### What

**Build automation tools automate the steps of the build process, usually by means of build scripts.**

In a non-trivial project, building a product from its source code can be a complex multistep process. For example, it can include steps such as: pull code from the revision control system, compile, link, run automated tests, automatically update release documents (e.g., build number), package into a distributable, push to repo, deploy to a server, delete temporary files created during building/testing, email developers of the new build, and so on. Furthermore, this build process can be done ‘on demand’, it can be scheduled (e.g., every day at midnight) or it can be triggered by various events (e.g., triggered by a code push to the revision control system).

Some of these build steps such as compiling, linking and packaging, are already automated in most modern IDEs. For example, several steps happen automatically when the ‘build’ button of the IDE is clicked. Some IDEs even allow customization of this build process to some extent.

However, most big projects use specialized build tools to automate complex build processes.

> [!example] Example
> Some popular build tools relevant to Java developers: [Gradle](https://gradle.org/), [Maven](http://maven.apache.org/), [Apache Ant](http://ant.apache.org/), [GNU Make](http://www.gnu.org/software/make/)
>
> Some other build tools: Grunt (JavaScript), Rake (Ruby)

**Some build tools also serve as *dependency management tools***. Modern software projects often depend on third party libraries that evolve constantly. That means developers need to download the correct version of the required libraries and update them regularly. Therefore, dependency management is an important part of build automation. Dependency management tools can automate that aspect of a project.

> [!example] Example
> Maven and Gradle, in addition to managing the build process, can play the role of dependency management tools too.

#### Resources

- [**Gradle tutorial from se-edu/guides**](https://se-education.org/guides/tutorials/gradle.html)

### Continuous integration and continuous deployment

**An extreme application of build automation is called *continuous integration (CI)* in which integration, building, and testing happens automatically after each code change.**

**A natural extension of CI is *Continuous Deployment (CD)* where the changes are not only integrated continuously, but also deployed to end-users at the same time.**

> [!example] Example
> Some examples of CI/CD tools: [Travis](https://travis-ci.org/), [Jenkins](http://jenkins-ci.org), [Appveyor](https://www.appveyor.com), [CircleCI](https://circleci.com), [GitHub Actions](https://github.com/features/actions)

---

## More

### Review

#### Exercises

> [!question] Exercise: Which is the recommended integration approach in general?
> #### Prerequisites
>
> > [!note]- Integration: Approaches: Big-bang vs Incremental Approach
> > **Implementation → Integration → Approaches →
> > **
> >
> > ### Big-bang versus incremental integration
> >
> > ***Big-bang integration*: integrate all (or too many) components at the same time.** More generally, integrating too many changes at the same time.
> >
> > > [!important] Important
> > > Big-bang is not recommended because it will uncover too many problems at the same time which could make debugging and bug-fixing more complex than when problems are uncovered incrementally.
> >
> > ***Incremental integration*: integrate a few components at a time.** More generally, integrating changes gradually. This approach is better than big-bang integration because it surfaces integration problems in a more manageable way.
> >
> > #### Exercises
> >
> > > [!question] Exercise: Big-bang integration in school projects
> > > Give two arguments in support and two arguments against the following statement.
> > >
> > > *Because there is no external client, it is OK to use big bang integration for a school project.*
> >
> > > [!success]- Answer
> > > Arguments for:
> > >
> > > - It is relatively simple; even big-bang can succeed.
> > > - Project duration is short; there is not enough time to integrate in steps.
> > > - The system is non-critical, non-production (demo only); the cost of integration issues is relatively small.
> > >
> > > Arguments against:
> > >
> > > - Inexperienced developers; big-bang more likely to fail.
> > > - Too many problems may be discovered too late. Submission deadline (fixed) can be missed.
> > > - Team members have not worked together before; increases the probability of integration problems.
>
> > [!note]- Integration: Approaches: Late vs Early Approach
> > **Implementation → Integration → Approaches →
> > **
> >
> > ### Late and one time versus early and frequent
> >
> > **In terms of timing and frequency, there are two general approaches to integration: *late and one-time*, *early and frequent*.**
> >
> > ***Late and one-time*: wait till all components are completed and integrate all finished components near the end of the project.**
> >
> > > [!important] Important
> > > This approach is not recommended because integration often causes many component incompatibilities (due to previous miscommunications and misunderstandings) to surface which can lead to delivery delays i.e., Late integration → incompatibilities found → major rework required → cannot meet the delivery date.
> >
> > ***Early and frequent*: integrate early and evolve each part in parallel, in small steps, re-integrating frequently.**
> >
> > > [!example] Example
> > > A *walking skeleton *(it has all the high-level components needed for the first version in their minimal form, compiles, and runs but may not produce any useful output yet)** can be written first. This can be done by one developer, possibly the one in charge of integration. After that, all developers can flesh out the skeleton in parallel, adding one feature at a time. After each feature is done, simply integrate the new code into the main system.
>
> > [!note]- Integration: Approaches: Top-down vs Bottom-up Approach
> > **Implementation → Integration → Approaches →
> > **
> >
> > ### Top-down versus bottom-up integration
> >
> > ![approaches](assets/integration/approaches.png)
> >
> > **Based on the order in which components are integrated, incremental integration can be done in three ways.**
> >
> > ***Top-down* integration: higher-level components are integrated before bringing in the lower-level components.** One advantage of this approach is that higher-level problems can be discovered early. One disadvantage is that this requires the use of stubs in place of lower level components until the real lower-level components are integrated into the system. Otherwise, higher-level components cannot function as they depend on lower level ones.
> >
> > ***Bottom-up* integration: the reverse of top-down integration.** Note that when integrating lower level components, drivers *(additional code written to provide inputs to a component via an API)* may be needed to test the integrated components because the UI may not be integrated yet, just like how top-down integration needs stubs.
> >
> > ***Sandwich* integration: a mix of the top-down and bottom-up approaches.** The idea is to do both top-down and bottom-up so as to 'meet' in the middle.
> >
> > #### Exercises
> >
> > > [!question] Exercise: Suggest an integration strategy
> > > Suggest an integration strategy for the system represented by the following diagram. You need not follow a strict top-down, bottom-up, sandwich, or big bang approach. Dashed arrows represent dependencies between classes.
> > >
> > > Also take into account the following facts in your test strategy:
> > >
> > > - `HospitalUI` will be developed early, so as to get customer feedback early.
> > > - `HospitalFacade` shields the UI from the complexities of the application layer. It simply redirects the method calls received to the appropriate classes below.
> > > - `IO_Helper` is to be reused from an earlier project, with minor modifications.
> > > - Development of the `OutPatient` component has been outsourced, and its delivery is not expected until the 2nd half of the project.
> > >
> > > ![hospital](assets/integration/hospital.png)
> >
> > > [!success]- Answer
> > > There can be many acceptable answers to this question. But any good strategy should consider at least some of the following:
> > >
> > > - Because `HospitalUI` will be developed early, it’s OK to integrate it early, using stubs, rather than wait for the rest of the system to finish. (i.e., a top-down integration is suitable for `HospitalUI`)
> > > - Because `HospitalFacade` is unlikely to have a lot of business logic, it may not be worth to write stubs to test it (i.e., a bottom-up integration is better for `HospitalFacade`).
> > > - Because `IO_Helper` is to be reused from an earlier project, you can finish it early. This is especially suitable since there are many classes that use it. Therefore `IO_Helper` can be integrated with the dependent classes in bottom-up fashion.
> > > - Because the `OutPatient` class may be delayed, you may have to integrate `PatientMgr` using a stub.
> > > - `TypeA`, `TypeB`, and `TypeC` seem to be tightly coupled. It may be a good idea to test them together.
> > >
> > > Given below is one possible integration test strategy. The relative positioning of items is used to indicate a rough timeline.
> > >
> > > ![hospitalIntegration](assets/integration/hospitalIntegration.png)
> >
> > > [!question] Exercise: Integration order
> > > Consider the architecture given below. Describe the order in which components will be integrated with one another if the following integration strategies were adopted.
> > >
> > > a) top-down
> > >
> > > b) bottom-up
> > >
> > > c) sandwich
> > >
> > > Note that dashed arrows show dependencies (e.g., A depends on B, C and D, and is therefore higher-level than B, C and D).
> > >
> > > ![abc](assets/integration/abc.png)
> >
> > > [!success]- Answer
> > > a) Diagram:
> > >
> > > ![aAnswer](assets/integration/aAnswer.png)
> > >
> > > b) Diagram:
> > >
> > > ![bAnswer](assets/integration/bAnswer.png)
> > >
> > > c) Diagram:
> > >
> > > ![cAnswer](assets/integration/cAnswer.png)
>
> Which is the recommended integration approach in general?
>
> - a. Early, big bang, and frequent
> - b. Early, incremental, and frequent
> - c. Late, top down, one time

> [!success]- Answer
> b
