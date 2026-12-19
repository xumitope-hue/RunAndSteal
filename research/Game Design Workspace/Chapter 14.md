# Chapter 14: Communicating Your Designs

I have said throughout this book that digital game development is an inherently collaborative medium. In the last two chapters I have talked about all the various types of people who make up that collaborative environment, as well as the stages of the production process. One of the most important parts of managing this process is sharing the overall vision of the game between all of the team members. If your team is very small, or if you are working alone, this might not be a problem. But most games are complex enough, and most teams are large enough, that the most effective way to ensure communication is some form of documentation.

There are no industry standards for this documentation, though there are several trends that have taken hold over the evolution of the industry. The first trend was a large, single document created by the game designer. This **“design document”** described all of the elements of the game in as detailed a manner as possible, including mechanics, user interface, art, sound, story, and levels. **Design wikis** are an evolution of the design document that allow for online collaboration between team members. Many teams use simple online collaboration tools such as Google Docs to document and share ideas. And some teams use only minimal documentation, such as **“design macros,”** relying on strong communication, rapid prototyping, and execution skills. Most teams require some level of documentation, however, in order to align their vision and work effectively.

No matter what format, tools, or level of detail are used, the goal of design documentation is the same: to communicate ideas and decisions that have been made about the game among all of the members of the team. Designs change as the team works, so you can’t think of this documentation as something that is ever set in stone. Rather, think of it as capturing the results of a Sprint, a design review, or a brainstorm. These results are ephemeral. You think you will remember what the scrawled diagram on your whiteboard means later on, but unless you clarify and document, that information will fade away quickly. In this chapter I will describe some good techniques for balancing the need for design documentation with the evolution of a game project. Not all of these techniques will be applicable to your current game or team, but you may find them useful in future situations.

---

## Visualization

One of the most effective ways to communicate complex information is visually. Think about how much information can be shown in something like the blueprint of a building: the size of rooms; the layout of the space; the placement of doors and windows, stairs, and electrical outlets. Imagine reading a block of text describing your house versus seeing a layout of the same information. Like a building, a game is a complex combination of spatial, temporal, and tactile designs. Communicating these designs is sometimes best done by abstracting and visualizing key components.

Riot Games’ Lead Designer Stone Librande advocates what he calls **“one page designs,”**[^1] a visualization that gets to the core of a design quickly and simply. Librande came up with this idea when he noticed that the programmers on his team would tack up his UI flow diagrams above their desks for easy reference, while ignoring the larger design document. He quickly realized that these visualizations were communicating just the right level of information in a way that was easy for them to access.

Some of the elements of games that are best visualized in this way include the spatial layout of levels, the UI, the relationship between unit types, character evolutions, and more. Examples of Librande’s one page design from Electronic Arts’ *The Simpsons Game* can be seen in Figure 14.1. This shows the evolution of the game map from a paper prototype to a digital map, to the fully detailed design with callouts for each game area.

