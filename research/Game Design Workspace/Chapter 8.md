# Chapter 8: Digital Prototyping

Now that you have some experience creating physical prototypes, you can see their usefulness in thinking through your design and getting early feedback from players. However, physical prototypes have their limitations; if your final game will be released on a digital platform, at some point in the development process, you will need to create a **digital prototype** of your concept. This does not mean starting from scratch—your physical prototype helped you to formalize and test the foundation of your game mechanics. The digital prototype extends that design work into a digital form and allows you to test the essence of your game in its intended format. The understanding of your formal system gained from the physical prototyping experience will breathe life into the designs for your digital game. It will inform the decisions you make and give you ideas you would otherwise have never thought of.

As part of your digital prototyping process, you will want to build models of core systems that you have questions about: game logic, special physics, environments, levels, etc. Additionally, two of the core tasks of digital prototyping will be envisioning your gameplay using the input and output devices of your digital platform. This means prototyping your control systems, such as keyboards, mice, multitouch, gesture, proprietary controllers, etc. It also means visualizing your gameplay in the form of an intuitive, responsive digital interface.

An important thing to keep in mind when you are doing digital prototyping is to consider your reasons for each prototype that you make. Are you trying to answer game design or technical questions? Are you trying to establish an effective production pipeline? Or are you trying to communicate your vision to your team or to a publisher? The following section will help you to craft your digital prototype for these very different situations.

---

## Types of Digital Prototypes

Like physical prototypes, digital prototypes are made using only the elements needed to make them functional. They are not finished games, and if you spend too much time making them like finished games, you will defeat the purpose of prototyping at all. Generally, digital prototypes are made with minimal art or sound; even their gameplay is incomplete, focusing only on unanswered questions and parts of the design that need clarity. Eric Todd, who was development director for *Spore*, divides the prototyping process into four distinct areas of investigation, which can be seen in Figure 8.1.[^1] These are: **game mechanics**, **aesthetics**, **kinesthetics**, and **technology**.

![Figure 8.1 Four areas of investigation for digital prototyping](https://cdn-mineru.openxlab.org.cn/result/2026-12-15/3e64a2d4-26eb-4644-848e-3f048cf9f57a/46d5ccf4e92185a04eeca37f49661f1aacf40cc4ad5072dbdd79044abb92f606.jpg)
*Figure 8.1: Four areas of investigation for digital prototyping*

### Prototyping Game Mechanics

**Game mechanics** are, as I have already discussed, discrete features of the formal aspects of the game. If you have already created a physical prototype, you have a head start in this area of your design. Sometimes, however, a gameplay question you pose to yourself is not easily modeled in a physical prototype. In this case, you can actually begin with a digital gameplay prototype. The important thing to remember when you do this is to make it simple and focused on a particular question—do not try to integrate all of your questions about the game into a single prototype, at least not at first. Later you can prototype the integration of features, but when you are first starting out, you will want to start with your core mechanic, just like I did when I built the FPS prototype.

An example of using digital prototyping for gameplay questions can be seen in the work of independent game designer Jonathan Blow, who was one of the original organizers of the Experimental Gameplay Workshop at the Game Developers Conference. Blow spoke at the conference about his work on experimental gameplay related to time. His game *Braid* is an innovative action platformer that allows the player to “rewind” time in unusual ways, making that feature an integral part of the gameplay. Before deciding on the final mechanic, Blow actually prototyped a number of other potential mechanics related to time. One question that resulted in an interesting prototype was something he called *Oracle Billiards*. Blow asked himself how the game of billiards would change if the player could see the future. In addition to seeing the balls on the table, the game showed the final positions of the balls after being struck. When he tested the prototype, he realized that it was not fun, but it was informative. “It didn’t do what I wanted,” he says, “but I got a feeling out of it that I never got out of any game I ever played before.”[^2] The learning from this prototype and others eventually led to the design of *Braid*.

![Figure 8.2 Oracle Billiards and Braid](https://cdn-mineru.openxlab.org.cn/result/2026-12-15/3e64a2d4-26eb-4644-848e-3f048cf9f57a/1223d665e66ed874c2b9f0bd4c0557ddf10bc744da66af6cd6253c82162a31a2.jpg)
*Figure 8.2: Oracle Billiards and Braid*

Another example comes from the *Spore* prototyping process described by Eric Todd in his Game Developers Conference presentation on the topic. One big question for the design team revolved around the creature editing portion of the gameplay. The question was how to make it simple and intuitive to use but still complex enough to give a wide variety of results so that players without any 3D design experience could make truly unique creatures. One team member had an idea for the feature, but when he tried to explain it to the rest of the team, they did not understand how it would work. So, to prove his point, the team member put together a rough 2D prototype (Figure 8.3, left) to demo his idea. This prototype helped the rest of the team understand exactly what he was talking about. The successful communication of the rough idea made the team decide to go a little further with the prototype and refine it in 3D (Figure 8.3, right). And eventually, the 3D prototype helped to define a large portion of the gameplay.

![Figure 8.3 2D and 3D creature editor prototypes for Spore](https://cdn-mineru.openxlab.org.cn/result/2026-12-15/3e64a2d4-26eb-4644-848e-3f048cf9f57a/647d1e74310d94ddb1cc5a535bf3328af792b99fd5d63a4dcfe071ed8fe679e2.jpg)
*Figure 8.3: 2D and 3D creature editor prototypes for Spore*

This type of digital gameplay prototype is not just something done by professional developers; it is also extremely useful and practical for students and beginning designers. During the development of the student research game *Cloud*, at the USC Game Innovation Lab, a number of prototypes were created to answer the team’s many questions about how to use the gameplay mechanics to evoke a feeling of relaxation and freedom in the player. You can read more about the prototyping process for *Cloud* in the sidebar on page 252.

![Figure 8.4 Student research game Cloud](https://cdn-mineru.openxlab.org.cn/result/2026-12-15/3e64a2d4-26eb-4644-848e-3f048cf9f57a/a5b180a412e69c5a9f0f3e1bc3a01d475ca3ed9957beddbfe1dc1975c0039108.jpg)
*Figure 8.4: Student research game Cloud*

Gameplay prototypes need not be stand-alone programs. Often, the questions you will have about your mechanics will involve the kind of number crunching that can be tested using a customized Excel spreadsheet or Google spreadsheets. These tools allow for embedding fairly complex game logic into a spreadsheet that allows you to test permutations of your game mechanics in a stripped-down fashion. See Nikita Mikros’ sidebar “Using Software Prototypes in Game Design” on page 248 for an example of this approach to gameplay prototyping.

### Prototyping Aesthetics

**Aesthetics** are the visual and aural dramatic elements of your game, which I have told you repeatedly not to worry about for your physical prototype. The same holds true for most of the digital prototyping work you will do. However, sometimes you will want to break this rule. Adding just a little bit of visual design and sound to a prototype can often help articulate the game mechanics. The trick is to know when you are adding just enough and when you are wasting valuable time.

Additionally, sometimes you have questions about aesthetic issues in your game that you need to test early on. For example, how will the character animation work with the combat system? Or how will a new interface solution work with the environments? Some simple ways to do this are with storyboards, concept art, animatics, interface prototypes, and audio sketches.

![Aesthetic prototype example](https://cdn-mineru.openxlab.org.cn/result/2026-12-15/3e64a2d4-26eb-4644-848e-3f048cf9f57a/15d6cae50c2d391d8ae665a0350d5fcac1e57067183eb8a99e7d625215172dc6.jpg)

- **Storyboards** are a series of drawings that show a rough sketch of a visual sequence. These are often used in filmmaking to determine how scenes will be shot, but they are also useful for cut scenes in games and mapping out potential play within a level.
- **Concept art** consists of paintings or sketches of characters and environments, exploring potential looks, palettes, and styles for the visual aesthetics.
- An **animatic** is an animated mock-up of the game in action. An animatic does not use the real game technology, and it does not give a sense of the kinesthetics, but it can help communicate both the aesthetics of the game and some portions of the gameplay.
- An **interface prototype** is a mock-up of the visual interface. This can be done in a static board or using an animatic. This can even be done first as a paper prototype and playtested before moving on to a digital format.
- **Audio sketches** are early drafts of the music and sound effects that can really help to set the tone of the game and are useful for bringing life to animatics and other prototypes.

The team at Insomniac Games described their animation prototyping process for *Ratchet & Clank* as saving time not only for the animators but for the design and programming staff as well. “As a rule,” says animation technical director John Lally, “our prototypes emphasized function over style…. For the animators, this meant that prototype characters needed to jump to their correct heights, attack to their design specifications, and run at their proper speeds.” The “protocharacters” were constructed with primitive objects and only roughly resembled their future incarnations, as can be seen in Figure 8.5. These animation prototypes allowed the artists to test attributes such as timing, measurement, and interaction with other characters, all of which have a direct impact on gameplay.[^3]

![Figure 8.5 Animation prototypes for Ratchet & Clank](https://cdn-mineru.openxlab.org.cn/result/2026-12-15/3e64a2d4-26eb-4644-848e-3f048cf9f57a/e228a47eeb7daa83c0e078692b8ae117bcff368c28c659687f47068214637dc3.jpg)
*Figure 8.5: Animation prototypes for Ratchet & Clank*

Similarly, the team at Naughty Dog, creators of the *Jak* series of games, when faced with the complicated challenge of designing a customization interface for *Jak X: Combat Racing*, used a number of aesthetic prototypes to prove out their design ideas. Game director Richard Lemarchand says,

> The interface system for *Jak X: Combat Racing* was more complicated than the interface for any game that Naughty Dog had created before, since the player had to be able to customize their cars and select online multiplayer missions, as well as move through a single-player game. We designed the interface first in a flowchart accompanied by rough pencil sketches of the screens and then prototyped it in Macromedia Flash to quickly give us a sense of how the flow between the different components would feel and whether or not some of the interface gimmicks we had in mind would come off. When we implemented the final interface, we were able to save a lot of time because of the discoveries we’d made by working out problems with the original design in the Flash prototype.

Figure 8.6 shows two stages of the prototype in progress.

![Figure 8.6 Interface prototype for Jak X: Combat Racing (stage 1)](https://cdn-mineru.openxlab.org.cn/result/2026-12-15/3e64a2d4-26eb-4644-848e-3f048cf9f57a/be63f88d21283f1a7fe3eb8f6ff76a0556c01694a434915813f6de7f5a5b33a9.jpg)

![Figure 8.6 Interface prototype for Jak X: Combat Racing (stage 2)](https://cdn-mineru.openxlab.org.cn/result/2026-12-15/3e64a2d4-26eb-4644-848e-3f048cf9f57a/2d2e2b2d549b84dc9f40f99a2c68d03ce36530b6fd0245e21474f6c38faffc5a.jpg)
*Figure 8.6: Interface prototypes for Jak X: Combat Racing*

### Prototyping Kinesthetics

The **kinesthetics** are the “feel” of the game, how the controls feel, how responsive the interface is, etc. Unlike gameplay and aesthetics, each of which can be tested using physical or analog methods before moving to a digital prototype, kinesthetics for a digital game are something that must be prototyped digitally. As I will discuss in the controls section on page 254, the feel of a digital game has a great deal to do with the type of controls you have available to use. A game designed for a keyboard and mouse will have a very different feel from a game designed for a multitouch screen. It is important, when you are conceiving your gameplay, to keep in mind the controls that will be available on the final platform so that you can design with them in mind.

An example of the usefulness of a kinesthetic prototype is in the story behind the development of *Katamari Damacy*. Keita Takahashi, the game designer of *Katamari*, had an idea about a game in which you could roll a sticky ball around and pick things up with it. He was a student at a Namco-sponsored university at the time, and the prototype for *Katamari* was made as an exercise for his thesis. The game, explained verbally or even with storyboards, sounds strange and does not fit into any particular genre of gameplay. Nevertheless, when the executives at Namco played the prototype, they, like all the players since, were convinced by the simplicity and charm of the game, which uses only the two analog sticks on the PS2 controller for its simple, compelling control scheme.[^4]

Another example of a successful kinesthetic prototype was actually an animatic with a clever setup. Game designer Keiichi Yano was inspired to create the beatmatching game *Osu! Tatakae! Ouendan* (remade for Western audiences as *Elite Beat Agents*) when he first saw a demo of the (then) new Nintendo DS. The core mechanic of the game involves tapping the DS screen in time with the music and visual markers to “cheer on” the game characters. According to Yano, the development team put together a Flash pitch for the new idea that mimicked the feel of the interface and controls. “When we presented this to Nintendo, I played it on my notebook. I had them use a regular pen. They were touching my PC screen to get an idea for how the game would play. …I got a lot of scratches.”[^5] The gameplay of this animatic/kinesthetic prototype looked and felt fairly close to the final version, and it sold the executives at Nintendo on the concept quickly.

![Figure 8.7 Elite Beat Agents](https://cdn-mineru.openxlab.org.cn/result/2026-12-15/3e64a2d4-26eb-4644-848e-3f048cf9f57a/cbd2f44806350c801f270854bf935d9fe5fb84058ec268241da4d09d6d5a418d.jpg)
*Figure 8.7: Elite Beat Agents*

Prototyping controls can sometimes lead to the genesis of an entire game idea. For example, the interactive music title *PixelJunk 4AM* began as an investigation of the Sony Move SDK. As lead designer Rowan Parker describes, “With a skeleton team of two programmers and one designer, we prototyped at least 12 different control methods for *4AM*, all utilizing the Move to control music in space. Some of the control schemes varied from casting musical ‘spells’ in the air to replicating an eight-way arcade stick and inputting *Street Fighter* commands in the air. Regardless of how ludicrous each idea seemed, though, the only test that mattered was whether we could ask, ‘Can I make music, and is it fun?’” Without that experimental control prototyping, Parker says, he might never have pushed the Move enough to find the innovative control scheme that the game is based on. “It would have been a hell of a lot easier to just implement a menu and pointers, but it wouldn’t have been *4AM*!”[^6]

### Prototyping Technology

**Technology prototypes** are just what they sound like: models of all of the software that it will take to make the game work technically. This could include prototypes of the graphics capabilities for the game, the AI systems, the physics, or any number of problems specific to your game. It can also include a prototype of the production pipeline. Prototyping in this area is about testing and debugging the tools and the workflow for getting content into the game.

Prototyping is not about software engineering, however. It is an opportunity to try out ideas in a quick and dirty fashion. It is not the “real” code. In their Game Developers Conference presentation on the topic,[^7] developers Chris Hecker and Chaim Gingold advise “stealing it, faking it, or rehashing it” when you are building your prototype. After you have learned what you have to learn, you can go back later and write the real code much cleaner and faster. The key here is to actually do so—not to take the prototype code and try to make it into the final game code. The takeaways from a prototype should be abstract ideas, like algorithms or gameplay concepts.

One good way to keep yourself from the trap of turning your prototype into the final product is to prototype in another language—something like Processing or Flash. If your final game will be written in C++ or C#, you won’t be able to use the prototype code directly. However, there are exceptions to this technique. Many smaller game productions actually do evolve their prototypes directly into their final game code. While not optimal, it is a practical production process for a small team working in a single language.

Up until now, we have concentrated on a single prototype for your game—the physical prototype. But digital prototyping is often more effective when it is done in small, fast throwaway projects. This is called **“rapid prototyping,”** and it means that you pose a question about some aspect of your gameplay, come up with a potential solution, and then build a quick and dirty model of that solution so that you can see if your idea will work. As Hecker and Gingold point out, prototypes do not generate ideas; they simply validate good ideas or refute bad ideas. A good rapid prototype makes a testable claim and provides actionable learning about that claim. See Chaim Gingold’s sidebar on page 210 for more on his prototyping techniques.

> [!success] Exercise 8.1: What Do You Need to Prototype?
> What concerns do you have about the gameplay, aesthetics, kinesthetics, or technology in your original concept? Of these concerns, which is the highest priority? Which will kill the game if they do not work? Depending on your answer, decide where to focus your efforts for your first digital prototype.

> [!abstract]+ Sidebar: Using Software Prototypes in Game Design — Nikita Mikros
> *by Nikita Mikros, CEO and game designer at BumbleBear Games*
>
> Nikita Mikros is the co-creator of the award-winning *Killer Queen* Arcade Game—the world’s only 10-player arcade strategy game. Prior to forming BumbleBear Games, he was creative director at SMASHWORKS, where he worked on *Propaganda Lander*, a fast-paced, brutally hard lander game for iOS. Other credits include *Super Dungeon Force*, a 5-minute dungeon brawler for PS Vita, PC, and Mac; the award-winning GameBoy Advance title *I-Spy Challenger* (2002); and *The Egg Files* (2002). Mr. Mikros has taught programming and game design at the School of Visual Arts since 1995.
>
> ![Nikita Mikros](https://cdn-mineru.openxlab.org.cn/result/2026-12-15/3e64a2d4-26eb-4644-848e-3f048cf9f57a/3415d63db3c02b715081d58453cab337c665604d1fd328d25976704cea9da20b.jpg)
>
> In a successful game, the rules of the game interact with each other and give rise to interesting but controlled emergent subsystems and compelling play patterns. Having a solid understanding of how one system interacts with another is essential in writing a comprehensive design document, answering questions from the team about the project, resolving unforeseen problems, and ultimately creating a compelling, balanced game. As games become increasingly complex, it becomes more and more difficult for the game designer to keep a complete image of all the elements or systems of gameplay in his or her mind.
>
> Scientists use simulations and visualizations to gain understanding of complex data. Similarly, game designers can employ their own set of tools to gain insight into their own creations. These tools include daily logs, design documents, paper prototypes, and software prototypes. Software prototypes should be one of many tools at the game designer’s disposal, and although they can be extremely useful, without clear goals, they can easily escalate into monsters more complex to build than the problem the designer is trying to solve. The goal in building a software prototype should always be to create a tool to help in your game design efforts, not to show off fancy graphics or elegant software architecture.
>
> **When Do You Need Software Prototypes?**
>
> Many games lend themselves very easily to paper prototypes, and even if the whole game cannot be modeled this way, isolated parts can often be playtested and designed using this process. However, there are times where one cannot really get a feel for a game without a software prototype. Additionally, some game prototypes are just simpler to implement with software. A simple example would be the game of *Tetris*. *Tetris* was inspired by pentominoes, a puzzle/toy based on building shapes out of pieces that are constructed from five basic blocks. In *Tetris*, the pieces are simplified from five to four blocks (tetrominoes) and are dropped at a constant rate, allowing the player to spin and move the pieces trying to construct solid horizontal rows on the bottom of the board. When a horizontal row is created, that row of building blocks is eliminated from the game. The pieces stack up, and eventually the game is lost when the player can no longer fit pieces onto the board. Although they share many similarities, constructing shapes with tetrominoes is very different from playing *Tetris*. How would one model the game of *Tetris* in a physical/paper prototype? Although the game has its origins in a physical puzzle, it is very tightly bound to a type of interaction that can only be modeled on the computer. In this case, a physical/paper prototype would be more difficult to construct than a software prototype.
>
> **Supremacy: Four Paths to Power**
>
> The creation of any software prototyping tools should be carefully considered due to the costly and time-consuming nature of writing software. The questions that the designer should ask before diving into such a project are as follows:
>
> 1. Is the tool/prototype really needed?
> 2. What are the requirements of the tool/prototype?
> 3. What is the quickest way to build the tool?
> 4. Will the tool be flexible enough?
>
> In the following section, I will address how I attempted to resolve these questions for a particular problem in a project we completed a few years ago.
>
> *Supremacy: Four Paths to Power* is an open-ended strategy war game that is waged on two fronts: the metagame, which is a battle in space, and the ground battles that determine the individual capture of planets. Each type of planet has different natural resources that the player can exploit to build unique military units and ultimately try to defeat his or her enemies. Overzealous players can destroy their own planets due to overproduction. *Supremacy* went on to be a finalist in the 2005 Independent Games Festival.
>
> **Is the Tool/Prototype Really Needed?**
>
> My first task was to build a paper/physical prototype and test my ideas by getting feedback from the rest of our team, whom I volunteered to be playtesters. Two separate paper prototypes were created: one simulating battles on the ground and one simulating the larger battles in space. The ground battle prototype worked fine; the math was straightforward, and keeping track of all the stats was relatively simple. Excited by the first prototype, we set out to play the space battle prototype, and disaster struck. After much groaning and moaning, we somehow slogged through seven or eight turns in what seemed like as many hours before calling it quits. The accounting of resources that was required was daunting. We were so caught up doing math that we could not see the forest for the trees. When one of the playtesters declared, “This game is hurting my head,” I decided it was time to create a software prototype.
>
> **What Are the Requirements of the Tool/Prototype?**
>
> My first impulse was to build a full visual prototype, but upon further consideration I decided to ignore the “programmer within” and opted for a simpler solution. What I decided upon was a nonvisual representation of the game in software and the old paper prototype for visual representation. It was easy for us mere mortals to move pieces, count squares, calculate line of sight, and do all the things that take many person-hours to express in code. Alternatively, it was very easy to program the software to do all the accounting calculations as well as some other tedious tasks like keeping track of turns. The “prototype” looked nothing like a game; it looked like an ugly Excel spreadsheet with lots and lots of buttons. It took me about a day and a half to write it.
>
> **What Is the Quickest Way to Build the Tool/Prototype?**
>
> My first attempt was to build the tool in a spreadsheet program, but I quickly realized that it was not feasible due to the nature of some of the calculations. I decided to build it using Java and the Metrowerks RAD (rapid application development) toolset. This was a good option because I could quickly and easily lay out my tables, buttons, and other widgets and doodads. I was already familiar with the language and the development environment, so it was a natural choice. For me, writing this type of software is somewhat liberating because the end product is more or less a throwaway. I am far less concerned with software design, architecture, optimization, coding standards, and all the other things that go into building solid software. Remember, the goal is to create a tool to help your game design efforts, not to create elegant, airtight software. Ultimately, I believe that you should write your prototypes in whatever language or authoring system you feel comfortable in and that allows you to experiment and change things quickly and easily. If you are not a programmer or are unfamiliar with any type of authoring software, then you must rely on your programming team. This can be difficult because ultimately programmers want to write good code, and their first impulse is always to build well-engineered reusable code that they can then use in the final product. This is not a bad idea when you have a clear idea of all the elements of your game, but this approach to rapid game design prototyping is like building a tractor to make a sand castle. It is overkill, and it prematurely locks you into something that you might not be trying to build.
>
> ![Game prototype with data](https://cdn-mineru.openxlab.org.cn/result/2026-12-15/3e64a2d4-26eb-4644-848e-3f048cf9f57a/bd12e6412378395614c6cbafada9c3cdba111ee20d3c7ab5ba21e428106364d3.jpg)
> *Game prototype with data*
>
> **Will the Tool Be Flexible Enough?**
>
> Ultimately, you want to be able to change rules and values easily and have the ability to experiment as quickly as you would be able to in a paper prototype. Although this is somewhat of a holy grail, there are things you can do to make your software prototyping tool more flexible. Here are some simple suggestions:
>
> 1. Everything is a variable.
> 2. Try to avoid using any literal constants in your code; in other words, a code snippet that looks like this:
>
>    `totalOutput = 15 × 2`
>
>    should look like this:
>
>    `totalOutput = rateOfProduction × numFactories`
>
> 3. Expose as many variables in the interface as possible.
> 4. Litter your prototyping tool with editable text fields; any value that has a remote possibility of changing should be editable through these fields. Your tool will be as ugly to look at as your high school yearbook picture, but you’ll be happy when you don’t need to recompile or go rifling through your code looking for a variable in the middle of a playtesting session.
> 5. Don’t even think of reusing this code. When I was an undergrad studying fine art, I had a drawing professor by the name of Marvin Bileck, and everybody called him Buddy. One day Buddy made us all go buy some sheets of very expensive drawing paper. We all came to class the next week with our beautiful drawing paper, ready to draw. At this point Buddy instructed us to throw the paper on the ground and stomp on it. If we weren’t doing a good enough job he came over and joined in on the destruction of our precious paper. At the end of this exercise he declared that we were ready to start drawing. The point of the exercise was clear to me: If you want to be creative, don’t hold on to anything too tightly, don’t make anything so precious that you can’t see beyond it. This is the way you should think about your prototyping code. In the end you may wind up reusing parts of the code, but this should not be a goal as you create it. You should be fully prepared to throw it away.
>
> **Conclusion**
>
> Software prototyping is a tool that can be used to understand and ultimately control the elements of your game. You gain nothing by writing software that prototypes a part of your game that you already thoroughly understand or that you can playtest via cheaper methods like paper prototypes. Every game is different, with its own special characteristics and requirements. If we had been working on a first-person shooter, or a fighting game, a totally different type of prototype would have been needed. I believe in this particular case that the software prototype was successful. It allowed me to visualize emergent behaviors in the game that I would not have been able to see with just a paper prototype. This prototype worked because it addressed the specific problems I was trying to solve and because I could build it quickly and easily.

> [!abstract]+ Sidebar: Prototyping Cloud — Tracy Fullerton
> *by Tracy Fullerton*
>
> *Cloud* was a student research project from the USC Game Innovation Lab with an unusual design goal: Create a tranquil, relaxing, and joyful emotional experience similar to the archetypal childhood daydream of flying in the sky and creating shapes in the clouds. As faculty advisor for the project, Tracy Fullerton worked with the team at each stage of the process to define and iterate the design. This award-winning game has been downloaded more than 1.5 million times from www.thatcloudgame.com and launched the careers of award-winning game designers Jenova Chen (Designer Perspective, page 418) and Kellee Santiago (Sidebar on page 429).
>
> When we began working on *Cloud*, we had only an innovative design goal: to somehow evoke the feeling of relaxation and joy that you get when you lie back on the grass on a clear summer day and look up at the clouds wandering across the sky. Everyone does this. And at some time or another, we’ve dreamed of flying up in the clouds and moving them, shaping them into funny creatures or smiley faces or lollipops, or whatever comes to mind. It seemed like entirely new territory for a game. It seemed risky and interesting. So we decided to give it a try.
>
> But how to do it? The first step was to create a series of prototypes based on the core mechanic of flying and gathering clouds. These prototypes were implemented using the Processing development environment and were iterated over several generations, starting in 2D and moving into crude 3D to test control, camera, and gameplay integration.
>
> This core gameplay was tested by the team and a number of playtesters, and several conclusions were reached. The first was that the 2D perspective, while simple and practical, was not emotional enough. Although the final project had always been planned as a 3D game, there had been an open question of how to achieve a usable player viewpoint, and whether it made sense to use a 3D environment, but to lock the play within that environment to a two-dimensional plane within the 3D world.
>
> ![Figure 1 2D gathering clouds prototype for Cloud, left, and control, camera, and rudimentary gameplay prototype, right](https://cdn-mineru.openxlab.org.cn/result/2026-12-15/3e64a2d4-26eb-4644-848e-3f048cf9f57a/c2cf97bb3b91d4ee109cd3eba196534b160a2b9f6c17ee8ef576901cb75906fe.jpg)
> *Figure 1: 2D gathering clouds prototype for Cloud, left, and control, camera, and rudimentary gameplay prototype, right*
>
> ![Figure 2 Camera simulation prototype; left shows camera zoomed out for view of entire sky, right shows camera zoomed in to fly close to the character](https://cdn-mineru.openxlab.org.cn/result/2026-12-15/3e64a2d4-26eb-4644-848e-3f048cf9f57a/01c6f4aa94b12bf1305b9728167ce4ce7c83c11630e060e1f262978b796bbed9.jpg)
> *Figure 2: Camera simulation prototype; left shows camera zoomed out for view of entire sky, right shows camera zoomed in to fly close to the character*
>
> At this point, the team began to sense that there was a conflict between the desired clarity for gameplay (which called for a 2D playing field) and the equal desire for an emotional sense of freedom in flight (which called for freedom of movement within a 3D space). So we created a camera prototype in Maya that simply tested the idea of allowing the player to zoom the camera in and out at will. For example, we knew we wanted the player to be able to zoom far out to see what they had written in the sky, but we also wanted to be able to fly close up with the character, to feel the emotion of flight. As it turned out, this concept, especially when combined with another feature—“free flight” within the 3D space—solved both the practical interface issue and the emotional issue of flying close-up with the child.
>
> In addition to experimenting with the core mechanic and viewpoint, at this point, the team began to envision a game without the traditional goals and conflict that drives most games. It would be a simple game that would encourage creativity and playfulness. To achieve this, we began designing the features that would allow players to draw and erase clouds in the sky as easily as chalk. Also, we began to realize that every aspect of the game needed to reinforce these positive emotions. The game needed to be relaxing and refreshing in its play as well as in its look and feel. So to eliminate all the psychic stress, there is no time pressure in the game, and failure is almost impossible. There are no elements that will trap players, and they can pick up and leave at any time with no repercussions.
>
> While our gameplay prototyping was going on, focused on mechanics and camera controls, the programming team had several other hurdles they knew they had to face. The most important, obviously, was the simulation of believable, malleable, and computationally practical clouds. The team came up with an interesting solution: the use of a Lennard-Jones particle simulation underlying the clouds that would give them a dynamic underlying structure that would feel like playing with globs of mercury.
>
> ![Figure 3 Particle simulation prototypes](https://cdn-mineru.openxlab.org.cn/result/2026-12-15/3e64a2d4-26eb-4644-848e-3f048cf9f57a/e26f17034567da3be074dcaddbf896f85d1043fedb1524d8756788173c5436f2.jpg)
> *Figure 3: Particle simulation prototypes*
>
> The first implementation of this concept was most useful in the fact that it proved we could create “clouds” out of clumps of dynamic particles—and that we would be able to support a lot of them. The preceding image of the particle simulation prototype shows the result of several thousand particles in a prototype environment that are (thankfully) not overtaxing the machine. These particles can be grabbed and shaped, much as the team had envisioned the cloud drawing feature.
>
> The next stage of prototypes focused on making that underlying particle simulation feel more puffy. The previous figure shows such a test. In this version, tests revolved around using the clumps of clouds to draw faces and pictures, and an overall excitement about how the clouds would ultimately feel to play with started to permeate the team.
>
> In addition to creating this underlying simulation, the team also implemented a billboarding method for rendering the cloud art onto the simulation. The following cloud simulation layer screenshots show images from the final game with rendering turned on and off to demonstrate how the method mapped to the final simulation.
>
> ![Figure 4 Cloud simulation layer (left) and with rendered clouds overlying simulation (right)](https://cdn-mineru.openxlab.org.cn/result/2026-12-15/3e64a2d4-26eb-4644-848e-3f048cf9f57a/7f49e9469158b4f884cfc0b1e8d44038e930b9c18c04e5fd6f747abe888be304.jpg)
> *Figure 4: Cloud simulation layer (left) and with rendered clouds overlying simulation (right)*
>
> Throughout the prototyping process and into production, extensive playtesting, both by the team and by outside players, led to a number of changes and decisions. In the end, a number of technical features were cut to concentrate on the cloud simulation and the free flight controls. Concepts like wind, a day and night cycle, terrain features linked to cloud state, etc., were all prioritized under the response from playtesters for the need for a satisfyingly dynamic sky and intuitive flight controls.
>
> These decisions are examples of the importance of playcentric design on the design and development process. While a traditional design team might have tried to implement all the features, but with less depth in each, the iterative testing and reevaluation of the design based on overall experience made it clear that players were focused on the feel of the clouds and flight, not necessarily interactive terrain, day and night cycles, wind, or other missing elements.
>
> In the end, *Cloud* proves that even a student research project can provide a strong model for gameplay innovation. Overall, though the design process had fits and starts throughout, and though we were not always certain of success, the methodology of playcentric design, and a clear design goal of finding new areas of emotional experience for games, brought this project safely to conclusion. So while risk was high, we had confidence in both the type of innovation we were exploring and the method by which we were doing our exploration.

---

## Designing Control Schemes

One of the key tasks in designing any digital game is developing good, intuitive **controls**. In a technical sense, digital games are about three things: input, output, and AI. Controls are the input part of this equation.

When video games were first invented, they were limited in terms of controls. Steve Russell and several other students at MIT programmed *Spacewar* in 1962, which is often credited as the first digital game, and in doing so, they found the toggle switches built into the front of their DEC PDP-1 to be too cumbersome, so they built their own special controller to go along with the game.

*Spacewar* had only four controls: rotate left, rotate right, thrust, and fire.

![Figure 8.8 Spacewar on the DEC PDP-1 and custom controller](https://cdn-mineru.openxlab.org.cn/result/2026-12-15/3e64a2d4-26eb-4644-848e-3f048cf9f57a/36a44145a406bdb9fcbaba4e991613134705ad6680443a766e9781c816f154a5.jpg)
*Figure 8.8: Spacewar on the DEC PDP-1 and custom controller*

Controls have come a long way since the 1960s. Today’s controls include the keyboard, mouse, joystick, steering wheels, plastic guns, guitars, bongo drums, multitouch screens, motion sensors, data gloves, virtual reality headsets, voice recognition, and more. Recently there has been a great deal of development in alternate controllers, including motion-trackable VR controllers and gesture and voice recognition. Smartphones and tablets have made multitouch a ubiquitous interface that crosses multiple market segments for games and beyond. These advances in control technology are able to attract new audiences to games, such as players who are interested in the active immersive play of the Oculus, Vive, or Sony PlayStation VR or the simple, intuitive play available on their tablets and smartphones.

![Figure 8.9 VR and multitouch experiences](https://cdn-mineru.openxlab.org.cn/result/2026-12-15/3e64a2d4-26eb-4644-848e-3f048cf9f57a/f868f7377d3527ac5305edc20a6a64cd7f27aa8186132570461e65ad02336703.jpg)
*Figure 8.9: VR and multitouch experiences*

As a designer, you need to make sure that you understand the capabilities of the controller for the platform you are designing to. This means creating a kinesthetic prototype and testing the controls until they are perfectly integrated with your gameplay. The sidebar by designer Eric Zimmerman of Gamelab available on gamedesignworkshop.com describes how his team’s desire to create an interesting new control idea scheme led to the idea for their game *Loop*. In this case, they created a digital prototype of the core mechanic—the “looping” control—and tested that thoroughly to make sure it was intuitive and fun before progressing further with the idea.

After you understand the input device, you need to think about how your game can best utilize it. You need to decide this in conjunction with your interface design, which I discuss on page 264. A good way to begin is to look at the list of procedures for your physical prototype. These procedures need to be translated into a set of digital controls. For example, in my first-person shooter prototype, I had procedures for moving forward, backward, turning left, turning right, etc. I also had procedures for firing weapons, changing weapons, etc. Each of these will need to be mapped to a control. If you have a highly detailed set of controls, you will probably wind up grouping them under a menu system or other visual device that can be accessed using a single control or set of controls.

When you have decided how the controls will work, create a **control table** to make sure you have thought of everything. In one column, list the controls, and in the next column, list the game procedure taken when that control is activated. If your game is complex, you might have to make several tables, each representing a specific **game state**. For the purposes of controls, a new game state exists each time the controls change.

For example, if it is a game where you can drive a car, fly a plane, or ride a bike, there will be three game states. In this case, the designer should try to keep the controls as similar as possible between the three states to avoid confusing the player.

| Key | Action in Game State: Land | Action in Game State: Water |
| --- | --- | --- |
| Arrow keys | walk forward, back, left, right | |
| Shift key | run | |
| CTRL or Left Mouse | shoot (hold for continuous shooting) | |
| A Key | look up | |
| Z Key | look down | |
| Spacebar or Enter key | jump | kick to the surface, tread water |
| C Key | press and hold to duck | |
| C + arrow forward | crawl | |
| A + Arrow Left/Right | side-step | |
| 1 Key | Axe | |
| 2 Key | Shotgun | |
| 3 Key | Double-barrelled shotgun | |
| 4 Key | Nailgun | |
| 5 Key | Perforator | |
| 6 Key | Grenade launcher | |
| 7 Key | Rocket launcher | |
| 8 Key | Thunderbolt | |

*Figure 8.10: Simple control table*

> [!success] Exercise 8.2: Original Game Controls
> Define a control scheme for your original game. For example, if your game is intended for a game console, such as the Xbox, make sure to label every button on the controller. If a button has no function, then label it as nonfunctional. If the control involves the motion sensors, describe the controller movement for each game action in the button column.

Designing controls, like designing gameplay, is an iterative process. Your first attempt might not be as intuitive as you believed. The only way you will truly know if the controls work is to test them.

Your goal should be to make the controls as effortless as possible. Players do not want to think about the controls when they are immersed in a game. They want the controls to feel intuitive. In this case, less is more. You will find that adding too many control options frustrates the average user. For expert players, these detailed controls might be desirable, as will custom control schemes, but you will need to do a lot of playtesting to make sure you do not alienate less experienced players.

> [!abstract]+ Sidebar: Prototyping for Game Feel — Steve Swink
> *by Steve Swink*
>
> Steve Swink is an independent game designer and author currently working on *Scale*, an experimental puzzle game. Previously, he worked as lead designer on the *Atlantis Remixed* project at the Center for Games and Impact at Arizona State University, a series of curriculum replacement games for high school kids. Before that, he was a game and sound designer at Flashbang Studios, working on the *Blurst* series of games. He got his start as a game designer at Neversoft Entertainment working on *Tony Hawk’s Underground*. Steve wrote *Game Feel: A Game Designer’s Guide to Virtual Sensation*, published by Morgan Kaufmann.
>
> What is good game feel? Among other things, it might mean that the feel of controlling the game is intrinsically pleasurable. The feel of *Super Mario 64* fills me with thoughtless joy, enhancing every aspect of the game. From the first few seconds, I’m hooked, sold, ready to spend endless hours discovering the endless challenges and permutations implied by this tantalizing motion. Every interaction I have with the game will have this base, tactile, kinesthetic pleasure. How was this sensation designed? What’s behind the curtain? Wherein does the “magic” of game feel lie?
>
> The problems of game feel quickly become intertwined with the problems of the design as a whole, but it is possible to separate out the relevant components of game feel to make them a bit more manageable:
>
> - **Input:** How the player can express their intent to the system
> - **Response:** How the system processes, modifies, and responds to player input in real time
> - **Context:** How constraints give spatial meaning to motion
> - **Polish:** The impression of physicality created by layering of reactive motion, proactive motion, sounds, and effects, and the synergy between those layers
> - **Metaphor:** The ingredient that lends emotional meaning to motion and that provides familiarity to mitigate learning frustration
> - **Rules:** Application and tweaking of arbitrary variables that give additional challenge and higher-level meaning to constrained motions
>
> *Note: In the interest of brevity, the following discussion focuses on input, response, and context. The concepts of polish, metaphor, and rules are equally important.*
>
> **Input**
>
> Input is the player’s organ of expression in the game world, and the potential for expression is deeply affected by the physical properties of the input device. Consider the difference between a button and a computer mouse. A typical button has two states: on or off. It can be in one of two positions, which is about the minimum you can get sensitivity-wise. A mouse, on the other hand, has complete freedom of movement along two axes. It is unbounded; you can move it as far as the surface underneath allows. So an input device can have an inherent amount of sensitivity, what I call “input sensitivity.”
>
> An input device can also provide opportunities for natural mappings. That is, what kinds of motion are implied by the constraints, motions, and sensitivity of the input device? My favorite example is *Geometry Wars* for Xbox 360. Look at *Geometry Wars*, and then look at the Xbox 360 controller. Notice the way that the joystick is formed and how that transposes almost exactly to the motion in *Geometry Wars*. It’s almost one for one: The joystick sits in a circular plastic housing that constrains its motion in a circular way. That means that pushing the control stick against the edge of the plastic rim that contains it and rolling it back and forth creates these little circles, which is almost exactly the motion that gets produced on-screen by *Geometry Wars*. This is what Donald Norman would refer to as a “natural mapping.” There’s no explanation or instruction needed because the position and motion of the input device correlates exactly to the position and motion of the thing being controlled in the game.
>
> ![Figure 1 Natural mapping](https://cdn-mineru.openxlab.org.cn/result/2026-12-15/3e64a2d4-26eb-4644-848e-3f048cf9f57a/b09e4c5dab37cb415daeceb6b91ca323bb1d4e317a17548cfeafd5ba6583df61.jpg)
> *Figure 1: Natural mapping*
>
> The controls of *Mario 64* have this property; the rotation of the thumbstick correlates very closely to the rotation of Mario as he turns, twists, and abruptly changes direction.
>
> The overall implication for game feel prototyping is to consider the overall sensitivity of your system and add or remove sensitivity to get a feel that is sufficiently, but not overly, expressive. The sweet spot is difficult to pin down, but it can be achieved with a high- or low-sensitivity input device, depending on how the system responds to a given input.
>
> **Response**
>
> A very simple input device with very little sensitivity can, by virtue of a nuanced reaction from the game, be part of a very sensitive control system. I call this “reaction sensitivity”: sensitivity created by mapping user input to game reaction.
>
> The NES controller was just a collection of buttons, but Mario had great sensitivity across time, across combinations of buttons, and across states. Across time, Mario sped up gradually from rest to his maximum speed and slowed gradually back down again, more commonly known as dampening. In addition, holding down the jump button longer meant a higher jump, another kind of sensitivity across time. Holding down the jump and left directional pad buttons simultaneously resulted in a jump that flowed to the left, providing greater sensitivity by allowing combinations of buttons to have different meanings from pressing those buttons individually. Finally, Mario had different states. That is, pressing left while “on the ground” has a different meaning than pressing left while “in the air.” These are contrived distinctions that are designed into the game but that lend greater sensitivity to the system as a whole so long as the player can correctly interpret when the state switch has occurred and respond accordingly.
>
> The result of all these kinds of nuanced reactions to input was a highly fluid motion, especially as compared to a game such as *Donkey Kong*, in which there was no such sensitivity.
>
> This comparison, between *Super Mario Bros.* and *Donkey Kong*, shows very clearly just how much more expressive and fluid Mario’s controls are. The interesting thing to note is that *Donkey Kong* used a joystick, a much more sensitive input than the NES controller. No matter how simple the input, the reaction from a system can always be highly sensitive.
>
> ![Figure 2 Comparison of character motion in Donkey Kong](https://cdn-mineru.openxlab.org.cn/result/2026-12-15/3e64a2d4-26eb-4644-848e-3f048cf9f57a/70308f04d5786bc2406ea2bb22c66bd998acda2a2c0bb58732d0063125d5d143.jpg)
>
> ![Figure 2 Comparison of character motion in Super Mario Bros.](https://cdn-mineru.openxlab.org.cn/result/2026-12-15/3e64a2d4-26eb-4644-848e-3f048cf9f57a/65f6ad56c92359f9ff01305229246a2b1d0da097062cd03f2a5b60ecf866b928.jpg)
> *Figure 2: Comparison of character motion in Donkey Kong and Super Mario Bros.*
>
> **Context**
>
> Returning to *Mario 64*, imagine Mario standing in a field of blank whiteness, with no objects around him. With nothing but a field of blankness, does it matter that Mario can do a long jump, a triple jump, or a wall kick?
>
> If Mario has nothing to interact with, the fact that he has these acrobatic abilities is meaningless. Without a wall, there can be no wall kick. At the most pragmatic level, the placement of objects in the world is just another set of variables against which to balance movement speed, jump height, and the other parameters that define motion. In game feel terms, constraints define sensation. If objects are packed in, spaced tightly relative to the avatar’s motion, the game will feel clumsy and oppressive, causing anxiety and frustration. As objects get spaced farther apart, the feel becomes increasingly trivialized, making tuning unimportant and numbing thoughtless joy into thoughtless boredom.
>
> Concurrently to the implementation of your system, you should be developing some kind of spatial context for your motion. You should put in some kind of platforms or enemies, some kind of topology that will give the motion meaning. If Mario is running along with an endless field of blank whiteness beneath him, it will be very difficult to judge how high he should be able to jump. So you need to start putting platforms in there to get a sense of what it will be like to traverse a populated level.
>
> Constraint is also the mother of skill and challenge. Think of a football field: There are these arbitrary constraints around the sides of the football field that limit it to a certain size. If those constraints weren’t there, the game of football would have a very different skill set and would arguably be a lot less interesting because you could run as far as you want in one direction before bringing the football back. The skills of football are defined by the constraints that bound it.
>
> **Conclusion**
>
> There is an aesthetic beauty possible with game feel. That is, something beautiful is created at the intersection of player and game. The act of play can create something aesthetically beautiful, aurally, visually, and/or tactilely.
>
> Before you dive in and start coding, consider the overall sensitivity of the system, the affordances of the input device, and the sensitivity of the response from the game. Concurrently, develop some kind of spatial context for your motion. The idea is to create a “possibility space” that will, through tweaking the variables you’ve exposed, give rise to the game feel you want, the thoughtless joy that will hook them, engage them, and keep them playing.

---

## Selecting Viewpoints

The **interface** for a digital game is a combination of the camera viewpoint of the game environment and the visual display of the game status and controls that allow the user to interact with the system. The controls, viewpoint, and interface all work together symbiotically to create the game experience and allow the player to understand and have agency within the system.

As with control systems, the viewpoints for the first video games were limited, and they were mainly comprised of text descriptions of the environment. This does not mean that they were ineffective—just the opposite—anyone who remembers playing an Infocom text adventure probably also remembers the sense of immersion that can come from a well-written story line. Text-based games have experienced a reemergence of interest in the independent space with the rise of tools like Twine, an open-source tool for creating interactive stories.

However, the majority of digital games today utilize graphical worlds and interfaces, which, while they have evolved in complexity as technology has advanced, remain essentially the same today as they were the first time we looked down on the classic *Pong* tennis court.

### Overhead View

Looking directly down at an object is a somewhat unnatural angle, but affords a clear view of terrain and so can be useful for some types of games, for example, those in the tower defense genre. Early digital games used this viewpoint quite a bit, in everything from sports and adventure games to action puzzles like *Pac-Man*.

![Figure 8.11 Overhead views: Atari Adventure and Football, Desktop Tower Defense](https://cdn-mineru.openxlab.org.cn/result/2026-12-15/3e64a2d4-26eb-4644-848e-3f048cf9f57a/a29d47ca18c0e9ffbfb645bf33a0c004b668732a9065199742d65eb3d78b82c6.jpg)
*Figure 8.11: Overhead views: Atari Adventure and Football, Desktop Tower Defense (MSN Game Zone trademark Microsoft Corporation)*

### Side View

The **side view** is popular with arcade and puzzle games like *Donkey Kong*, *Tetris*, and *Angry Birds*, but it probably has had the most influence in the form of the side-scroller or platformer genre. The fact that the player only has to control units in two planes leaves a significant amount of cognitive effort for solving complex puzzles and other forms of play. Indie hit *Bit.Trip Runner* created a twist on this by making the player’s movement automatic and focusing gameplay on rhythm and response time to obstacles.

![Figure 8.12 Side views: Bit.Trip Runner, Castle Infinity, and Earthworm Jim](https://cdn-mineru.openxlab.org.cn/result/2026-12-15/3e64a2d4-26eb-4644-848e-3f048cf9f57a/5098df1412f83be7a4a363c6d39f7b653e18502798ce4379d21d1a3906299965.jpg)
*Figure 8.12: Side views: Bit.Trip Runner, Castle Infinity, and Earthworm Jim*

### Isometric View

Popular in strategy games, construction simulations, and role-playing games, this viewpoint is a 3D space with no linear perspective. It is very good at allowing a “god’s eye” view. The distinctive feature of this point of view is the amount of information the player can easily have access to. Games like *Myth* and *WarCraft III* use the **isometric view** in a fully 3D environment, allowing players to move their perspective closer or further away from the action. Many social games, like *FarmVille 2*, use an isometric view.

![Figure 8.13 Isometric view example 1](https://cdn-mineru.openxlab.org.cn/result/2026-12-15/3e64a2d4-26eb-4644-848e-3f048cf9f57a/f8d930dc9d065c3f88942fce01b228ef224ea5e74f48b0b3712257e471d11aac.jpg)

![Figure 8.13 Isometric view example 2](https://cdn-mineru.openxlab.org.cn/result/2026-12-15/3e64a2d4-26eb-4644-848e-3f048cf9f57a/6b254e2a6cf72051b15a90312f552321dbd06177fdfa59e775506da217ef48a3.jpg)

![Figure 8.13 Isometric view example 3](https://cdn-mineru.openxlab.org.cn/result/2026-12-15/3e64a2d4-26eb-4644-848e-3f048cf9f57a/54d26f4c063b20fd28278286f59e3bc45e1adc25174ea4952b66b22715e6a6ae.jpg)

![Figure 8.13 Isometric view example 4](https://cdn-mineru.openxlab.org.cn/result/2026-12-15/3e64a2d4-26eb-4644-848e-3f048cf9f57a/ddef1867adb6ba9fe93ea4bec048b0a2aa87c593083afc0a29b0543106885df1.jpg)
*Figure 8.13: Isometric views: Myth and Dungeon Siege (Dungeon Siege trademark Microsoft Corporation)*

### First-Person View

This is a perennial favorite among players and developers and is supported by a deep technological infrastructure of game engines and tools that are widely available to all levels of game developers. From a creative standpoint, the **first-person view** creates immediacy and connection with the main character, literally putting the player in the character’s shoes. This view also limits the player’s overall knowledge, allowing for dramatic moments of tension and surprise as enemies might lurk around any corner or even approach from the rear.

![Figure 8.14 First-person view: Unreal 2](https://cdn-mineru.openxlab.org.cn/result/2026-12-15/3e64a2d4-26eb-4644-848e-3f048cf9f57a/7c3e44cc05c313a55eea6a7a0e4dd9b5934baf86da65cb2f3df57e4c0da82cb0.jpg)
*Figure 8.14: First-person view: Unreal 2*

### Third-Person View

Directly related to the side view but in three dimensions, the **third-person view** generally follows a character closely, but it does not put the player directly inside the character’s view. Adventure games, sports games, and other games that depend on a more detailed control of character actions tend to use this viewpoint. Games that use the third person allow for a sense of empathy to develop with our player character that may be greater than that developed through other viewpoints.

![Figure 8.15 Third-person view: The Last of Us and Ratchet & Clank](https://cdn-mineru.openxlab.org.cn/result/2026-12-15/3e64a2d4-26eb-4644-848e-3f048cf9f57a/1f7eca7cf77d92c69a9bbf57cdfb8539c503261804c225a3003013c022bc03cb.jpg)
*Figure 8.15: Third-person view: The Last of Us and Ratchet & Clank*

These views have become so ingrained in how we think of games that often a designer will choose without stopping to consider several important questions that lie behind all interface design: What is the purpose of the interface? What is the state of the game, and how much information should the player know about it? These are essential questions that you will want to ask during your digital prototyping process. You may want to consider creating prototypes from alternative viewpoints, and with alternative interface designs, to see how they change the experience of play. In Chapter 5, I discussed the information structure of games—how much and what type of information about the game state was given to each player. The viewpoints I have just described provide degrees of access to the state of the world, as well as placing the player in a varying relationship to the character or other game objects that they must deal with. This makes the choice of interface view both a formal and a dramatic design element.

Should the player feel extremely close to the game character, sharing their sense of movement in addition to their lack of knowledge at times? Or should the player remain close, but somewhat outside of the character, and be able to see more of the environment, perhaps pick up on clues or tools that might not be in the character’s direct vision? Perhaps there is no character in your game, or maybe there is no world; in this case, what is the view of the game state that makes the most sense for your design?

> [!success] Exercise 8.3: Viewpoint
> What viewpoint is the best choice for your original game? Why? Describe how this choice affects both the formal and dramatic elements of your game.

---

## Effective Interface Design

In addition to the game’s viewpoint, you will also want to prototype how information about the game state and options will be communicated to players. This might include points or progress in the game, status of other units, communication with other players, choices that are always open to them, or special opportunities to take action. How will you incorporate this information in or around your main view? The interface to the game, as mentioned previously, works together with the controls and viewpoint to create the game experience, and it needs to be extremely understandable.

Just as with designing controls, your goal should be to make the interface as easy to understand as possible. The ideal interface is fresh and innovative, but it feels like something you have used a thousand times before—a very difficult design problem indeed. The following design techniques are ways of approaching your process that can help your game reflect both original thinking and sensitivity to user expectations.

### Form Follows Function

You might have heard the phrase **“form follows function.”** Louis Henri Sullivan, the architect who introduced this phrase to popular culture, was making the statement that the design of an object must come from its purpose. If you are going to build a building, ask yourself about the purpose of the building before you design the doors. If you are going to build a game, ask yourself what the formal elements of the game are before you design its interface or controls. If you do not, you wind up with a game that looks and acts like every other game.

Today many designers simply revert to saying things like, “My game is *Call of Duty*, but it is set in a maximum security prison, where you have to escape.” In most cases, the designer will borrow the interface and control scheme from *Call of Duty* and then design the content to fit within these parameters, with perhaps a new feature or two thrown in. That is fine, and it might be a fun game, but it is never going to be innovative. The key to avoiding producing nothing but clones of existing games is to go back to your original concept and ask yourself, “What is special about this idea?”

In the prison example, the concept was to escape from prison. The conflict is clear: The prisoner must outsmart the security. Now how can you do this in a new way? What does a prisoner need to do to break out of prison? What types of tools and weapons and obstacles are there? As designer, you should play with how to represent the tension of this particular situation and the excitement of it in both the controls and the interface. Experiment with new ways of visualizing these elements, assign them properties, and allow them to interact with one another. As you can see, the interface is coming from the gameplay, not vice versa.

The best approach is never to design the interface first, but let it evolve from the necessities mandated by the function of the game. In other words, form follows function.

### Metaphors

Visual interfaces are, at their roots, **metaphorical**. They are graphical symbols that help us to navigate the arcane universe that is the computer. You are probably most familiar with the desktop metaphor that both the Microsoft Windows and the Macintosh operating systems share. File folders, documents, in-boxes, and trash cans are all metaphors for various system features and objects. This metaphor has been successful because it helps users contextualize the experience of working with various objects on the computer in a way that is familiar.

When you design your game interface, you need to consider its basic metaphor. What visual metaphor would best communicate all the possible procedures, rules, boundaries, etc., that your game contains? Many games use physical metaphors linked to their overall themes. So, for example, the objects a character can carry in a role-playing game are placed in a backpack. Just like in my discussion of premise in Chapter 4 on page 105, interface metaphors take the dry, statistical facts linked in the computer’s memory and display them in a way that fits with the experience of the game.

When creating a metaphor, it is important to keep in mind the **“mental model”** that players will bring with them to the game. This mental model can either help players to understand your game, or it can cause them to misunderstand it. Mental models include all of the range of ideas and concepts that we associate with a particular context. For example, if I were to make a list of concepts that come to mind when I think about a circus, I might come up with something like this: the ringmaster, the rings, clowns, high wire, barkers, sideshows, animals, popcorn, cotton candy, master of ceremonies, etc.

If I were making a game that used the metaphor of a circus for its interface, I might decide to have the ringmaster be the host or help system. The rings might be different game areas or types, and popcorn and candy might be power-ups. Using this metaphor helps to visualize this information in an entertaining way.

However, if you are not careful, your metaphor can also obscure navigation. Each of the concepts I listed has its own range of associations as well, and sometimes the mental models we bring to a metaphor can cause more confusion than clarity.

> [!success] Exercise 8.4: Metaphors
> Generate a list of potential metaphors for your original game interface. They can be anything: a farm, a road map, a shopping mall, a railroad—you choose. Now free associate on each metaphor for five minutes. List any concepts that come to mind.

### Visualization

In the midst of a game, players often need to process many types of quantitative information very quickly. A good way to help them do this is to visualize the information so that a glance will suffice to let them know their general status. We are all familiar with visualization techniques: the gas gauge in your car sweeps in an arc from full to empty, the thermometer bar rises as the temperature goes up. These examples both use cultural expectations to cue us as to what they mean—the arc sweeping left or down means the amount of gas is declining; a rising bar means that something is going up. This is called **“natural mapping,”** and game interfaces can make good use of them.

![Figure 8.16 Quake health meter in three states](https://cdn-mineru.openxlab.org.cn/result/2026-12-15/3e64a2d4-26eb-4644-848e-3f048cf9f57a/54f9629bc4b02197d67833d1856262c694ffa91f8326ff927f4749e17407bc0b.jpg)
*Figure 8.16: Quake health meter in three states*

The *Quake* interface I have discussed before is actually a classic example of using natural mapping to visualize an aspect of the game state. The face in the center represents my health—when I start the game, the face is angry and snarling but healthy. As my character takes hits, the face becomes bruised and bloody, letting me know my status in a glance.

The avatar interface for a game such as *Dance Central 3* is another good example of natural mapping. Many Kinect games, this one included, mirror the player’s body movement as part of the interface. In *Dance Central 3*, the movement is enhanced by animations that make the players feel empowered in their dance abilities.

> [!success] Exercise 8.5: Natural Mapping
> Are there any opportunities to use natural mapping in your original game interface? If so, sketch out these ideas to clarify how the designs might function. You can use these ideas later when you lay out your full interface designs.

### Grouping Features

When you organize your desk, you probably sort things into similar groups—all the bills go together, all the business cards together, all the pens and pencils together, etc. Designing an interface requires the same kind of thinking. It is often best to group similar features together visually so that the player always knows where to look for them.

If you have several types of health meters, for example, do not put them in different corners of the screen—group them together. If you have several combat features, you can make them more convenient to access by putting them on a single control panel. Or if you have communication features in your game, it will make sense to group these as well.

> [!success] Exercise 8.6: Grouping
> Take a stack of index cards and list one control from your interface on each card. Sort the cards into groups that make sense to you. Try the same exercise with three or four other people. Notice the similarities and differences between each person’s decisions. Does this exercise give you any ideas on how best to group your game’s controls?

### Consistency

Do not move your features from one area to another when changing screens or areas of the game. As Noah Falstein counters in his *Game Developer* magazine column “Better By Design,” consistency might be the hobgoblin of small minds, but it is also important in establishing a usable interface.[^8] Have you ever played a game in which the exit button moved from the upper right on one screen to the lower right on another? If so, you have experienced the frustration of inconsistency.

### Feedback

Letting the player know, through visual or aural **feedback**, that their action has been accepted is critical. A good designer always provides some sort of feedback for each action the player makes. Feedback systems are something that you will want to incorporate into your digital prototype early to test whether it is actually communicating effectively to players.

Aural feedback is very good for letting the player know that input has been received or that something new is about to happen. Audio designer Michael Sweet discusses aural feedback in his sidebar on page 378. Aural feedback, while very useful for creating a responsive interface, is not usually effective for giving precise data like the exact status of a player’s resources or letting the player know where their units are. In this case, you will likely need to come up with a method of visual feedback.

> [!success] Exercise 8.7: Feedback in Your Game
> Determine what types of feedback your game needs to communicate effectively to the player. Decide how best to present this feedback: aurally, visually, tactilely, etc.

---

## Prototyping Tools

You might have noticed that this is the first chapter of this book to deal directly with programming your game. That is because I feel that games should be approached first in terms of their experience design, and their technology should provide solutions for that overall experience, rather than driving the design process. It is beyond the scope of this book to teach you how to program, but I highly encourage you to learn at least one programming language—even if you do not plan to be a programmer. Game designers need to be literate in programming concepts so that they can create feasible designs and also so that they can communicate effectively with their technical team members. (Programmers should also be literate in the design process for the same reasons.) Being literate in programming concepts is what is called **“procedural literacy.”** In this context, it means having a good grasp on how computers work, how code is structured, and the general principles behind game programming.

### Programming Languages

If you do not have programming skills, I recommend that you take a class in beginning programming; you can usually find classes like this at local community colleges, universities, or even at many high schools. If you cannot find a class, there are many books on the subject. Make sure you use a book that is exercise driven—the best way to learn to code is to do it. Which programming language you learn is up to you. The standard languages for today’s PC and console games are C++ and C#. Mobile games range from Objective-C for the iPhone to J2ME to Java or C++/C#. One of the benefits of both C++ and C# is that they are object-oriented languages, which means sections of code can be reused. This leads to efficiencies during production and is good for creating large-scale applications where dozens of programmers are working on the same project.

However, before you jump into C++ or C#, you may want to get started with something simpler. A good tool for beginners, and especially visual and creative thinkers, is **Processing**. This open-source programming language is very easy for creative designers to pick up, even if you have no programming background. And, best of all, it is completely free. You can download it at processing.org. There are also great resources for learning how to program in Processing available at that site. I recommend Daniel Shiffman’s *Learning Processing* if you are brand new to programming.

### Game Engines

Using a **game engine** to prototype can save you a lot of time and resources. However, it can also push you into design decisions based on what the engine can do, so using a game engine is a trade-off. Some game engines are open source, meaning that if you have the ability, you can go into the engine code and modify it to support your original gameplay ideas. Others only allow you to script game action using the existing features of the engine.

**Unity 3D** offers the most popular game engine for prototyping and also for indie development. Its editor allows even beginning developers to create a range of sophisticated gameplay, from 2D to 3D, and to deploy it on varied platforms, including Mac, PC, online, iOS, Android, consoles, and VR systems. It has a free option for students and indies so that you can get started on your game without a big budget for purchasing tools. Once you start making money, you can upgrade to the higher-level subscriptions. Other easy-to-learn game engines include GameSalad, GameMaker: Studio, RPG Maker VX Ace, Adventure Game Studio, and The Games Factory 2. Each of these has its limitations, but they can offer the beginning game designer/programmer a chance to prototype ideas quickly and effectively. Development tools that are not full game engines but are nevertheless very useful for prototyping are Flash and, as I’ve already mentioned, Processing. And for younger game designers, there are tools like Scratch from MIT, Microsoft’s Kodu, *Gamestar Mechanic*, and *LittleBigPlanet*, all of which are game-like or game-based game creation tools for player/designers as young as 9 or 10.

Probably the most powerful and widely used commercial game engine is the **Unreal Engine**. This engine has been used for many high-end games including *BioShock Infinite*, *Mass Effect 3*, and, of course, the *Unreal* games. If you look carefully at the screenshot of the editor for the Unreal Engine in Figure 8.17, you will notice that it includes the same formal elements found in my first-person shooter prototype—a map grid, rooms, units, objects, etc. In fact, spending time using an editor such as this is a good way to get a feel for a specific genre of game. Several years ago, Unreal moved to an entry-level pricing model that is friendly to students and indies, representing an interesting choice for ambitious independent projects. However, if you are just getting started with game development, you will likely do better with a simpler engine until you gain more experience.

![Figure 8.17 Unreal Engine editor (game type: first-person view)](https://cdn-mineru.openxlab.org.cn/result/2026-12-15/3e64a2d4-26eb-4644-848e-3f048cf9f57a/b8eb5b8a63c233c4ab351d7933c11b16317ef27ac154e3971c3b8f7e52aa6ffc.jpg)
*Figure 8.17: Unreal Engine editor (game type: first-person view)*

### Level Editors

Another useful and fun way to learn about programming even if you do not have a background in computer science is to experiment with **level editors**. Level editors are programs that are used to create custom levels of PC and console games. They are typically drag-and-drop tools, so you do not have to be a programmer to use them. Creating a custom level will expose you to the formal system guts of a game and help you learn how to prototype your own games. Some level editors come with the games, and some are created by third parties. Many can be downloaded from the Internet for free once you have purchased the game.

Figure 8.18 shows a third-party editor for *Minecraft*. This editor allows you to edit blocks, mods, and players to create new content for the game. The *Minecraft* community has created hundreds of such tools to support its desire to develop content within the game. Designing within a game like this is a great way to get your feet wet in digital development. *LittleBigPlanet* also has a sophisticated level editor as part of its Create mode, as mentioned already. And the *Portal 2* level editor has been released publicly and with educational tools for use in schools. This tool can be used to create lessons focused on boosting critical thinking, spatial reasoning, and problem-solving skills.[^9]

![Figure 8.18 Minecraft editor](https://cdn-mineru.openxlab.org.cn/result/2026-12-15/3e64a2d4-26eb-4644-848e-3f048cf9f57a/c71208bcf5e7f995b42faef84388768923395eb93ddccc5da00632cfd6496c64.jpg)
*Figure 8.18: Minecraft editor*

The genre of real-time strategy also allows for in-depth level editing. Game developer Blizzard Entertainment calls their level editor for *WarCraft III* the “world editor.” It allows you to create your own *WarCraft III* maps and manipulate nearly every facet of the game. It is the same editor that the level designers at Blizzard used to make the tutorial levels for the commercial game. Becoming familiar with level editors such as this is a good way to understand basic RTS game design.

![Figure 8.19 WarCraft III world editor (game type: real-time strategy)](https://cdn-mineru.openxlab.org.cn/result/2026-12-15/3e64a2d4-26eb-4644-848e-3f048cf9f57a/03218383c89001be329368fde5c33cc82c5604191497b685dd905c20c190521c.jpg)
*Figure 8.19: WarCraft III world editor (game type: real-time strategy)*

The screenshot in Figure 8.20 shows how you can set the board size for a *WarCraft III* map. Like in most games, a bigger, more complex grid often lengthens the game time, while a smaller, simpler grid makes for a shorter and often more intense experience.

![Figure 8.20 WarCraft III world editor: choose map size](https://cdn-mineru.openxlab.org.cn/result/2026-12-15/3e64a2d4-26eb-4644-848e-3f048cf9f57a/e02111f5626f18e732584c9355ddf64c1ad37e8cb20234820e5239b41d36610b.jpg)
*Figure 8.20: WarCraft III world editor: choose map size*

The unit editor in Figure 8.21 allows you to define properties for units in a game session. The default numbers are numbers set by the game designers at Blizzard. As you start to play around with the numbers, you might wonder how the designers came to choose certain values for each unit. The answer is through prototyping and playtesting. More powerful units have higher costs in terms of resources and build time. For example, the knight unit comes with 800 hit points and a ground attack strength of 25. It is almost two times more powerful than the footman unit, which comes with 420 hit points and a ground attack strength of 12.5. The knight has a commensurate cost of 245 gold plus 60 wood compared to the footman’s cost of 135 gold and 0 wood. Also, the knight has a long build time, 45, compared to the footman’s short build time of 20. So there is always a trade-off balanced into the game.

Every unit property in *WarCraft III* had to be meticulously playtested and tweaked based on benefits versus cost until the game system balanced. If any number were out of proportion, experienced players might mass-produce that unit, making all other units irrelevant.

![Figure 8.21 WarCraft III world editor: unit properties](https://cdn-mineru.openxlab.org.cn/result/2026-12-15/3e64a2d4-26eb-4644-848e-3f048cf9f57a/af9a52115ebb32de8c23399cd7ca7cd0d31cf88f5eb17f94a7480a4aa02d6e0f.jpg)
*Figure 8.21: WarCraft III world editor: unit properties*

> [!success] Exercise 8.8: Creating a Digital Prototype
> Take the question or concern about your original game concept that you generated in Exercise 8.1 and come up with a potential solution for that concern. I advise starting simply, with a question about your controls or interface, for example. Then develop a digital prototype of your solution. Test your idea using the playtesting techniques described in Chapter 9.

---

## Conclusion

Now you have worked through your game concept as both a physical prototype and started working through your digital prototyping process. As you continue, you are sure to discover more questions about your design that will lead to new and different ideas that will need prototyping.

Playtesting and iterating these concepts is an exciting and creative process. The next several chapters deal with how you take your initial ideas and, through a rigorous playtesting process, develop them into working gameplay that is ready for production.

---

## Designer Perspective: David Perry

> [!example]+ Interview: David Perry (CEO, GoVyrl.co)
> David Perry is a game designer, producer, author, and entrepreneur whose long list of credits includes *Teenage Mutant Ninja Turtles* (1990), *The Terminator* (1992), *Cool Spot* (1993), *Global Gladiators* (1993), *Disney’s Aladdin* (1993), *Earthworm Jim* (1994), *Earthworm Jim 2* (1995), *MDK* (1997), *Sacrifice* (2000), *Enter the Matrix* (2003), and *The Matrix: Path of Neo* (2005). In 2012, Sony bought Gaikai, a cloud gaming company he co-founded, for $380M dollars, and in 2017, he became CEO of GoVyrl.co to build technology for influencers.
>
> ![David Perry](https://cdn-mineru.openxlab.org.cn/result/2026-12-15/3e64a2d4-26eb-4644-848e-3f048cf9f57a/0c4957b08c8e5cc7bbb0bdcb82b15cae37bc8042a8a6ca8de97a1f70584d8e48.jpg)
>
> **On getting into the game industry:**
>
> I started getting paid to make games before you could buy games in local stores. Back in those days, you bought special magazines or books filled with games written in a programming language called “BASIC.” The reader would have to type the entire game that they wanted to play into their computer by hand. Sometimes it would take them hours, then when they tried to actually play the game, if they had made one single typo, the game would likely break and they could spend another hour just looking for their mistake. Interestingly, by getting to see the code, you quickly learn how it works. So that’s what I did; I wrote tons of games to be printed in magazines and, finally, books. When games were sold in stores, I was offered a job to start making a “real” professional game (in a box), so I left school at 17 (without a degree) and never looked back.
>
> **On favorite games:**
>
> I like the *Battlefield* series (multiplayer) and *Grand Theft Auto* because you feel you can do anything. The world is your oyster. You can choose to play the way the game wants you to or choose to just have fun and entertain yourself. I think that’s a great option for gamers because some of them want to be entertained right now, and some of them are very creative and are quite happy to entertain themselves. I like *The Last of Us* and *Max Payne* for their action sequences as you feel immersed in their world and can really get into the action. I like real-time strategy games (started with *Command & Conquer*) because I love the chaos of managing lots of things at once. For sports, I like *FIFA*, as it keeps improving, and for simulation, I still play *Flight Simulator* (annoyingly, Microsoft got rid of the team that made it). These days, I play quite a few mobile games and love high-quality “console gaming on the go” with PlayStation Vita.
>
> **On inspiration:**
>
> I like designers who think big, so I’m always interested to see what people like Rob Pardo, Peter Molyneux, Hideo Kojima, or Warren Spector do. Basically, they think big right out of the box. You can take it to the bank that whatever they do next will be interesting and challenging. I like that, and I wish more people did it.
>
> **On the design process:**
>
> I tend to find that I get most of my ideas in my car when driving. It usually starts with a hook, meaning something I want to experience in the game I’ve not seen or experienced before. Some programmers love this, some hate it, because you can be sure I won’t propose anything that’s easy.
>
> **On prototyping:**
>
> Prototyping is important. I tend to try to do it visually first: What would this look like? Brainstorming is essential at this phase. Then we move to code. Then we refine that code until we decide either to give up and try another direction or to lock it down and move on.
>
> **On solving a difficult design problem:**
>
> I get pitched a lot of games, and the biggest design problem I see is not to be clichéd; don’t be like everything else out there. I made a book called *David Perry on Game Design* as I found some ways to help people generate completely new game ideas. One area I wish there was more focus is “humor,” as even a tiny bit goes a long way. Just imagine *Angry Birds* with zero humor; it would be “The Catapult Game,” with the exact same physics, tossing rocks and knocking things down. That’s WAY less interesting than funny bird sounds and feathers flying. I think one of the key things that helped *Earthworm Jim* was that it supplied some humor when so many competitors didn’t.
>
> **On taking risks:**
>
> Over the last 30 years, I have taken a lot of risks, and luckily, enough of them have paid off. As a result, I’ve had my share of number-one hits, but I’ve also had games that, well, cough cough, kinda sucked! Making games is all about learning, and I can assure you that all these years later, I’m still learning new things every single day. I think I am most proud of the fact that I ran a development studio for 12 years and some of that was through pretty difficult times. We had a lot of fun, paid millions in royalties to the teams, and many team members had pretty fantastic career boosts. On the development side, the last game I personally programmed was *Earthworm Jim*, and I still remember that time very fondly. (Someday I’ll get back to programming!)
>
> **Advice to designers:**
>
> I am going to completely re-make www.dperry.com when I get time so it offers more help to new designers; I also have www.gameindustrymap.com to help people find jobs by knowing what companies are located around them. Overall? Passion is key! If you feel interested in getting into the industry, that’s not enough. You need to be willing to put everything else aside (including sleep) if you plan to compete in this industry. Those with the passion will go far; those without will end up frustrated and tired. Is it worth it? Heck yes!
>
> How do you know if you’re a designer? Can you SEE the world & situations in your mind and describe it/them in detail? If yes, then you seem to have the DNA. Good luck!

---

## Designer Perspective: Elan Lee

> [!example]+ Interview: Elan Lee (Creator of Exploding Kittens and Bears vs. Babies)
> Elan Lee is a game designer and creative entrepreneur whose credits include the groundbreaking alternate reality games *The Beast* (2001), *I Love Bees* (2004), and *Nine Inch Nails—Year Zero* (2007), as well as the breakout hit card game *Exploding Kittens*. He began his career at Industrial Light and Magic, and co-founded several innovative game companies, including 42 Entertainment and Fourth Wall Studios. Before starting Exploding Kittens, he was chief design officer at Xbox Entertainment Studios.
>
> ![Elan Lee](https://cdn-mineru.openxlab.org.cn/result/2026-12-15/3e64a2d4-26eb-4644-848e-3f048cf9f57a/59c61395650fa0121f4cd5c00cec740d774bbe85ff079e0d0b40cd4f6fa522c4.jpg)
>
> **How did you become a game designer?**
>
> Years of hard work and determination, and never losing sight of… kidding! Games were just the thing I did while I should have been studying in school. Wrote tons of mods, designed my own levels, and quickly became obsessed with the kinds of stories a game could tell (and luckily for me, were not currently being told).
>
> I started a series of companies, largely by begging and stealing money from friends to remedy the situation.
>
> **On games that have inspired him:**
>
> The first game I can remember blowing my mind was Captain Kangaroo’s “Picture Pages” when I was around five years old. Don’t judge!
>
> The basic notion was to encourage kids to pester their parents into buying a weekly book called “Picture Pages” which was loaded with awesome puzzles, drawings, and stories. Then, on the weekly TV show *Captain Kangaroo*, The Captain (I can call him that because we go way back) would draw pictures and solve puzzles in his magical book and it was the SAME BOOK YOU WERE HOLDING IN YOUR HANDS!
>
> It was pure wizardry for me. My parents constantly told me that the people in the TV couldn’t actually see me, but here was burning proof in my two little mitts that I knew something they didn’t.
>
> Today, when I design games, they always include:
>
> - Breaking the fourth wall
> - Empowering the audience to take action
> - Instilling a sense of discovery
> - Making the real world feel a bit more magical
> - Including the audience in the storytelling process
>
> In looking back at those ideas, it seems pretty clear when the seeds were planted.
>
> **What exciting developments do you see in the industry?**
>
> This would be such an easy question if I only had a name for the thing I want to talk about. Okay so there have been a few big advances in the art of storytelling. Things like the campfire, the western theater, the printing press, the motion picture camera and now… this new thing. What should we call it? The Internet? Social networks? The Globally Connected Temporal Cross-Platform Meta Infrastructure? Yup, that sounds like a winner. Let’s go with that. We can call it the GCTC-PMI for short.
>
> Whatever you call it, the fact that we can use it to build games that take us out into the real world, games that move from one screen to another, games that we can play as a team of humans, and games that generally make us all feel like superheroes for doing the things that we’re already badasses at, makes me pretty excited to get to wake up in the morning and wear the title “designer.”
>
> **On a difficult design problem:**
>
> One of my majors in college was psychology (the other was computer science, which it turns out is a special combination that upon graduation gets you a call from the nice folks at the CIA asking if you’d be interested in exploring employment opportunities) and one of my most favoritest topics in psych was “reinforcement.” Reinforcement is the process of rewarding good behavior or punishing bad behavior and breaks down into a few basic categories:
>
> - **Positive Reinforcement**—Give the rat a treat every time he pushes the button (makes for very well-trained, but eventually too-fat-to-move rats).
> - **Negative Reinforcement**—Give the rat a giant electric shock every time he doesn’t push the button (makes for EXTREMELY well trained rats that spend most of their day cowering in the corner hoping for the sweet release of oblivion).
> - **Random Schedule Reinforcement**—Randomly determine whether or not to give the rat a treat every time he pushes the button (makes for extremely determined rats that are thrilled to spend their days repeatedly pushing the button because they’re sure they’ll get a treat if they push that button JUST ONE MORE TIME!!).
>
> So that third one really left a mark on me. It’s the notion that drives pretty much all of Las Vegas, and if one were to use his/her power for good instead of evil, it could make for some pretty awesome gameplay.
>
> So when I was designing *I Love Bees* for *Halo 2* the pitch basically went, “Okay, we’re going to take Chapter 1 of a radio drama, cut it up into little parts and broadcast them out to the audience over ringing payphones! It’ll be amazing!”
>
> They bought it, and the first week went pretty well. We posted a massive list of GPS coordinates and hundreds of thousands of players around the world dutifully went out to answer phones and reconstruct the story. They were excited. We were excited. There was much merriment in the world. Then came week number 2.
>
> The plan for week 2 was to do the exact same thing. More GPS, more payphones, and more story goodness. So it turns out that when faced with another wall of GPS coordinates and the daunting task of doing the exact same thing as the previous week, players started grumbling. By the third week of payphones, players started posting things like “Bees Raped my Childhood.” Thousands of players signed a petition called “For the love of god, no more payphones!!!” It was at about that time that I could most easily be found curled up in a ball under my desk weeping silently.
>
> But then I remembered the rats from college. The next week, instead of just making pre-recorded phone calls, we put a live actor on one of the phones at random—barking orders, giving challenges, and recording the entire interaction so that the lucky player who answered the randomly assigned payphone would literally get written into the story of *Halo*. Good old Random Schedule Reinforcement.
>
> The effect was glorious. Answering payphones was transformed overnight from a mundane chore to a coveted community event. Players started dressing up in costumes to answer payphones. They started taking their friends with them to answer payphones. They even started hosting parties around the randomly ringing payphones in their cities.
>
> *I Love Bees* is commonly referred to as the largest Alternate Reality Game in history, and I have those poor tortured rats to thank. It was a magical moment for me, and one of the most important game design lessons I’ve ever learned.
>
> Next time, I’ll try the electric shock method just to make sure it wasn’t a fluke…

---

## Further Reading

> [!cite] Recommended Books
> - Arnowitz, Jonathan, Michael Arent, and Nevin Berger. *Effective Prototyping for Software Makers*. San Francisco: Morgan Kaufmann, 2006.
> - Dawson, Michael. *Beginning C++ Game Programming*. Boston: Thompson Course Technology, 2004.
> - Gibson Bond, Jeremy. *Introduction to Game Design, Prototyping, and Development: From Concept to Playable Game with Unity™ and C#* (2nd Edition). Upper Saddle River: Addison-Wesley, 2017.
> - Maurina, Edward. *The Game Programmer’s Guide to Torque*. Wellesley: A K Peters, 2006.
> - Norman, Donald. *Design of Everyday Things*. New York: Doubleday, 1990.
> - Overmars, Mark, and Jacob Habgood. *The Gamemaker’s Apprentice: Game Development for Beginners*. Berkeley: Apress, 2006.
> - Shiffman, Daniel. *Learning Processing*. Burlington: Elsevier, 2008.
> - Tufte, Edward. *Envisioning Information*. Cheshire: Graphics Press, 1990.

---

## End Notes

[^1]: Todd, Eric. “*Spore* Preproduction through Prototyping,” presentation at Game Developers Conference, March 23, 2006.
[^2]: Carless, Simon. “GDC: Prototyping for Indie Developers,” Gamasutra.com, March 6, 2007.
[^3]: Lally, John. “Giving Life to *Ratchet & Clank*: Enabling Complex Character Animations by Streamlining Processes,” Gamasutra.com, February 11, 2003.
[^4]: Takahashi, Keita. “The Singular Design of *Katamari Damacy*,” *Game Developer*, December 2004.
[^5]: Stern, Zach. “Creating *Osu! Tatakae! Ouendan* and Its Recreation As *Elite Beat Agents*,” Joystiq.com, March 8, 2007.
[^6]: Parker, Rowan. “Postmortem: Q-Games’ *PixelJunk 4AM*,” Gamasutra.com, April 3, 2013.
[^7]: Hecker, Chris, and Chaim Gingold. “Advanced Prototyping,” presentation at Game Developers Conference, March 23, 2006.
[^8]: Falstein, Noah. “Better By Design: The Hobgoblin of Small Minds,” *Game Developer*, June 2003.
[^9]: Santos, Alexis. “Valve announces Steam for Schools, helps teachers create educational *Portal 2* levels,” Engadget.com, June 22, 2012.