![Figure 14.1 Design visualizations](https://cdn-mineru.openxlab.org.cn/result/2026-12-15/1823d475-128b-4be4-abbe-f9bd9ca25082/ff7d8c006f9da3e32091f9d1b36270c0f290868085f8f434c6a86f1e462b2831.jpg)
*Figure 14.1: Design visualizations*

Sometimes the aspect of a design you’re trying to communicate is more abstract than a map. Perhaps you need to communicate a change in tone over time. If you think back to the diagrams created by Jenova Chen to describe the emotional arc of the game *Journey* on page 120, you can see that his visualization of that arc was a key part of communicating his design concept.

### Flowcharts

If you are trying to communicate a hierarchy or a process, using a **flowchart** to visualize this idea might be the best solution. A flowchart is a great way to think through all the possible paths that a player might take through your game.

![Figure 14.2 Wheel of Fortune flowchart](https://cdn-mineru.openxlab.org.cn/result/2026-12-15/1823d475-128b-4be4-abbe-f9bd9ca25082/12012c14b33697daef014446f0211a488245f7a80e067f8b16cd226f28f86fe9.jpg)
*Figure 14.2: Wheel of Fortune flowchart*

Often, you can combine a basic flowchart with rudimentary UI designs to give a full sense of what will be on each screen. These rough UI designs are called **wireframes**, and they are an excellent communication tool between the designer, the artists, and the UI programmers. As can be seen in Figure 14.3, the UI wireframes don’t address look and feel or final layout, but rather block out all of the elements in a simple manner that can be referenced as visual concepts and technology are developed. Later in the process, the QA team will likely refer to them as well when creating a test plan.

![Figure 14.3 Wheel of Fortune wireframes and interface designs](https://cdn-mineru.openxlab.org.cn/result/2026-12-15/1823d475-128b-4be4-abbe-f9bd9ca25082/7565e58f85e1c016eb8c1edf791395b2a60249c22b69b613b73ac2668a2039fc.jpg)
*Figure 14.3: Wheel of Fortune wireframes and interface designs*

In addition to wireframes, flowcharts can also be used to visualize relationships between various game objects, like unit types or characters. So, you can show how a unit might be upgraded, or how a character’s abilities might change as the game progresses. You can make flowcharts using a tool like Microsoft Office Visio, Edraw, or Inspiration. There are also online flowchart and wireframe services such as Lucidchart or Balsamiq Mockups. Adobe XD CC offers solutions for mocking up mobile apps, which may be useful for some game designs. Some of these tools allow you to create simple clickthrough prototypes of your UI designs for demos and testing.

> [!success] Exercise 14.1: Flowchart and Wireframes
> Either on paper or using one of the tools mentioned earlier, create a full flowchart for your original game design. Next, create a complete set of wireframes for every interface state in the game. Last, annotate your wireframes with callouts describing how each feature works.

### Tables and Spreadsheets

In addition to territory, processes, and hierarchies, you may also need to visualize data using a **table** or **spreadsheet**. One of the most valuable skills you can learn as a designer is how to work with spreadsheets. For example, imagine your game has many different unit types, all of which cost varying amounts of money to purchase and have different strengths and weaknesses. Visualizing all of this data in a spreadsheet cannot only help communicate this information to your teammates, but it is also the best way to test and tune these variables. If you are able to save out a data file from your spreadsheet to test in a game build, you’ll be able to try many variations quickly and efficiently. In this example, the design documentation functions as a prototyping tool as well as a communication tool, which is the best of both worlds.

|   | A | B | C | D | E | F |
|---|---|---|---|---|---|---|
| **1** | **Unit name** | **Cost** | **Speed** | **Damage** | **Armor** | **Range** |
| **2** | Redshirt | 10 | 50 | 30 | 70 | 5 |
| **3** | Blueshirt | 10 | 25 | 50 | 50 | 5 |
| **4** | Command | 20 | 10 | 30 | 20 | 20 |
| **5** | Scout | 30 | 75 | 10 | 20 | 80 |
| **6** | Medic | 30 | 30 | 10 | 50 | 10 |
| **7** | Security | 5 | 40 | 90 | 90 | 10 |
| **8** | Comms | 40 | 90 | 0 | 0 | 90 |

*Figure 14.4: Spreadsheet of unit data*

Tables can also be used to communicate relationships between game objects or actions. For example, if you think back to the Prisoner’s Dilemma matrix shown on page 359, each strategy represents a potential player action and the matrix describes the outcomes of those actions in combination.

### Concept Art

One of the most common types of visualization that is used in planning a game is **concept art**. On the one hand, this is extremely useful in giving an emotional sense of how the game will feel in play—the environments, the characters, the action, the tone. On the other hand, concept art rarely gives details that can be acted on by the programmers or even, sometimes, the artists. Concept art is most useful early in the process, when you are trying to find the feel of the game. Later, once the team knows what it is going for, more detailed forms of visualization become important, such as breakdowns of the character animations, level maps like those in Figure 14.1, or UI mock-ups.

![Figure 14.5 Character sketches from Jak & Daxter and Ghost](https://cdn-mineru.openxlab.org.cn/result/2026-12-15/1823d475-128b-4be4-abbe-f9bd9ca25082/d39514386d3bf0952590605d7f8270d46d28e899f3f97a2e48c53a6617d9a0c1.jpg)
*Figure 14.5: Character sketches from Jak & Daxter and Ghost*

For complicated sequences, **storyboards** are often a useful way to visualize the flow of an experience. You might use these for a cut scene, or even for an intricate level design. In addition to storyboards, a good visualization tool in the early design process is the creation of an **animatic**. This can be interactive or just an animation that shows how it will look when someone plays the game. As discussed on page 244, storyboards, concept art, and animatics are all techniques of aesthetic prototyping that help with the visualization and design process.

> [!success] Exercise 14.2: Concept Art
> Create some concept art for your original game idea, either for the environments or characters or both. You can just make sketches, or if you don’t feel artistic enough yourself, you might use this occasion to recruit an artist for your team.

---

## Description

While descriptive text may not be the optimal way of communicating your game design, it can be effective if it is all you are able to provide. When writing about your game, there are several levels of description to keep in mind.

The first is the kind of persuasive, creative writing that helps paint the top-level picture. This is what you’ll need when you write your concept document or a top-level summary of your game idea. Think of it as a more eloquent elevator pitch, one that communicates the gameplay and the sensibility of the project very quickly. Here’s an example from a sample concept document: “*Alphaville* is a fast-paced word-making game in which hundreds of players cooperate to form words and score the highest points. Each player represents a single letter of the alphabet and their goal is to join up with other player-letters within the game space and to form high-scoring words. Once a word is formed, players are re-spawned as a new letter.”

Note that this high-level description doesn’t give any info about how the game is going to be made, the look and feel, technology, etc. It is just the bare bones of the concept, teasing the very basics of the gameplay.

This kind of text is useful for early design communication, but very quickly, you’ll need to get into specifics. When you do, be precise and clear. Often it is useful to write in lists or bullet points rather than full paragraphs. Figure 14.6 shows a partial interface mock-up for the *Alphaville* game, which might be accompanied in your document by this bulleted list of features.

![Figure 14.6 Alphaville interface](https://cdn-mineru.openxlab.org.cn/result/2026-12-15/1823d475-128b-4be4-abbe-f9bd9ca25082/493c2d6d6a49b099508be468c4d9554a8d2123b7b631decc71d14e64617be648.jpg)
*Figure 14.6: Alphaville interface*

- **Time Remaining:** Displays the time left in the game.
- **Letter Value:** Shows the values of the letters by color.
- **You Are:** Lists the player’s current letter, point value, and current score.
- **Map:** Clicking on this button brings up the Map.
- **Activities:** This section has the controls that allow a player to make a word, join to the left, join to the right, and separate from joined letters.
- **Navigation:** Buttons for moving the player’s letter.
- **Message:** If the user types in letters on the keyboard, they will appear in the Message area. On hitting Enter, the Message will appear for the rest of the players in the room to see.

Always keep in mind that you are not creating the design document for its own sake—your objective is communication, so do whatever it takes to accomplish that goal. The text does not need to be lengthy or eloquent to get the job done.

> [!abstract]+ Sidebar: Virtual Reality and the Oculus Rift — Laird Malamed
> *by Laird Malamed*
>
> Laird Malamed is general manager and head of CORE Ops, Seattle, of Oculus VR, Inc. He also holds a part-time faculty position at USC’s School of Cinematic Arts. Prior to Oculus, Malamed was senior vice president and head of development at Activision Blizzard overseeing software, hardware, and manufacturing for products like *Guitar Hero*, *Call of Duty*, and *Skylanders*. Malamed held a variety of roles at Activision during his 16+ year tenure, including key positions in Activision’s internal studios, marketing, and European studios. Before joining Activision, Malamed worked as a sound editor at Sony Pictures and at Lucasfilm. Malamed holds a bachelor’s degree from MIT and a master’s from USC’s School of Cinematic Arts.
>
> **The Early Beginnings**
>
> Virtual reality (commonly called “VR”) sprang out of ideas created in the 1950s by Douglas Engelbart. Facing a decade of McCarthyism, scientists, and others dreamed of controlling reality and began to contemplate how computers, then room-sized behemoths, could offer an escape even if the world did not change. Others did not receive well Engelbart’s ideas about computers moving beyond large adding machines. Still, the idea remained popular with a handful of enthusiasts through the 1960s and 1970s, so work and research in the area continued. In the 1990s, VR became a popular idea again as exemplified by TV’s *Star Trek: The Next Generation* (the Holodeck) and cinema’s *The Matrix*.
>
> Merriam-Webster broadly defines virtual reality as “an artificial environment, which is experienced through sensory stimuli (as sights and sounds) provided by a computer and in which one’s actions partially determine what happens in the environment.”
>
> Put more elegantly, the promise of virtual reality is to allow the user to be teleported to another reality with a true sense of “presence”—a feeling of actually being there. This can be a “real” reality such as visiting Paris while sitting in Auckland. One would look around and see the Eiffel Tower, smell the fresh croissants and coffee, and hear native Parisian French spoken against a background of car horns while a light wind ripples across leafy gardens. Or it can be an imagined reality like the canyon of some Earth-like planet orbiting a distant binary sun. Or even still, a past reality—Paris again, but this time the Eiffel Tower is being built, and the car horns do not yet exist but horse-drawn buggies stampede by in a rush. This vision has been fueled by a passion to see and experience new and exciting moments but with a power akin to actually perceiving through our natural senses. No more boundaries on shimmering screens or surround sound created from five speakers.
>
> The implication for gaming was evident early in VR’s existence, and in the 1990s, perhaps tied to its rising public awareness, several failed attempts at VR systems for gaming fizzled in the market. As the definitions above state, VR presents an artificial world. Yet for consumer-level prices, the 1990s did not offer enough processing power and visual fidelity to sway buyers. Additionally, the field of view (how wide an image the user saw) did not pass above 40 degrees, far less than the 130+ degrees humans typically see. Thus, the experience was neither very virtual nor very real. VR failed.
>
> While VR research never abated over the next 20 years, particularly in military and medical research, VR for the masses remained elusive. Work by Professor Mark Bolas and others pushed the size of VR units down in size and weight. Computers and graphic cards improved in raw output. Could VR be finally ready?
>
> **VR Returns**
>
> Enter 18-year-old Palmer Luckey, who had spent much of his high school years tinkering and repairing cell phones. He also was a keen collector of old VR prototypes, amassing more than 40. A lifelong gamer, Palmer wondered if the lightweight, high-density cellular displays and some inexpensive optics and sensors could be cobbled together to form an affordable VR device. A series of events led him to connect with 3D-gaming godfather John Carmack, and ultimately his company Oculus VR was formed in mid-2012. A series of other companies such as Valve, HTC, Sony, Microsoft, and Samsung launched their own devices shortly thereafter.
>
> ![The original Oculus Rift developer kit and headset](https://cdn-mineru.openxlab.org.cn/result/2026-12-15/1823d475-128b-4be4-abbe-f9bd9ca25082/b26bab26f908b9a4cfd84e2ee982aabfc0c4ae2a184edf7aeaf6ec352da841cf.jpg)
> *The original Oculus Rift developer kit and headset*
>
> Virtual reality devices, such as The Rift, contain a headset resembling ski goggles within which are mounted small screens. Often these include integrated audio and plenty of adjustment points to make the experience comfortable for all users. Two optical magnifiers help create a 110-degree stereoscopic image. When worn, the Rift displays virtual images completely filling the wearer’s vision; the outside world is blocked. Sensors track a player’s head movements and send those signals to an attached computer. The computer program uses that data to send images to the screen corresponding to where the user is looking. Coupled with positional audio, the Rift has the ability to fulfill the longstanding promise of VR transporting users to new realities. Newer devices are focusing on all-in-one, where the computer, storage, and connectivity are all on the device itself; tracking is performed by vision sensor housed in the headset, so no external tracking is required.
>
> But what about content? Ultimately, the Oculus Rift and other VR platforms are canvases for designers and artists to paint. The Rift received numerous accolades for its ease of use and integration software. Any game may be modified in a few days to display images on the Rift. However, making that experience fun and being careful not to create simulation sickness experiences (where the brain’s physical sensory inputs are mismatched from the visual and auditory ones) is crucial.
>
> Like any platform, the device does many things well but has a number of limitations. Some of these are obvious—the user cannot see the real world; some become obvious when programming for the device—reading text in the Rift is difficult—and some are subtle and difficult to solve—user interfaces require redesigns. Voice recognition continues to evolve as another form of input.
>
> **Designing for VR**
>
> What the Rift does well is encompass the player in a whole new world of the designer’s choosing. Screen edges do not matter. The sense of scale is extraordinary. In fact, VR is most powerful when the player is encouraged and rewarded for looking around. Gamers have become accustomed to controlling a game world by using hands and fingers to manipulate mice, keyboards, and gamepads. However, the head and neck are excellent at looking by moving around. The most powerful experiences to date have focused on this direct control mechanism.
>
> For instance, CCP, the Icelandic developer/publisher of *EVE Online*, received praise for their VR-only game *EVE Valkyrie*. Players sit in a spaceship cockpit and engage in space dogfights. Ship control is accomplished by joypad (simulating what a pilot might manipulate in a cockpit), but aiming at enemies is done entirely by looking and tracking the targets with head movement. The view is first person, and one can even see one’s body when glancing down.
>
> Valve Software added a VR mode to the popular *Half-Life 2*. First-person action games present some unique challenges because the user is controlling the movement of a virtual character. The first-person view perfectly matches VR’s direct view. Yet turning and moving can confuse the senses (a phenomena less likely to happen in cockpit-based games such as *EVE-V* and *Hawken* because the brain understands it is controlling a vehicle in which the player is sitting). Valve’s Michael Abrash has reported that when playing VR games in short sessions over a week, people develop their “VR-legs.” What makes *HL2* remarkable, though, is the experience of NPCs speaking directly to the player as they speak. Alex, a female ally, is eerily real and engaging in a way not felt in the non-VR mode. She seems to make real eye contact. This power to engage the player directly provides an interface for developing experiences beyond any to date.
>
> Even simpler games can be taken to a new level by relying just on head movement. Pushy Pixel’s *Proton Pulse* is a game that takes the classic *Break Out* and turns it sideways. The blocks float in a tunnel in front of the player. A translucent paddle is controlled by head movement and sits directly in the player’s view. A proton light pulse can be deflected into the blocks by a flick of the neck. Look in the wrong place, and the pulse is lost.
>
> The key strengths of the Rift are its ability to map head movements, the encompassing field of view, and the direct connection visuals can have with the player. The designer needs to leverage those strengths to create amazing experiences. Some early content for the Rift focused the player’s view forward. While the nature of VR makes such titles much more powerful experiences than on a traditional 2D screen, a feeling of immersion is not realized. A film shown on a massive IMAX screen is more engrossing, but the experience is only an evolution of 100 years of moviegoing. For truly VR-only games, thinking through the interface, UX, and visuals simultaneously is a key design challenge.
>
> **Extending the VR Dream**
>
> Gestural and haptic controls, while not specific to VR, may offer a further refinement to the experiences. Experimental games have been done with various motion control systems. Students at USC created a virtual Holodeck by combining the Rift with backpack computers and motion control systems. The experience allows players to walk around a virtual space and see the results in the Rift. This team has gone on to found the VR start-up Survios.
>
> As displays improve, VR will find applications in a whole range of experiences beyond games. Medical interests include remote surgeries and training. Military applications range from war games to cultural simulations. Generals may view battlefields differently if able to fly over them in VR.
>
> Education will be improved as students visit historical moments in VR—imagine standing amidst the signing of the Declaration of Independence or watching Chuck Yeager break the sound barrier. Because experiences may and should extend beyond replicating real-world realities, students may also float inside a cell and watch DNA replicate. Students may take a fantastic voyage through the circulatory system. *Titans of Space* already allows Rifters to journey through our solar system.
>
> Architects relish designing and showing their creations in VR before a foundation is excavated.
>
> And projects like *Henry* and *The People’s House*, narrated by President Barack Obama, have already won Emmys for their exceptional VR experiences. Will an Oscar be far behind?

---

## Formats for Design Documents

When design documents were first introduced, they helped teams organize their ideas because now all of the information was in one place. Also, by writing the document, the game designer had to get into detail with her designs. The act of writing forced the designer to think through all of the elements of the game. Unfortunately, design documents were also long, tedious, and mostly text based. So inevitably, many of the team members did not read them or read them thoroughly. Also, as the game elements changed and evolved over the course of production, it became difficult to keep the design document current. Some designers still use stand-alone design documents, but as online collaboration tools have become available, most designers have moved to a form of collaborative tool, such as a wiki.

Design wikis are an evolution of the design document that solves some of the problems of a single document. A wiki allows for multiple authors to easily work on different sections. It is easier to access the most current version of the design, because it is always available online. It can be configured modularly, in small chunks of information, making it much easier to read and for team members to find the aspect of the design they are interested in. A wiki is decentralized, meaning that all of the team members can easily contribute, and since wikis offer tracking features, it is easy to see who made changes and when. By design, however, wikis lack central management features, so if many people are working on them, their organization can become sprawling and difficult to understand very quickly. One simple-to-use wiki tool is Notion.so, which allows for collaborative and very simple-to-use workspace creation that is great for a shared design process.

For small teams, collaborative tools like Google Docs can serve some of the same purposes as a wiki and/or design document with less overhead. Teams can group edit documents, spreadsheets, and presentations and save in shared folders. Like a wiki, this solution allows for collaborative work on the design in small chunks.

Whether you use a wiki or a stand-alone design document, the goals are the same: to communicate the overall concept of the game, the gameplay mechanics, interfaces, controls, characters, story, levels, etc. In short, everything the team needs to know about the design of the game. This design will change as the team works, so don’t think of it as something that is set in stone. As the feature teams review their working builds, they may find ways to simplify and merge features, or the artist may streamline the flow of the UI. These are great outcomes of a team that is working well together. Team communication is the overall goal of whatever methods you use to describe your design.

> [!success] Exercise 14.3: Research Collaboration Tools
> To get a feeling for the collaboration tools that you might use for your game documentation, research some of the examples above. What are their strengths and weaknesses? Talk with your team about their preferences. Decide on a tool for your team to use together.

---

## Contents

The game industry has no standard organization for documenting designs. It would be nice if there were a set formula or style to follow, like the standards for screenplays or architectural blueprints, but this simply does not exist. Everyone does agree that a good design document needs to contain all the details required to create a game; however, what those details are will be affected by the specifics of the game itself.

In general, the contents of a design document can be broken up into the following areas:

- Overview and vision statement
- Audience, platform, and marketing
- Gameplay
- Characters (if applicable)
- Story (if applicable)
- World (if applicable)
- Media list

The design document can also include technical details, or these can be articulated in a separate technical design document. The technical design document or the technical sections of the design document are generally prepared by the technical director or lead engineer.

When you approach the writing of a design document, it is easy to get distracted by the scope of the document and forget the ultimate goal: to communicate your game design to the production team, the publisher, the marketing team, and anyone else with a vested interest in the game. This is one reason I advise you not to write your design documentation until you have built and playtested a working prototype of your idea. Having this type of concrete experience with your proposed gameplay can make all the difference in your ability to articulate that gameplay in what you write about your game.

You should also keep in mind that your design document is a **living document**. You will likely have to make a dozen passes on each feature or section during the development process. In fact, if you use the visualization techniques described above, your goal would be to have team members mark these up with changes as new ideas arise. Images like these make great conversation starters, and an excellent design meeting might be entirely focused on marking up a diagram or a flowchart that you’ve just made. So don’t be too concerned with the sections listed below—be concerned with visualization and communication and adopt these sections only if they are useful to you.

Also, try to organize your document modularly so that it will be easier to update and manage as the information accumulates. This will make it easier for each group to find and update the sections that affect their work. Using a wiki to create your design document will naturally enforce this idea of modularity. You will want to create separate pages for the various areas or features and subpages for areas that require deeper descriptions, images, charts, or other materials.

The following outline is an example of how you might organize your design document. It is overly detailed in order to cover many possible types of information that you might need to include. I have noted under each section the types of information it should contain. Keep in mind that my goal here is not to give you a standard format that will work for every game, but rather to provide you with ideas for the types of sections you might want to include. Your game and its design should dictate the format you use for your own document, not this outline, and I don’t recommend creating a document containing all of these sections or levels of detail.

### 1. Design History

A design document is a continuously changing reference tool. Most of your teammates won’t have time to read the whole document over and over again every time that a new version is released, so it is good to alert them to any significant modifications or updates that you have made. As you can see, each version will have its own section where you list the major changes made in that iteration. If you use a wiki, this section will be replaced by the editing history feature of the software. This makes it simple and effortless to track changes to the document and to backtrack changes if it becomes necessary. For example, the following version list shows how the document is evolving as team members add and edit content:

- 1.1 Version 1.0—Concept and top-level gameplay
- 1.2 Version 2.0—Added platform info and control chart
  - 1.2.1 Version 2.1—Updated control chart to include PS4 controls
  - 1.2.2 Version 2.2—Updated platforms to include Nintendo Switch
- 1.3 Version 3.0—Levels 1–5 added

### 2. Vision Statement

This is where you state your vision for the game. It is typically about 500 words long. Try to capture the essence of your game and convey this to the reader in as compelling and accurate a way as possible.

#### 2.1 Game Logline

In one sentence, describe your game.

#### 2.2 Gameplay Synopsis

Describe how your game plays and what the user experiences. Try to keep it concise—no more than a couple of pages. You might want to reference some or all of the following topics:

- **Uniqueness:** What makes your game unique?
- **Mechanics:** How does the game function? What is the core play mechanic?
- **Setting:** What is the setting for your game: the Wild West, the moon, medieval times?
- **Look and feel:** Give a summary of the look and feel of the game.

### 3. Audience, Platform, and Marketing

#### 3.1 Target Audience

Who will buy your game? Describe the demographic you are targeting, including age, gender, and geographic locations.

#### 3.2 Platform

What platform or platforms will your game run on? Why did you choose these platforms?

#### 3.3 System Requirements

System requirements might limit your audience, especially on the PC or mobile phones where the hardware varies widely. Describe what is required to play the game and why those choices were made.

#### 3.4 Top Performers

List other top-selling games in the same market. Provide sales figures, release dates, and information on sequels and platforms, as well as brief descriptions of each title.

#### 3.5 Feature Comparison

Compare your game to the competition. Why would a consumer purchase your game over the others?

#### 3.6 Sales Expectations

Provide an estimate of sales over the first year broken down by quarter. How many units will be sold globally, as well as within key markets, like the United States, England, Japan, etc.?

### 4. Legal Analysis

Describe all legal and financial obligations regarding copyrights, trademarks, contracts, and licensing agreements.

### 5. Gameplay

#### 5.1 Overview

This is where you describe the core gameplay. This should tie directly into your physical or software prototype. Use your prototype as the model, and give an overview of how it functions.

#### 5.2 Gameplay Description

Provide a detailed description of how the game functions.

#### 5.3 Controls

Map out the game procedures and controls. Use visualizations like control tables and flowcharts, along with descriptions.

- **5.3.1 Interfaces:** Create wireframes, as described on page 451, for every interface the artists will need to create. Each wireframe should include a description of how each interface feature functions. Make sure you detail out the various states for each interface.
- **5.3.2 Rules:** If you have created a prototype, describing the rules of your game will be much easier. You will need to define all the game objects, concepts, their behaviors, and how they relate to one another in this section.
- **5.3.3 Scoring/winning conditions:** Describe the scoring system and win conditions. These might be different for single-player versus multiplayer or if you have several modes of competition.

#### 5.4 Modes and Other Features

If your game has different modes of play, such as single- and multiplayer modes, or other features that will affect the implementation of the gameplay, you will need to describe them here.

#### 5.5 Levels

The designs for each level should be laid out here. The more detailed, the better.

#### 5.6 Flowchart

Create a flowchart showing all the areas and screens that will need to be created.

#### 5.7 Editor

If your game will require the creation of a proprietary level editor, describe the necessary features of the editor and any details on its functionality.

- 5.7.1 Features
- 5.7.2 Details

### 6. Game Characters

#### 6.1 Character Design

This is where you describe any game characters and their attributes.

#### 6.2 Types

- **6.2.1 PCs (player characters)**
- **6.2.2 NPCs (nonplayer characters):** If your game involves character types, you will need to treat each one as an object, defining its properties and functionality.
  - 6.2.2.1 Behavior
  - 6.2.2.2 AI

### 7. Story

#### 7.1 Synopsis

If your game includes a story, summarize it here. Keep it down to one or two paragraphs.

#### 7.2 Complete Story

This is your chance to outline the entire story. Do so in a way that mirrors the gameplay. Do not just tell your story, but structure it so that it unfolds as the game progresses.

#### 7.3 Backstory

Describe any important elements of your story that do not tie directly into the gameplay. Much of this might not actually make it into the game, but it might be good to have it for reference.

#### 7.4 Narrative Devices

Describe the various ways in which you plan to reveal the story. What are the devices you plan to use to tell the story?

#### 7.5 Subplots

Because games are not linear like books and movies, there might be numerous smaller stories interwoven into the main story. Describe each of these subplots and explain how they tie into the gameplay and the master plot.

- 7.5.1 Subplot #1
- 7.5.2 Subplot #2

### 8. The Game World

If your game involves the creation of a world, you may want to go into detail on all aspects of that world.

- 8.1 Overview
- 8.2 Key locations
- 8.3 Travel
- 8.4 Mapping
- 8.5 Scale
- 8.6 Physical objects
- 8.7 Weather conditions
- 8.8 Day and night
- 8.9 Time
- 8.10 Physics
- 8.11 Society/culture

### 9. Media List

List all of the media that will need to be produced. The specifics of your game will dictate what categories you need to include. Be detailed with this list, and create a file naming convention up front. This can avoid a lot of confusion later on.

- 9.1 Art direction
- 9.2 Interface assets
- 9.3 Environments
- 9.4 Characters
- 9.5 Animation
- 9.6 Music and sound effects

### 10. Technical Spec

As mentioned, the technical spec is not always included in the design document. Often it is a separate document prepared in conjunction with the design document. This spec is prepared by the technical lead on the project.

#### 10.1 Technical Analysis

- **10.1.1 New technology:** Is there any new technology that you plan on developing for this game? If so, describe it in detail.
- **10.1.2 Major software development tasks:** Do you need to do a lot of software development for the game to work? Or are you simply going to license someone else’s engine or use a preexisting engine that you have created?
- **10.1.3 Risks:** What are the risks inherent in your strategy?
- **10.1.4 Alternatives:** Are there any alternatives that can lower the risks and the cost?
- **10.1.5 Estimated resources required:** Describe the resources you would need to develop the new technology and software needed for the game.

#### 10.2 Development Platform and Tools

Describe the development platform, as well as any software tools and hardware that are required to produce the game.

- 10.2.1 Software
- 10.2.2 Hardware

#### 10.3 Delivery

How do you plan to deliver this game? Over the Internet? Via an app service? At a brick-and-mortar location? What is required to accomplish this?

- 10.3.1 Required hardware and software
- 10.3.2 Required materials

#### 10.4 Game Engine

- **10.4.1 Technical specs:** What are the specs of your game engine?
- **10.4.2 Design:** Describe the design of your game engine.
  - 10.4.2.1 Features
  - 10.4.2.2 Details
- **10.4.3 Special considerations:** If your game includes special technical considerations, what are they?
  - 10.4.3.1 Features
  - 10.4.3.2 Details

#### 10.5 Interface Technical Specs

This is where you describe how your interface is designed from a technical perspective. What tools do you plan to use, and how will it function?

- 10.5.1 Features
- 10.5.2 Details

#### 10.6 Controls’ Technical Specs

This is where you describe how your controls work from a technical perspective. Are you planning on supporting any unusual input devices that would require specialized programming?

- 10.6.1 Features
- 10.6.2 Details

#### 10.7 Lighting Models

Lighting can be a substantial part of a game. Describe how it works and the features that you require.

- 10.7.1 Modes
  - 10.7.1.1 Features
  - 10.7.1.2 Details
- 10.7.2 Models
- 10.7.3 Light sources

#### 10.8 Rendering System

- 10.8.1 Technical specs
- 10.8.2 2D/3D rendering
- 10.8.3 Camera
  - 10.8.3.1 Operation
  - 10.8.3.2 Features
  - 10.8.3.3 Details

#### 10.9 Internet/Network Spec

If your game requires an Internet connection, you should make that clear in the specs.

#### 10.10 System Parameters

I won’t go into detail on all the possible system parameters, but suffice to say that the design document should list them all and describe their functionality.

- 10.10.1 Max players
- 10.10.2 Servers
- 10.10.3 Customization
- 10.10.4 Connectivity
- 10.10.5 Web sites
- 10.10.6 Persistence
- 10.10.7 Saving games
- 10.10.8 Loading games

#### 10.11 Other

This section is for any other technical specifications that should be included, such as help menus, manuals, setup and installation routines, etc.

- 10.11.1 Help
- 10.11.2 Manual
- 10.11.3 Setup

I want to emphasize again that the previous outline is merely a list of suggested topics that might need to be addressed to communicate your design. Every game will have its own specific needs, and the organization of your design document and process should reflect these needs.

> [!success] Exercise 14.4: Table of Contents
> Outline the table of contents for your original design document. Consider all the features of your prototype, flowchart, and wireframes when you are deciding how to describe your game. Draw from the example documents you downloaded from the web and the generic template found in this chapter.

---

## Design Macros

The list of potential types of information I’ve just presented you with is clearly too much for most games and for most teams to deal with in a realistic way. However, at each point in the development, certain types of information will be necessary. You’ll want to focus on creating documentation that is just enough. You need to discuss and listen carefully to your team members to find out exactly what they need from you and when.

One way to organize a useful high-level view of the game is by using what developer Naughty Dog calls a **“design macro.”**[^2] This is a spreadsheet of all the story beats, character goals, and gameplay moments that they plan to create. This information is worked out in meetings with the team and is synopsized in the macro. Because it is so concise, it can be easily moved around in the spreadsheet as the design changes and progresses. It is more compact and abstract than a design document and gives an excellent overview of the intended game experience. Of course, you may have more detailed information and visualizations for each section of the game that are not in the macro, but the beauty of the single spreadsheet is that it is an easy reference point for the entire team to think about the larger vision of the project.

| Levels | Look Description | Time of Day / Mood | Ally-NPC | Enemy Models | Macro Gameplay | Macro Flow | Free Climb/Dyno | Wall Jump | Free Ropes | Pendulum | Monkey Bars | Monkey Swing | Balance Beams | Carry Objects Heavy | Carry Objects Light | Traversal Gunplay v1 | Forced Walk | Puzzle | Stealth | Swim | Moving Objects | Push Objects | Gameplay Theme (Focus) | Trans-gun |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| **Warzone** | | | | | | | | | | | | | | | | | | | | | | | | |
| war-1-market | Nepalese city broken & burning | High Noon – War-torn & smokey | | Laz Army, HOT Freedom Fighters | Explore, Traverse, Minor Gunfights | Basic Gunplay, Traversal Gunplay | X | X | | | X | X | X | | | X | | X | | | | X | Basic Gunplay, Traversal Gunplay | X |
| war-2-streets | Nepalese city broken & burning | High Noon – War-torn & smokey | Chloe-2 | Laz Army, HOT Freedom Fighters | Explore, Traverse, Minor Gunfights | Basic Gunplay, Traversal Gunplay | X | X | | | X | X | X | | | X | | X | | | | X | Basic Gunplay, Traversal Gunplay | X |
| war-3-inside / war-4-highrise | Nepalese city broken & burning | High Noon – War-torn & smokey | Chloe-2 | Laz Army, HOT Freedom Fighters | Explore, Traverse, Minor Gunfights | Basic Gunplay, Traversal Gunplay, Get to higher ground (hotel) | X | X | | | X | X | X | | | X | | X | | | | X | Basic Gunplay, Traversal Gunplay | X |
| city | Nepalese city broken & burning | High Noon – War-torn & smokey | Chloe-2 | Laz Army, HOT Freedom Fighters | Explore, Traverse, Minor Gunfights | Skirt close to Laz Army | X | X | | | X | X | X | | | X | | X | | | | X | Basic Gunplay, Traversal Gunplay | X |
| city-2 | New area unlocked of City | High Noon – War-torn & smokey | Chloe, Elena-1, Cameraman | Laz Army, HOT Freedom Fighters | Traverse, Major Fight | Basic Gunplay, Traversal Gunplay | X | X | | | | | X | | | X | | X | | | | | Basic Gunplay, Traversal Gunplay | X |
| temple | Temple complex built in the middle of the city | Mysterious | Chloe, Elena-1, Cameraman | Laz Army, HOT Freedom Fighters, Dead Expeditions | Explore, Problem Solve, Escape | Portable Objects use for fending off bugs w/Fire, Water Currents | X | X | | X | X | X | X | X | X | | X | | X | X | | | Portable Objects use for fending off bugs w/Fire, Water Currents | X |
| city third pass | City + Train Yard | High tension | Elena-1 | Laz Army, HOT Freedom Fighters | Escape/Fight, Chase | | | X | | | | | X | | | X | | | | | | | | X |
| **Train** | | | | | | | | | | | | | | | | | | | | | | | | |
| train intro valley | Transition from warzone city to valley | | | | | | X | | | | | | | | | X | | X | | X | | | | X |
| valley loop | Lower valley region, Chinese rice fields, bamboo forests, and distant mountains | | | | | | X | | | | | | | | | X | | | | X | | | | X |
| valley lake straight | Lake w/Vista to the horizon | | | | | | X | | | | | | | | | X | | | | X | | | | X |

*Figure 14.7: Uncharted 2: Macro design*

In Figure 14.7, you can see the design macro for *Uncharted 2*, which includes descriptions of each of the levels, the “look,” time of day/mood, NPC allies, enemies, gameplay, the “flow” of the level, mechanics that will be used, the gameplay theme, weapons, vehicles, cinematic sequences, vistas, and more. This document is the only deliverable for Naughty Dog’s preproduction phase, because by completing it fully, they know they will have thought through many of the issues they will face during production.

> [!success] Exercise 14.5: Create a Game Macro
> Your game may be much simpler than *Uncharted 2*, but you can still create a game macro for all of your elements. Use a spreadsheet tool like Excel to define your levels, description, any characters, gameplay, mechanics, features, and theme or “feel” by section of the game.

---

## Conclusion

In this chapter, you have learned techniques for communicating and documenting your original designs. You have created flowcharts and wireframes and other types of visualization for your game. You have worked with your team, if you have one, to describe both the technical and creative tasks that will need to be accomplished to make your game a reality. You have thought about both the micro level of your design and the macro level.

Design documentation can be a useful communication tool or a millstone around the designer’s neck. Always remember that the purpose of your documentation is communication and articulation. A designer huddled in a cubicle writing in isolation for weeks on end will produce a document that is far less valuable than a designer who engages the team, includes them in the process, and works with them to build out each section as needed.

By working with the team, a designer will not only wind up with better design solutions but will also help focus the team on the project at hand. This is how living design documents are created, and when you have a living document, in which everyone is an acting coauthor, it becomes a force in and of itself, which serves to unite the team and give them a common platform from which to understand the game as it evolves.

---

## Designer Perspective: Anna Anthropy

> [!example]+ Interview: Anna Anthropy (Independent Game Designer)
> Anna Anthropy is an independent game designer and critic whose games include *Mind Fuck* (2009), *Lesbian Spider-Queens of Mars* (2011), *Savagery* (2011), *Keep Me Occupied* (2012), *Realistic Female First-Person Shooter* (2012), *Surfboard Cop* (2012), *The Hunt for the Gay Planet*, and *Triad* (2013). She is an avid supporter of people of any kind and skill making games and has authored a book about this trend, *Rise of the Videogame Zinesters: How Freaks, Normals, Amateurs, Artists, Dreamers, Drop-outs, Queers, Housewives, and People Like You Are Taking Back an Art Form*.
>
> ![Anna Anthropy](https://cdn-mineru.openxlab.org.cn/result/2026-12-15/1823d475-128b-4be4-abbe-f9bd9ca25082/bcbbf257cec4766a4f8bac36936454ad6f8d1f366e6fcfa8ed47dbf7e8f1d556.jpg)
>
> **How did you become a game designer?**
> I started by cutting out paper dolls and drawing little videogame levels for them to traverse. And then I found *ZZT*, a shareware game-making tool. And then I gave up on game making when I went to college, because it was really unclear how to do that for a living. Fortunately, I dropped out of college around the same time GameMaker was released.
>
> **What games have inspired you as a designer?**
> Role-playing games, lately. There’s a game called *Clover* that’s about being a five-year-old girl exploring her neighborhood. It has a rule: “The game starts at the same time of day as you start playing in the real world, so don’t play after bedtime.” I really admire the purity of that, the work a simple rule like that does toward establishing something about what it’s like to be a five-year-old.
>
> **What is the most exciting development in the recent industry?**
> Twine.
>
> The game industry is a sinking ship; nothing interesting is getting out of there alive. So the most interesting developments are tools that let actual people—voices that are marginalized by the industry—make games. Twine, a free tool for making hypertext games, is chief among them, because it’s about as technically complicated as writing a journal. I teach it in workshops.
>
> **On design process:**
> Polish isn’t important. Never worry about it. My games always start with a really clear idea: it’s like one of those games where you’re aiming a snipe scope, and the reticle jitters a bit because of human nerves, but instead of shooting someone you’re trying to maintain eye contact with your domme while she slaps you in the face over and over. Then, establish what the verbs are—in this case, it’s adjusting where your eyes are looking. Then come up with a story you can tell with those verbs. I take notes but I don’t write design documents, because there’s a danger in feeling like your game is complete before you start actually making it.
>
> **On prototyping:**
> I don’t see much of a distinction between a prototype and a finished game, if you’re doing it right and not wasting your time on the parts that aren’t important. For *Triad*—a puzzle game about fitting three people in a bed together—I cut out paper shapes and used them to figure out what the puzzle was going to be before I started making the digital game. The puzzle was the least important part of the game.
>
> **On a difficult design problem:**
> In *Triad*, players sometimes don’t realize that in addition to dragging the characters around with your mouse, you can also click on them to rotate them. So we decided that if you can’t figure it out on your own—which means doing it more than once, during your first attempt—then a cat tells you during an interstitial scene. Well, the cat was just sitting there (she’s part of the puzzle) and she had nothing to do.
>
> **I’m most proud of…**
> Making games about queer sex that make terrible people uncomfortable.
>
> **Advice to designers:**
> Burn your design documents, destroy the industry, lay your head and heart and hands solely at the altar of making. Make, make, make. Waste as little time as possible worrying whether it’s good enough, or whether you’re good enough. It is beautiful. You just need to make it.

---

## Designer Perspective: Rob Daviau

> [!example]+ Interview: Rob Daviau (President, IronWall Games)
> Rob Daviau is a prolific designer of board, card, and digital games. Prior to founding IronWall Games, he was a creative director and principal game designer at Hasbro Games. His credits include *Risk 2210 AD*, *Axis & Allies Pacific*, *Heroscape*, *Star Wars Epic Duels*, *The Game of Life: A Jedi’s Path*, *Battleship Card Game*, *Risk Star Wars* (both editions), *Clue DVD*, *Nemesis Factor*, and *Risk Legacy*.
>
> ![Rob Daviau](https://cdn-mineru.openxlab.org.cn/result/2026-12-15/1823d475-128b-4be4-abbe-f9bd9ca25082/8fdb024ead3899c865634d7fcc50adb8b3157580c4d2393c0cdef49ec8e0d8f9.jpg)
>
> **On getting into the game industry:**
> I played games all my life and spent a lot of time fading in and out of role-playing campaigns. After five years as an advertising copywriter, I was looking for a change. I applied as a copywriter for Parker Brothers (mostly writing rules and box bottom copy) at the exact time they were looking for a game designer with a writing background. I ended up getting the designer job, and the bulk of my work initially involved copy-heavy projects. In my interview, I named two of my favorite games from childhood. It turned out that the guy interviewing me had designed both of those games. It was luck on my part, but I advise that as a good tactic when interviewing somewhere. Just don’t make it look like you planned it.
>
> **On favorite games:**
> I go through all sorts of favorite games during the months and years, but it really depends on who I’m playing with and what experience I’m looking for. There are big differences between picking up an Xbox RPG to play solo versus playing a game with my kids versus playing a game with my hardcore gamer buddies. I just like the act of playing. I have enjoyed the recent merger of “Ameritrash” and Eurogames that have come out over the past few years. I’ve also enjoyed the recent run of deckbuilding games.
>
> **On inspiration:**
> Every game—okay most games—have something in them that is clever or new or cool. I keep a mental list of the cool mechanic, the cool piece, the new storage tray, or different artwork in the games I play. I think of it as creating a palette to paint my own pictures. I am also inspired by the narrative potential of a game, even the nondigital games that I create. I want my games to tell a story or evoke a mood or create a moment of narrative tension. Trying to do that with a deck of cards can sometimes be a tall order. I also find inspiration from other art forms—I’ve been inspired by TV shows, the rules of baseball, art exhibits, books I’ve read, etc.
>
> **On the design process:**
> I usually think of the feel first and then put in mechanics to evoke that feel. Do I want the game to be tense? Exciting? Dramatic? Full of twists and turns? Relentless? Do I want the players to be casually involved or intensely focused? From there I start creating a game that tries to fit the mood I am going for. This is probably backward from how a lot of people design games.
>
> **On prototypes:**
> I’m a nonvideo game designer, so I use prototypes all the time (even when I designed games with DVDs, I had some sort of prototype). Because my games live in the physical world and are made of plastics, paper, and (sometimes) electronics, it is necessary to get to a physical representation very early. My line of work has a lot of questions about board size and plastic design and piece storage issues that are unique to the board and card game world. When I was at Hasbro, I had access to a full model shop and engineering lab that could pretty much create anything I can dream up.
>
> **On designing *Risk Legacy*:**
> This was a crazy idea but it just stuck with me. I realized that other forms of episodic storytelling have an overall plot advancing through a season rather than a series of isolated episodes. Yet boardgames, which have all sorts of narrative between the players, constantly reset themselves to the initial state every time. I set out to design a game that allowed players to infuse the game with story, where some of the actions of one game carried on to the next.
>
> **Advice to designers:**
> It’s very easy to hide behind a gimmick—graphics, sound, a license, nice video segments—but game players are smart. They’ll figure out if it’s all smoke and mirrors with no real game. What makes your game different? If it’s just more of the same as that game or just this game mashed with that other game then it’s just a rehash. When starting a game, remember to question everything. Even if all those crazy ideas eventually are rejected or don’t pan out, at least you started someplace new. The business people in the company will always try to direct a game toward the familiar and safe. It’s your job to push back against that…because you might be the only one.

---

## Further Reading

> [!cite] Recommended Books
> - Freeman, Tzvi. *Creating a Great Design Document*, Gamasutra.com, September 12, 1997. http://www.gamasutra.com/view/feature/131632/creating_a_great_design_document.php
> - Ryan, Tim. *The Anatomy of a Design Document: Documentation Guidelines for the Game Concept and Proposal*, Gamasutra.com, October 19, 1999. http://www.gamasutra.com/view/feature/131791/the_anatomy_of_a_design_document_.php
> - Sloper, Tom. *Sample Outline for a Game Design*, Sloperama.com, August 11, 2007. http://www.sloperama.com/advice/specs.htm

---

## End Notes

[^1]: *(End note 1 missing from OCR source.)*
[^2]: *(End note 2 missing from OCR source.)*
