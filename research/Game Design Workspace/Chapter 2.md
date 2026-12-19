# Chapter 2: The Structure of Games

> [!success] Exercise 2.1: Think of a Game
> 1. Think of a game, any game. Now write down a description of the game. Be detailed. Describe it as if to someone who has never played a game like it before.
> 2. Now think of another game—a completely different type of game. The more different this game is from the first one, the better. Describe it.
> 3. Compare your descriptions. Which elements were different and which were similar? Dig deep and really think about the underlying mechanics of each game.

---

## Go Fish versus Quake

Do all games share the same exact structure? Of course not. A card game has a very different format from a board game; a 3D action game is not at all the same as a trivia game. There is something, however, that they must share because we clearly recognize them all as games. Take *Go Fish* and *Quake*. They must have some similarities because if I asked you if each was a game, you’d say, “Yes!” In other words, if these games don’t share the same structure, then what do they share that makes them games and not two different forms of entertainment?

There is no wrong answer to this exercise. The goal is simply to get you to begin thinking about the nature of games and to realize that games, no matter how dissimilar they might seem, do share some common elements. Those common elements are why we recognize certain experiences, and not others, as games, and throughout this book they will form the basis for our study of games and game design.

Before venturing to say what the similarities between them might be, it would help to look more closely at each of the two example games.

### Go Fish

This is a game for three to six players using a standard 52-card deck. The dealer deals five cards to each player. The rest of the cards are placed face down in a draw pile. The player to the dealer’s left starts.

A turn consists of asking a player for a specific rank. For example, if it’s your turn, you might say, “Chris, please give me your Jacks.” You must already hold at least one card of the requested rank, so you must hold at least one Jack to say this. If Chris has cards of the named rank (Jacks in this case), he has to give you all his cards of this rank. You then get another turn and can again ask any player for any rank that you hold.

If Chris does not have any cards of the named rank, he says, “Go fish!” You must then draw the top card from the draw pile. If the drawn card is the rank you asked for, you show it and get another turn. If the drawn card is not the rank you asked for, you keep it, but the turn now passes to the player who said, “Go fish!”

As soon as a player collects a book of four cards of the same rank, this must be shown and discarded face down. The game continues until either someone has no cards left in their hand or the draw pile runs out. The winner is the player who then has the most books.

### Quake

In single-player *Quake*,[^1] the player controls a character within a 3D environment. Your character can walk, run, jump, swim, shoot, and pick up stuff, but you have a limited amount of armor, health, and ammo.

In the game there are eight types of weapons: axe, shotgun, double-barreled shotgun, nail gun, perforator, grenade launcher, rocket launcher, and thunderbolt. Each weapon uses a specific type of ammo: Shells are for both types of shotguns, nails are for nail guns and perforators, grenades are for grenade launchers and rocket launchers, and cells are for thunderbolts. There are also power-ups within the game that will boost your power; protect you; heal you; or render you invisible, invulnerable, or able to breathe underwater.

Your enemies include rottweilers, grunts, enforcers, death knights, rotfish, zombies, scrags, ogres, spawn, fiends, vores, and shamblers. Hazards you might find in the environment are explosions, water, slime, lava, traps, and teleporters. Your main enemy, codenamed Quake, is using “slip-gates” (transporter devices) to insert death squads inside your bases to kill, steal, and kidnap. There are four episodes in the game; the first level of each episode ends in a slip-gate—these signify that you’ve entered another dimension. When you complete an entire dimension (five to eight levels), you encounter another slip-gate, which returns you to the start. The goal of *Quake* is to stay alive while you work your way through each level, killing all enemies in your way.

### Comparison

At first glance, the descriptions of these two experiences could not be more dissimilar: One is a turn-based card game; the other is a real-time 3D action shooter. One requires a piece of commercial software and a personal computer capable of running it; the other can be played with a common deck of cards. One is a copyrighted product; the other is a public domain set of rules, which can be transferred verbally from person to person, generation to generation. And yet we call them both games and agree, even if we cannot at first verbalize it, that they are similar experiences at some deep level.

![Figure 2.1 Quake and Go Fish](https://cdn-mineru.openxlab.org.cn/result/2026-12-15/92ab8bfd-939a-4add-a95c-5f62279f2d24/870ab06738dc6846d6e960268dd7eb4c9fed81aafd65dee48d0d33667711b3bf.jpg)
*Figure 2.1: Quake and Go Fish*

If we look closely, though, and try not to ignore ideas that seem self-obvious, there are enough similarities between the experience of *Quake* and the experience of *Go Fish* for us to begin to understand what underlying requirements we are looking for when we judge whether or not something is a game.

#### Players

The most obvious similarity in these two descriptions is that both describe experiences designed for **players**. This sounds like a simple distinction, but what other forms of entertainment are designed to demand active participation by their consumers? Music is one example; musicians participate in creating the experience of music, but the primary consumers are the audience, not the players. Similarly, dramatic actors participate in the experience of a play, but again, the experience is primarily created for the audience.

In single-player *Quake*, the design calls for a lone player working against the game system, while *Go Fish* requires a group of at least three players challenging each other. These are very different scenarios, but what the term “player” implies in each situation is the notion of a voluntary participant who both partakes in and consumes the entertainment. Players are active, they make decisions, they are invested, they are potential winners—they are a very distinct subset of people. To become a player, one must voluntarily accept the rules and constraints of a game. This acceptance of a game’s rules is part of what author Bernard Suits has called the **“lusory attitude”** (“lusory” derives from the Latin word for “game”).

![Figure 2.2 Players](https://cdn-mineru.openxlab.org.cn/result/2026-12-15/92ab8bfd-939a-4add-a95c-5f62279f2d24/08c5ca9a48348954e1638c3578a8db0c68bb1b9f61d2c07375ea4e31e46619e8.jpg)
*Figure 2.2: Players*

The lusory attitude of the players is the “curious state of affairs wherein one adopts rules which require one to employ worse rather than better means for reaching an end.” For example, Suits describes the game of golf: “Suppose I make it my purpose to get a small round object into a hole in the ground as efficiently as possible. Placing it in the hole with my hand would be a natural means to adopt. But surely I would not take a stick with a piece of metal on one end of it, walk three or four hundred yards away from the hole, and then attempt to propel the ball into the hole with the stick.” But, of course, players do just this when they play golf because they have accepted the rules of golf as constraints on their attempts to achieve the objective of the game.

This attitude, this voluntary acceptance of the rules of a game, is part of the psychological and emotional state of players that we need to consider as part of the playcentric process of game design.

> [!success] Exercise 2.2: Players
> Describe how players might join or start a game of *Go Fish* versus single-player *Quake*. What steps do they need to take in each case—social, procedural, or technical? There will clearly be differences in the beginning of a multiplayer card game versus a single-player digital game, but are there also similarities? If so, describe them.

#### Objectives

The next clear distinction is that both descriptions lay out specific goals for the players. In *Go Fish*, the goal is to be the player who makes the most books.

![Figure 2.3 Objectives](https://cdn-mineru.openxlab.org.cn/result/2026-12-15/92ab8bfd-939a-4add-a95c-5f62279f2d24/b60f0c8e12d0714ad51c38e0e34b14a51dd1c86e432dd501b65e1a612b8f1763.jpg)
*Figure 2.3: Objectives*

In *Quake*, it’s to stay alive and complete the level of the complex you are in.

This is very different from other experiences in which we can participate in general. When you watch a film or read a book, there is no clear-cut objective presented for you to accomplish during the experience—of course, there is one for the characters, but we’re talking about the players here. In life, we set our own objectives and work as hard as we feel necessary to achieve them. We don’t need to accomplish all of our objectives to have a successful life. In games, however, the **objective** is a key element without which the experience loses much of its structure, and our desire to work toward the objective is a measure of our involvement in the game.

> [!success] Exercise 2.3: Objectives
> List five games, and in one sentence per game, describe the objective in each game.

#### Procedures

Both descriptions also give detailed instructions on what players can do to achieve the game objectives.

For example, in *Go Fish*, some of these instructions include: “The dealer deals five cards to each player,” or “A turn consists of asking a specific player for a specific rank.” In *Quake*, the description states that “Your character can walk, run, jump, swim, shoot, and pick up stuff.” The directions also provide a set of controls for doing so. These controls are the method by which the player accesses the basic procedures of the game. If we played *Go Fish* on a computer, we’d have to create controls for dealing or asking a player for a card of a certain rank.

**Procedures**, the actions or methods of play allowed by the rules, are an important distinction of the experiences we call games. They guide player behavior, creating interactions that would probably never take place outside the authority of the game.

For example, if you wanted to create a set of four cards of like rank, you wouldn’t necessarily ask one player at a time for these cards. You might use a more efficient means, like asking all of the players at once, or simply looking through the draw deck for the cards you need. Because games, by their nature, have procedures that must be followed, you don’t take these more efficient actions. Instead, you follow the procedures, and in doing so, you confirm that these required actions are indeed an important distinction that sets games apart from other behaviors and experiences.

![Figure 2.4 Procedures](https://cdn-mineru.openxlab.org.cn/result/2026-12-15/92ab8bfd-939a-4add-a95c-5f62279f2d24/77a07c292e80f4028809bf4277cbf1633e400899688d6e2183bb6109f2c06297.jpg)
*Figure 2.4: Procedures*

#### Rules

Both descriptions spend a great deal of time explaining exactly what objects the game consists of and what the players can and cannot do. They also clarify what happens in various situations that might arise. In *Go Fish*, “The cards are placed face down in a draw pile,” or “If Chris has cards of the named rank, he must give me all his cards of this rank.” And from *Quake*, “There are eight types of weapons,” and “Shells are for both types of shotguns, nails are for nail guns and perforators, etc.”

Some of these rule statements define game objects and concepts. Objects, like the deck of cards, draw pile, and weapons, are the building blocks of each of these systems upon which the rest of the design depends. Other rules limit player behavior and prescribe reactive events. For example, if nails are for nail guns, you can’t use nails in the thunderbolt. If you have a Jack when you’re asked for one, you have to give it up; you can’t keep it, or you’re breaking the rules of the game. Who will stop you from breaking the rules? Your own sense of fair play? The other players? The underlying code of a digital game?

The concepts of both rules and procedures imply authority, and yet there is no person or body named in either description with whom to associate that authority. The authority of the rules stems from an implicit agreement by the players to submit themselves to the experience. If you don’t follow the rules, in a very real way, you are no longer playing the game.

![Figure 2.5 Rules](https://cdn-mineru.openxlab.org.cn/result/2026-12-15/92ab8bfd-939a-4add-a95c-5f62279f2d24/a443357be439465902f1e894cf296d588e5ae3a4a1985b98c3e9eee4552e1b22.jpg)
*Figure 2.5: Rules*

So our next distinctive quality of games is that they are experiences that have **rules** that define game objects, prescribe principles, and limit behavior within the game. These rules are respected because the players understand that they are a key structural element of the game, and without them, the game would not function.

> [!success] Exercise 2.4: Rules
> Can you think of a game that has no rules? If so, describe it. How about one rule? Why is this exercise difficult?

#### Resources

In the discussion of each of these games, I have mentioned certain objects that seem to hold a rather high value for the players in reaching their objectives. In *Go Fish*, the cards of each rank are valued, and in *Quake*, the weapons, their ammunition, and the power-ups mentioned in the rule set are valued. These objects, made valuable because they can help the players achieve their goal, but which are made scarce in the system by the designer, are what we call **resources**.

![Figure 2.6 Resources](https://cdn-mineru.openxlab.org.cn/result/2026-12-15/92ab8bfd-939a-4add-a95c-5f62279f2d24/4b5649d42236a1788f81c62e97631d4cb82c624178d29b940412b82ab885dbb6.jpg)
*Figure 2.6: Resources*

Finding and managing resources is a key part of many games, whether those resources are cards, weapons, time, units, turns, or terrain. In the two examples we see here, one depends on a direct exchange of resources (*Go Fish*), while the other offers resources fixed in place by the game designer (*Quake*).

Resources are, by definition, items made valuable by their scarcity and utility. In the real world, and in game worlds, resources can be used to further our aims; they can be combined to make new products or items; and they can be bought and sold in various types of markets.

#### Conflict

As noted previously, both experiences as described lay out specific objectives for their players. And, as also noted, they dictate procedures and rules that guide and limit player behavior. The problem for the players is that the procedures and rules of games tend to deter them from accomplishing goals directly; and, in the case of multiplayer games like *Go Fish*, can also make players work against each other to accomplish these goals. For example, as mentioned earlier, you cannot simply ask everyone at the table to give you the other three Jacks all at once when you’re playing *Go Fish*. You have to ask each player one at a time, risking that you might not get a card and lose your turn, while revealing to the other players that you have a card of the rank you asked for.

Similarly, in *Quake*, if you could just leave the level of the complex you’re on, that would solve the objective, but it’s not that easy. To find the exit, you’re forced to make it through a mazelike obstacle course of enemies and hazards. In both cases, the relationship between the objectives of the players and the rules and procedures limiting and guiding behavior creates another distinctive element of games: **conflict**, which the players work to resolve in their own favor.

> [!success] Exercise 2.5: Conflict
> Compare and contrast the conflict in football to the conflict in poker. Describe how each game creates conflict for the players.

![Figure 2.7 Conflict](https://cdn-mineru.openxlab.org.cn/result/2026-12-15/92ab8bfd-939a-4add-a95c-5f62279f2d24/593f7d9bb8d1be001053d23b787be555829aaf7d5cc72c8afebeddd3a10ed8fc.jpg)
*Figure 2.7: Conflict*

#### Boundaries

Another similarity between these two experiences, one that is not referred to directly in either description but is, however, implied, is that the rules and goals that are driving the players apply only within the game and not in “real life.” In the case of *Quake*, the architecture of the 3D space forms a virtual boundary. Players are precluded from moving their characters out of these boundaries by the underlying code.

In the case of *Go Fish*, the boundaries are more conceptual than physical. Players are not precisely bound in a physical sense by any of the rules, except that they need to be able to speak to one another and trade cards back and forth. They are, however, conceptually bound by the social agreement that they are playing the game and that they will not leave the game with some of the cards or add extra cards to the deck.

In his foundational book *Homo Ludens*, theorist Johan Huizinga (see Further Reading) describes the temporary world in which a game takes place as the **“magic circle,”** a temporary world where the rules of the game apply, rather than the rules of the ordinary world. He writes: “All play moves and has its beginning within a playground marked off beforehand either materially or ideally … the arena, the cardtable, the magic circle, the temple, the stage, the screen, the court of justice, etc. are all in form and function playgrounds, i.e., forbidden spots, isolated, hedged round, within which special rules obtain. All are temporary worlds within the ordinary world, dedicated to the performance of an act apart.”

![Figure 2.8 Boundaries](https://cdn-mineru.openxlab.org.cn/result/2026-12-15/92ab8bfd-939a-4add-a95c-5f62279f2d24/b2761c6a6569cccac68c349a203de3cd436aefc2b61b883a47f5710ccc269ba2.jpg)
*Figure 2.8: Boundaries*

The idea that these experiences are somehow set apart from other experiences by **boundaries** is yet another distinction we can make about the structure of games.

#### Outcome

One last similarity between both of these experiences is that for all their rules and constraints, the **outcome** of both experiences is uncertain, though there is the certainty of a measurable and unequal outcome of some kind—a winner, a loser, etc. For example, in *Go Fish*, the player who achieves the objective of making the most books by the end of the game wins. In *Quake*, a player can either win (stay alive) or lose (be killed).

The outcome of a game differs from the objective in that all players can achieve the objective, but other factors within the system can determine which of them actually win the game. For example, in *Go Fish*, a number of players can accomplish the objective of creating books, but only one player will create the most books, unless there’s a tie, and that type of special case is usually addressed in the rules of a game.

The aspect of uncertainty in outcome is an important one for the playcentric process because it is a key motivator for the players. If players can anticipate the outcome of a game, they will stop playing. You have probably been in this situation before—when one player is so far ahead that no one will be able to catch up. At this point, everyone generally agrees to end the game. In chess, a player who has calculated that she cannot win will often concede the game without playing it to the conclusion.

Unlike favorite movies or books, which can remain entertaining even if we already know the ending, games depend on uncertainty of outcome in every play for their dramatic tension. And players invest their emotions in that uncertainty, making it the job of the game designer to craft a satisfying resolution to the game, usually in the form of a measurable and unequal outcome.

![Figure 2.9 Outcome](https://cdn-mineru.openxlab.org.cn/result/2026-12-15/92ab8bfd-939a-4add-a95c-5f62279f2d24/1fbf7aaea9a32fee37baaddd2f260a90fbbca18b9e47f190a1e79cee41bfb592.jpg)
*Figure 2.9: Outcome*

#### Formal Elements

The games you described in Exercise 2.1 might also have other elements I have not mentioned here: perhaps special equipment, digital environments, complex resource structures, or character definitions. And of course *Go Fish* and *Quake* each have their own unique elements that I haven’t touched upon, such as the turn structure in *Go Fish* or the real-time element of *Quake*. But what we’re interested in right now are elements that all games share—elements that make up the essence of games.

A number of scholars from different fields have examined this same question from other perspectives. Some of the most influential have been those looking at games in terms of studying conflict, economics, behavioral psychology, sociology, and anthropology. Katie Salen and Eric Zimmerman do an excellent job of synthesizing these various points of view about the nature of games in their book *Rules of Play* (see Further Reading). But our perspective here is not strictly scholarly, and our purpose here is not to provide a definitive taxonomy. Rather, it is to provide a useful context, a set of conceptual tools, and a vocabulary for us to discuss the playcentric process of designing games.

The distinctive elements of games that are described above are important concepts for the game designer to understand because they provide structure (and form), which can help a beginning designer make choices in the design process and understand problems that arise in the playtesting process. However, as with any art form, one of the reasons to understand and master the traditional structures is so that you can experiment with alternatives. *(See sidebar on page 252 on the development of the experimental game Cloud.)* The innovation designers seek in today’s game industry might very well require going beyond these basic elements and exploring new forms of interactivity that lie at the edge of what we call “games.” Because they play an essential structural function in traditional game systems, however, I call these the **“formal elements”** of games. I will look at each of these formal elements in more detail in Chapter 3 and discuss how you can use them in various combinations to achieve your player experience goals.

---

## Engaging the Player

If the formal elements mentioned provide structure to the experience of games, then what gives these elements meaning for the players? What makes one game capture the imagination of players and another fall flat? Certainly, some players are engaged by pure abstract challenges, but for most players, there needs to be something else that draws them in and allows them to connect emotionally with the experience. Games are, after all, a form of entertainment, and good entertainment engages us and moves us both intellectually and emotionally.

This sense of engagement comes from different things for different players, and not all games require elaborate means to create it. Next I list some elements that allow a player to make an emotional connection with a game.

### Challenge

I said that games created conflict that the players had to work to resolve in their own favor. This conflict **challenges** the players, creating tension as they work to resolve problems and varying levels of achievement or frustration. Increasing the challenge as the game goes on can cause a rising sense of tension, or, if the challenge is too great, it can cause frustration. Alternatively, if the challenge level remains flat or goes down, players might feel that they have mastered the game and move on. Balancing these emotional responses to the amount of challenge in a game is a key consideration for keeping the player engaged with the game.

> [!success] Exercise 2.6: Challenge
> Name three games that you find particularly challenging and describe why.

### Play

The relationship between games and **play** is a deep and important one. To engage with a game system is to play it, but play itself is not a game. Salen and Zimmerman define play as “free movement within a more rigid structure” using the example of “free play” of a car’s steering wheel. “The ‘play’ is the amount of movement that the steering wheel can move on its own within the system, the amount the steering wheel can turn before it begins to turn the tires of the car. The play itself exists only because of the more utilitarian structures of the driving-system.” While this is a somewhat abstract definition, it is useful because it points out the way in which the more rigid systems of games can provide opportunities for players to use imagination, fantasy, inspiration, social skills, or other more free-form types of interaction to achieve objectives within the game space, to play within the game, as well as engage the challenges it offers.

![Play](https://cdn-mineru.openxlab.org.cn/result/2026-12-15/92ab8bfd-939a-4add-a95c-5f62279f2d24/fe5a71cb49dc0914d220acae06ef8427a07c37a7edb9547dec9872f6bb852d73.jpg)

Play can be serious, like the pomp and circumstance surrounding a Grand Master match in chess, or it might be charged and aggressive, like the marathon play environment of a multiplayer *Quake* tournament. It might also be an outlet for fantasy, like the rich online worlds of *World of Warcraft* and *Guild Wars 2*. Designing for the type of play that will appeal to your players, and also designing the freedom for a bit of free play within the more rigid game structures, are other key considerations for engaging players in your game.

![Figure 2.10 Chess tournament and multiplayer Quake tournament](https://cdn-mineru.openxlab.org.cn/result/2026-12-15/92ab8bfd-939a-4add-a95c-5f62279f2d24/cadff61eddd06e37ab7aa42c65424c9b96af18cdaf61a31057a59a13473bf060.jpg)
*Figure 2.10: Chess tournament and multiplayer Quake tournament*

> [!abstract]+ Sidebar: What is a Puzzle? — Scott Kim
> *by Scott Kim*
>
> Scott Kim has been a full-time puzzle designer since 1990 with his company Shufflebrain. His work includes puzzles for *Tetris*, *Bejeweled*, and *Moshi Monsters*, as well as game design for computer games *Heaven & Earth* and *Obsidian*, the brain game web site *Lumosity*, and the innovative handheld game system Sifteo Cubes. He has written a monthly puzzle column for *Discover* magazine, and has designed many games, including *Railroad Rush Hour*, for the toy company ThinkFun. He has degrees in music and computers & graphic design from Stanford University, and lectures widely on puzzle design and math education.
>
> From casual games to 3D action games, puzzles are an important part of many electronic games. Whether you are designing or producing games for mobile, web, computer, or console, you need to know how to create good puzzles. In this article, I define what a puzzle is, explain how it differs from other types of games, and offer suggestions for how to design good puzzles.
>
> ---
>
> #### What is a Puzzle?
>
> The Random House dictionary defines a puzzle as “a toy or other contrivance designed to amuse by presenting difficulties to be solved by ingenuity or patient effort.” A humorous but insightful definition is “a simple task with a bad user interface”—twisting the faces of a Rubik’s Cube is a bad user interface for the simple task of turning all the faces solid colors.
>
> My favorite definition of “puzzle” came out of a conversation with puzzle friend Stan Isaacs:
>
> 1. A puzzle is fun,
> 2. And it has a right answer.
>
> Part 1 of the definition says that puzzles are a form of play. Part 2 distinguishes puzzles from other forms of play, such as games and toys.
>
> This deceptively simple definition has some interesting consequences. For instance, here’s the first puzzle I invented. The figure below is a letter of the alphabet that has been cut out of paper and folded just once. It is not the letter L. What letter is it?
>
> ![Figure 1: What letter has been folded once to make this shape?](https://cdn-mineru.openxlab.org.cn/result/2026-12-15/92ab8bfd-939a-4add-a95c-5f62279f2d24/a612430760bab393a1bf58e6eb4cd244b7cffa3b0f82f0771c03d33b054905fe.jpg)
> *Figure 1: What letter has been folded once to make this shape?*
>
> Take a moment to solve this puzzle if you like. The answer is given at the end of this article. Now let’s see how well our definition applies.
>
> #### Is It Fun?
>
> There are several things that help make this puzzle fun.
>
> - **Novel:** Puzzles are a form of play. And play starts by suspending the rules of everyday life, giving us permission to do things that are not practical. Folded letters certainly don’t have any practical value. They take something familiar and give it a novel twist—a good way of inviting you to be playful.
> - **Not too easy, not too hard:** Puzzles that are too easy are disappointing; puzzles that are too hard are discouraging. You know there are only 26 letters in the alphabet, so it seems that this puzzle can’t be too difficult. In fact this puzzle is hard enough that many people never get the answer. Nonetheless, the perceived lack of difficulty helps keep you interested.
> - **Tricky:** To solve this puzzle, you must change how you interpret the picture. Personally, I enjoy puzzles that involve such perceptual shifts.
>
> But, like beauty, fun is in the eye of the beholder. What may be fun for one person may be torture for another. For instance, some people prefer word puzzles and won’t touch visual or logical puzzles. Puzzles that are too easy for one person may be too hard for another. Chess puzzles are fun only if you know how to play chess.
>
> Consequently, my first job as a puzzle designer is to tailor puzzles to the interests and abilities of my audience. For instance, my monthly puzzles for *Discover* magazine all revolve around science and math themes. To reach both scientific lay people and experts, I break each puzzle into several questions, ranging from very easy to very hard. Finally, I include three puzzles in each column—usually a word puzzle, a visual puzzle, and a mathematical puzzle—to reach readers who prefer various types of puzzles.
>
> Another consequence of the subjective nature of fun is that what may seem like an everyday problem to you may seem like a delightful puzzle to someone else. Is washing the dishes a chore or a game? That depends on whom you ask. It tickles me to think that for every problem in the world, no matter how tedious, there is someone who would leap at the chance to figure it out.
>
> If fun is a state of mind, then you can make your life more enjoyable by finding ways to turn work into play. When I was in school, I used to hate to take notes. Then I learned about mind-mapping, a technique of capturing ideas in diagrams and cartoons, instead of transcribing every word the teacher says. Not only were my notes more useful, taking notes became an enjoyable game of translating words into pictures.
>
> On the flip side, even the best game can be ruined if the players do not play it with a spirit of fun. Game designer and philosopher Bernie DeKoven recommends in his book *The Well-Played Game* that players be willing to alter the rules to keep the game fun for everyone. For instance, an expert chess player playing with a beginner can level the playing field by starting with fewer pieces or letting the other player take back moves.
>
> #### Does It Have a Right Answer?
>
> So does my letter puzzle have a right answer? It does in the sense that when shown the answer, most people will agree that this is the best answer. But there are several loopholes.
>
> First, exactly what shape constitutes a letter is a subjective matter. For instance, in a squarish typeface, the following shapes could be interpreted as a lowercase R or a capital J:
>
> ![Figure 2: These shapes could be the letters R and J](https://cdn-mineru.openxlab.org.cn/result/2026-12-15/92ab8bfd-939a-4add-a95c-5f62279f2d24/02e7595e922bc096e79e0527bca4873a9f17750a75454cb3b9461d3123bb1f61.jpg)
> *Figure 2: These shapes could be the letters R and J*
>
> I could plug this leak in my puzzle by showing the particular alphabet of letters I have in mind:
>
> **`ABCDEFGHIJKLM`**
> **`NOPQRSTUVWXYZ`**
> *Figure 3: The answer comes from this typeface*
>
> Another subtlety is that my definition doesn’t insist that there be only one right answer. If you interpret the diagram differently, there are many other possible answers. For instance, the following shapes, which could be interpreted as the letters J and G, can all be unfolded from Figure 1, if we interpret the edges a bit differently:
>
> ![Figure 4: Other ways to unfold Figure 1](https://cdn-mineru.openxlab.org.cn/result/2026-12-15/92ab8bfd-939a-4add-a95c-5f62279f2d24/653b5e2707e5e01a8b14559bd69b04f9e2dd607d9bccc06730a58a75ab39a26c.jpg)
> *Figure 4: Other ways to unfold Figure 1*
>
> #### Puzzles vs. Games
>
> The purpose of “has a right answer” is to distinguish puzzles from games and other play activities. Some game designers categorize puzzles as a subspecies of games. I prefer a finer-grained definition from Chris Crawford, veteran game designer and author of *Chris Crawford on Game Design*.
>
> Chris distinguishes four types of play activities, ranging from most interactive to least:
>
> - **Games** are rule-based systems in which the goal is for one player to win. They involve “opposing players who acknowledge and respond to one another’s actions. The difference between games and puzzles has little to do with mechanics; we can easily turn many puzzles and athletic challenges into games and vice versa.”
> - **Puzzles** are rule-based systems, like games, but the goal is to find a solution, not to beat an opponent. Unlike games, puzzles have little replay value.
> - **Toys** are manipulable, like puzzles, but there is no fixed goal.
> - **Stories** involve fantasy play, like toys, but cannot be changed or manipulated by the player.
>
> ![Figure 5: Four types of play, each built on the previous](https://cdn-mineru.openxlab.org.cn/result/2026-12-15/92ab8bfd-939a-4add-a95c-5f62279f2d24/77ec924b68acad6ac18631cdf747f274c95f722155d530e677012f89f9cc0ddd.jpg)
> *Figure 5: Four types of play, each built on the previous*
>
> For instance:
>
> - *SimCity* (PC) is a toy, which players make more puzzle-like by setting their own goals.
> - *Half-Life 2* (console/PC) is a first-person shooter, which includes some puzzles.
> - *Portal* (console/PC) is a puzzle game built on a first-person shooter engine, with a strongly integrated story, and innovative cooperative puzzles.
> - The *Professor Layton* (handheld) series is a nicely told adventure game that wraps a medley of diverse puzzles in a loose story.
> - *Cut the Rope* (mobile) is a series of puzzles with a compelling character, which requires both logical problem solving and precise timing.
> - *Boggle™* (physical/mobile) is a multiplayer game in which players race to find the most solutions to a randomly generated puzzle.
>
> This hierarchy leads me to a useful rule of thumb for puzzle designers: **To design a good puzzle, first build a good toy.** The player should have fun just manipulating the puzzle, even before reaching a solution. For instance, players can enjoy rotating and manipulating blocks in the action puzzle game *Tetris* even if they don’t understand the goal.
>
> The card game *Solitaire* is an interesting borderline case between game and puzzle. We normally call *Solitaire* a single-player game, but in fact it is a kind of puzzle, since any given deck has a definite solution (or sometimes no solution). Shuffling the cards is a way to randomly generate a new puzzle.
>
> Other types of puzzles that walk the line on the issue of right answers include trivia questions (which require knowledge of the world), dexterity puzzles (which could be classified with sports), puzzles involving chance (in which the players do not completely control their own fate), and poll-based questions (in which the rightness of the answer depends on what everyone else answers).
>
> #### Designing Puzzles
>
> Here are some tips for designing good puzzles.
>
> First, there are two aspects of puzzle design. **Level design**, as it applies to puzzles, is crafting a particular puzzle configuration within a fixed set of rules. For instance, composing a crossword puzzle is a form of level design. The level designer’s challenge is to craft a puzzle with a distinct sense of drama and coherence, tailored to a particular difficulty level.
>
> The other type of puzzle design is **rule design**: inventing the overall rules, goal, and format of a puzzle. For instance, Ernö Rubik was a rule designer when he invented Rubik’s Cube. Generally speaking, rule design is harder than level design. Note that some rule sets, like that of *Sudoku*, yield thousands of puzzles, while other rule sets yield only one puzzle.
>
> Second, puzzle design has the same goal as game design in general: to keep the player in a pleasurably challenging state of flow. That means capturing the player’s interest with an attractive goal, teaching the player the rules in a seamless interesting way, giving feedback during gameplay that keeps the player engaged, and rewarding the player appropriately at the end.
>
> Finally, be creative. Don’t limit yourself to imitating the puzzles you have seen. There is an infinite supply of puzzles waiting to be invented. Puzzles can be as varied and expressive as songs, movies, or stories. For inspiration, look beyond other computer games to puzzle books, mystery stories, physical puzzles, science, mathematics, and anything else that captures your imagination.
>
> #### Exercise: Invent a Puzzle
>
> Your challenge is to invent a computer-based puzzle inspired by a headline from today’s newspaper. After you have invented the rules, craft at least two levels for your game: one easy and one hard. Remember that you are designing a puzzle, not an action game, so the puzzle must have a precisely defined solution, preferably unique.
>
> Make a paper prototype of your puzzle and test it on other people. Be sure to explain what the goal of the puzzle is, what the rules are, and how the player controls the action. What do your testers enjoy? Where do they get stuck or confused? How can you change the puzzle or the rules to make the game better?
>
> #### Answer to the Letter Puzzle
>
> Just to make things more exciting, the answer to the quiz above is the only letter in the alphabet that does not appear in this sentence.

### Premise

A basic way that games create engagement is with their overarching **premise**, which gives context to the formal elements. For example, the premise in *Monopoly* is that the players are landlords, buying, selling, and developing valuable pieces of real estate in an effort to become the richest player in the game. This premise was quite appealing to down-and-out players during the Great Depression when the game was invented. It remains a favorite to this day, and one reason for that continued appeal is its premise—players enjoy the fantasy of being powerful, land-grabbing landlords with plenty of money to wheel and deal.

Many digital games have even richer premises. Our earlier example of *Quake*, for instance, places the gameplay in an immersive environment, filled with violent, militaristic imagery. The premise of *World of Warcraft* is that players are characters in a rich fantasy world filled with archetypal quests and adventures. The base-level effect of the premise is to make it easier for players to contextualize their choices, but it’s also a powerful tool for involving players emotionally in the interaction of the formal elements.

![Figure 2.11 Monopoly](https://cdn-mineru.openxlab.org.cn/result/2026-12-15/92ab8bfd-939a-4add-a95c-5f62279f2d24/738b9624e4703d0493eb41761422a329546302c0b28cbde5c94954984202a546.jpg)
*Figure 2.11: Monopoly*

> [!success] Exercise 2.7: Premise
> What are the premises for the games *Risk*, *Clue*, *Pit*, and *Guitar Hero*? If you don’t know these games, pick games that you are more familiar with.

### Character

With the advent of role-playing and digital games, designers began to utilize another potential tool for engagement, and that is the notion of **character**. In traditional storytelling, characters are the agents through which dramatic stories are told, and they can function this way in games as well, providing a way for us to empathize with the situation and live vicariously through their efforts. But characters in games can also be vessels for our own participation, entry points for us to experience situations and conflicts through the guise of a mask we create and direct. Character is a rich area for dramatic engagement in games, and many games, especially digital games, have explored this area of potential.

![Figure 2.12 The Evolution of Mario](https://cdn-mineru.openxlab.org.cn/result/2026-12-15/92ab8bfd-939a-4add-a95c-5f62279f2d24/39e3722b35797da364632703b03b2cfa13ecb615b37c3cef7c345e9e68740346.jpg)
*Figure 2.12: The Evolution of Mario*

### Story

Lastly, some games engage players emotionally by using the power of **story** within or surrounding their formal elements. Story differs from premise in its narrative qualities. A premise need not go anywhere from where it begins, while stories unfold with the game. How story can be integrated into gameplay is an ongoing and fairly contentious debate. How much story is too much? How little is too little? Should gameplay change the story? Should story dictate the gameplay? There is no one answer to these questions, but it’s clear from the interest of both players and designers that story integrated with play can create powerful emotional results.

![Figure 2.13 Final Fantasy VIII (a)](https://cdn-mineru.openxlab.org.cn/result/2026-12-15/92ab8bfd-939a-4add-a95c-5f62279f2d24/e5cb711abb9eac55c8b464a2622c13d088ab0d301b1d7da864f75eb6e15c30f5.jpg)
![Figure 2.13 Final Fantasy VIII (b)](https://cdn-mineru.openxlab.org.cn/result/2026-12-15/92ab8bfd-939a-4add-a95c-5f62279f2d24/714c35ddddeab5380bf99469f5e1eb90c66b11039e89af3a44368d4e091b9bfa.jpg)
*Figure 2.13: Final Fantasy VIII*

> [!success] Exercise 2.8: Story
> Have any stories within a game ever gripped you, moved you emotionally, or sparked your imagination? If so, why? If not, why not?

### Dramatic Elements

The games you picked in Exercise 2.1 on page 31 almost certainly have one or more of the elements described previously as a part of their design. I call these the **“dramatic elements”** of games because they engage the players emotionally by creating a dramatic context for the formal elements. In Chapter 4 on page 97, I’ll look at each of these more closely and discuss how you can use dramatic elements to create rich experiences for your players.

![Dramatic Elements](https://cdn-mineru.openxlab.org.cn/result/2026-12-15/92ab8bfd-939a-4add-a95c-5f62279f2d24/4006dda867b8499262835af6c6b843d55626f2761d9d8e22bc05efcd1560fe31.jpg)

---

## The Sum of the Parts

One thing that might not be immediately apparent from your game descriptions or from our examples of *Go Fish* and single-player *Quake* is the depth to which each of the elements I’ve discussed relies on the others. This is because games are **systems**, and systems, by definition, are groups of interrelated elements that work together to form a complex whole.

An important idea to consider when thinking about games as systems is the old saying that the whole is greater than the sum of its parts. What is meant by this is that a system, because of the interrelationship of its elements, takes on new dimensions when it is set in motion. As an example, think of a system you are familiar with, such as the engine in your car. You can examine and understand the physical makeup of each element in the engine. You can understand their functions and even predict how they will respond in interaction with other elements. But unless you set the system in motion, you cannot observe certain important qualities of the engine as a whole—namely, its primary function of producing motive power. When the system is started, however, these qualities emerge as a consequence of the interaction of all the elements.

Game systems are much the same. All of the elements I have laid out previously form a potential that remains nascent until the game is played. What emerges in play is something that cannot be predicted from examining each of the elements separately. The game designer needs to be able to look at a game system not only as separate elements but also as a whole in play. Chapter 5 will look at games as dynamic systems and describe a number of key concepts for working with the system elements in your own games.

---

## Defining Games

Now that we’ve thought about some of the various aspects of games, it seems a good time to try to pull it all together and answer the question I posed at the beginning of this chapter: What is a game? What makes *Go Fish*, or *Quake*, or any other game that you can play a game and not some other type of experience?

I have said that games are given structure by their formal elements, that they also have dramatic elements that make them emotionally engaging experiences. I have also said that games are dynamic systems and that their elements work together to produce a complex whole. I can expand my definition by pulling out some of the most important elements from the earlier discussion.

When I talked about boundaries, I mentioned the physical and the conceptual because this is what most games deal with in their rules. What I did not mention is the emotional boundary between the rest of life and a game. When you play a game, you set the rules of life aside and take up the rules of the game instead. Conversely, when you finish playing a game, you set aside the incidents and outcome of that game and return to the trappings of the outside world. Within the game, you might have slaughtered your best friend, or she might have slaughtered you. But that was within the game. Outside the game, these actions have no real consequences. What I am emphasizing here is the fact that game systems are separate from the rest of the world; they are closed.

I said that games are formal systems—that they are defined as games, and not some other type of interaction, by their formal elements. Also, I know that it is key to my definition of games to show that these elements are interrelated, so I should include the concept that a game is a system. So the first statement I can make confidently about games is that they are **closed, formal systems**.

I have talked at length about the fact that games are for players, that the entire purpose of games is to engage players. Without players, games have no reason to exist. How do games engage players? By involving them in a conflict that is structured by their formal and dramatic elements. Games challenge players to accomplish their objectives while following rules and procedures that make it difficult to do so. In single-player games, this challenge can come from the system itself, while in multiplayer games it can come from the system, from other players, or from both. So the second statement I can add to my definition of games is that they **engage players in structured conflicts**.

Lastly, games **resolve their uncertainty in unequal outcomes**. A fundamental part of gameplay is that it is uncertain. However, it promises to end that uncertainty, by producing a winner or winners. Games are not experiences designed to prove we are all equal.

In fairness to the great breadth of game systems, some games are not exacting in their sense of closure or in the measure of their outcome. However, even if you are playing a game like *World of Warcraft* that goes on and on *ad infinitum*, or a game like *The Sims*, which has no specified objective, these games find ways to provide both moments of resolution and measurable achievement to their players.

> [!info] Working Definition of a Game
> Drawing these concepts together, I can come to this working conclusion about the nature of games. A game is:
>
> - A closed, formal system, that
> - Engages players in structured conflict, and
> - Resolves its uncertainty in an unequal outcome.

---

## Beyond Definitions

Now that I have created a definition, the first thing I want to do is look beyond it. There is a realm of possibilities for game designers that exists on the edges of what we consider to be games. I have already mentioned online worlds such as *World of Warcraft* and simulations such as *The Sims*, but there are also emerging genres of play that move games beyond entertainment into the areas of education, training, political action, health and wellness, art, architecture, and other important areas of society.

For example, there is a very large community of design around **“serious games”** or games for learning. These games are being designed to engage students playfully around educational concepts. Some have called this **“gamification”** and have extended the idea to include just about any aspect of life that we usually need motivation to engage with. For example, a gamification project might give you a badge for completing a history project, or running five miles. As a game designer, I’m not fond of the term gamification because it insinuates that layering game features over any system will make it fun. Players realize immediately that this isn’t true. While they might be motivated for a while by shiny prizes, real engagement requires a much stronger lure. That means a deeper, more interesting system design must be developed.

The impulse behind the idea, however, which is to make playful experiences that engage us with important ideas, is a good one. And there are examples of excellent designs that use playful activities and games to create learning moments. Examples such as *Darfur is Dying*, a game about the genocide in Darfur, or *September 12th*, a simulation about the futility of direct militaristic response to terrorism, take on serious themes and use some of the formal and dramatic elements of games to engage players with those themes. More recently, we have seen the power of games like *That Dragon, Cancer*, about a family facing cancer in their infant son. The Games for Change Festival has developed a large community around this growing trend in game design and highlights many good examples on its website at `www.gamesforchange.org`.

In addition to serious and learning games, there is also a growing community around experimental and art games. These games, as you might expect from experimental projects, wildly differ from one another. For example, there is the beautiful and contemplative *Dear Esther*, in which the player explores a mysterious narrative woven into the landscape of a remote island. Or, there is the collective cinematic experience of *Renga*, a game where a theatrical audience of one hundred players armed with laser pointers must collaborate to marshal their resources and bring their space ship home. There are art games like my own *The Night Journey*, a collaboration with media artist Bill Viola, which explores the spiritual journey in a surreal game space. And there are installation pieces like *Interference* by Eric Zimmerman and Nathalie Pozzi, a physical game commissioned for museum exhibition by la Gaîté Lyrique, Paris. Richard Lemarchand gives more examples of experimental games in his sidebar on page 194.

![Figure 2.14 Interference](https://cdn-mineru.openxlab.org.cn/result/2026-12-15/92ab8bfd-939a-4add-a95c-5f62279f2d24/0733c0cec256dc253d6aa57e5367cdca01bd3bc959406d285b65b3c158f5d58a.jpg)
![Figure 2.14 The Night Journey](https://cdn-mineru.openxlab.org.cn/result/2026-12-15/92ab8bfd-939a-4add-a95c-5f62279f2d24/1eb1c88017b1b2da1ebc7bf98b424f77999eaab03e35eafde7999211556a2334.jpg)
*Figure 2.14: Interference and The Night Journey (Interference image © Maxime Dufour Photographies. The Night Journey image © Bill Viola Studios and The Game Innovation Lab.)*

The range of experimental and art game pieces is expanding rapidly, as is the number of venues where such games can be played. The IndieCade Festival of Games and the Independent Games Festival at the Game Developers Conference are two such venues for experimental and art games. These are both open to student participants as well as professionals and are a wonderful way to gain exposure and experience. Festival director Sam Roberts goes into more detail on the opportunities for independent designers available at festivals such as IndieCade in his sidebar on page 437.

Some people would not call these examples games, but as the commercial market for games diversifies, I believe that it is communities of innovation such as these that will drive new ideas and point new ways to new forms of play and interactivity.

> [!success] Exercise 2.9: Applying What You Have Learned
> For this exercise, you will need a piece of paper, two pens, and two players. First, take a moment to play this simple game:
>
> 1. Draw three dots randomly on the paper. Choose a player to go first.
> 2. The first player draws a line from one dot to another dot.
> 3. Then that player draws a new dot anywhere on that line.
> 4. The second player also draws a line and a dot:
>    - The new line must go from one dot to another, but no dot can have more than three lines coming out of it.
>    - Also, the new line cannot cross any other line.
>    - The new dot must be placed on the new line.
>    - A line can go from a dot back to the same dot as long as it doesn’t break the “no more than three lines” rule.
> 5. The players take turns until one player cannot make a move. The last player to move is the winner.
>
> **Identify the formal elements of this game:**
> - **Players:** How many? Any requirements? Special knowledge, roles, etc.?
> - **Objective:** What is the objective of the game?
> - **Procedures:** What are the required actions for play?
> - **Rules:** Any limits on player actions? Rules regarding behavior? What are they?
> - **Conflict:** What causes conflict in this game?
> - **Boundaries:** What are the boundaries of the game? Are they physical? Conceptual?
> - **Outcome:** What are the potential outcomes of the game?
>
> **Does the game have dramatic elements? Identify them:**
> - **Challenge:** What creates challenge in the game?
> - **Play:** Is there a sense of play within the rules of the game?
> - **Premise/Character/Story:** Are these present?
>
> What types of dramatic elements do you think might add to the game experience?

---

## Conclusion

Notice that although I have arrived at a working definition, I have come to no grand conclusion on the absolute nature of games. In fact, I have said that it is clear that the next generation of game designers is already looking beyond the traditional definition of games and exploring new territories. The areas of structure I have mapped out are important to the process of design, and as such they need to be clear. The areas left in shadow are just as interesting, and I encourage you to think about aspects of games that interest and inspire you.

My goal in this taxonomy exercise is to provide a starting point. It is not meant to constrict you as a designer. Having said that, terminology is key. The lack of a single vocabulary is one of the largest problems facing the game industry today. The terms I have suggested here are just that—suggestions. I use them consistently throughout this book so that I can have a common language with you with which to discuss the design process and to help you evaluate and critique your designs.

After you have gained experience with this process, it is up to you as a designer to move beyond any limitations you find with it. Consider everything you read here a starting point from which you can jump off—a launch pad for your expedition into the world of designing games that will hopefully push the envelope and transport players to places they didn’t imagine possible.

---

## Designer Perspective: Jane McGonigal

> [!example]+ Interview: Jane McGonigal (Inventor, SuperBetter)
> Jane McGonigal, PhD, is a game designer and bestselling author of *Reality Is Broken: Why Games Make Us Better and How They Can Change the World*. Her games include *Cruel 2 B Kind* (2006), *World Without Oil* (2007), *The Lost Ring* for the 2008 Olympic Games (2008), *SuperStruct* for the Institute for the Future (2008), *CryptoZoo* for the American Heart Association (2009), *EVOKE* for the World Bank (2010), *Find the Future* for the New York Public Library (2011), and *SuperBetter* (2012).
>
> ![Jane McGonigal at Find the Future for the New York Public Library](https://cdn-mineru.openxlab.org.cn/result/2026-12-15/92ab8bfd-939a-4add-a95c-5f62279f2d24/07813101b105e0067745cc791cae4ae03ec59401b406750742f6779ddf4a82a2.jpg)
> *Jane McGonigal at Find the Future for the New York Public Library*
>
> **How did you become a game designer?**
> I was in graduate school studying theater when location-based gaming started to become a thing; it was 2001. I thought my stage management experience in off-Broadway theater would be useful for games being played in real spaces, so I got myself hired as a writer and mission designer by the first location-based gaming company in the United States, the Go Game.
>
> **On games that have inspired her:**
> I was inspired to start working in reality-based games by the 2001 alternate reality game *The Beast*, created by Microsoft Game Studio for Steven Spielberg’s movie, *Artificial Intelligence*. It was the first 100% co-operative, collective intelligence-based game. The project lead, Elan Lee, said he wanted to turn all the players into the world’s first true artificial intelligence, a hive mind made up of tens of thousands of gamers working together. Pretty much every game I’ve created since then has tried to build on this idea.
>
> **On exciting developments in the industry:**
> I’m thrilled by all innovations that link games and physical activity. As an industry, I think we need to be a part of helping people lead happier, healthier lives. For most gamers, that means trying to get an hour of physical activity every day—and if we can use physical interfaces to do that, we’re playing a positive role in society. GPS, motion detection, sensors that we wear like the Nike Fuelband. These are all amazing ways to create games that help us feel good about gaming. I’m less thrilled by the development of 3D virtual reality headsets, because that seems like a step backwards to me. Give me more physical input, and less escaping reality.
>
> **On design process:**
> To be honest, most of my game design begins with me taking long walks or running with my husband. I spend the whole run or walk talking out loud about different game ideas, and he helps me figure out which ones are worth testing. I’ve been designing this way for a decade. I think it’s important to talk out loud with someone who can make your ideas better before you get started on a prototype. For me it’s particularly important because I’m often trying to make a game that does something no game has tried to do before—a game that when you win, you’ve written a book that can be printed on demand and added to a real physical library collection. A game that helps you get funding for a social enterprise that you hadn’t even imagined before you started playing. A game that teaches you a “lost” Olympic Sport so you can go to Beijing and win a gold medal even though you don’t think of yourself as an athlete. When you have ideas that crazy, I guess it’s good to talk them through with someone you trust before you go too far down the road of design!
>
> **On prototyping:**
> I use prototypes, but they’re often more thought experiments than anything else. I don’t usually prototype with software. I will say to someone, “Do you think you could do this?” “Would it be fun to try this?” “If your goal were X, what strategy would you adopt?” In fact, this is my new favorite design strategy, very early stage. I call it the Twitter virtual playtest. I tweet a goal and rule set that I am considering, and I ask my followers, “What strategy would you adopt?” and “How confident do you feel you could achieve this?” I did this recently with a game I’m designing for an outdoor freshman convocation at a university. Four thousand incoming students, and I’m going to have them make paper planes and we’re going to fly them at the same time. I’m working on the game part now—how do I make it more of a challenge, something that will require creativity and teamwork to get all 4000 planes in the air at the same time?
>
> **On a difficult design problem:**
> For the 2008 Olympic Games, I had the opportunity to invent a sport that we would train players to become great at in the six months leading up to the games. We would hold gold-medal finals during the final day of the Olympic Games. (We actually did this, by the way! We ran them on the Great Wall of China; it was amazing.) I knew I wanted to invent a new kind of team sport that didn’t require athleticism so much as teamwork and dedication. I was inspired by ancient Greece and their love of labyrinths, so I was playing with different ideas. I worked out an idea I was really excited about: a blindfolded runner trying to escape from the center of a labyrinth. But how could people all over the world make a labyrinth from scratch? I wanted it to be like basketball or Frisbee or soccer: you show up on a court or field and you can play without special equipment. But I couldn’t figure it out. Could they lay out string? If so, what would keep the string in place? I was thinking about this while I was doing yoga. I always work on game design problems when I’m exercising. I was doing a pose called “triangle pose,” with my feet planted on the ground and my body turned sideways. And suddenly I saw in my mind: Players could stand on the string. And then I realized: Players could BE the walls of the labyrinth. They could come together and physically form the walls. If I hadn’t been doing yoga, I’m not sure I would have thought of this. That idea led to the best idea, which is that players hum to help the blindfolded runner navigate his or her way out. The runner must run with his or her arms folded across the chest to avoid feeling the way out—they have to trust their teammates to show them the way with their voices. All of this is to say that I use physical activity a lot in my creative process. I think better while moving.
>
> **What are you most proud of in your career?**
> I think I have successfully demonstrated something new with each game, something new about what games or gamers are capable of. Gamers can solve real-world problems or change their own lives just by playing. My most recent project, *SuperBetter*, has probably been the most personally satisfying. I invented it to help me heal from a traumatic brain injury. Now, a quarter of a million people have played it to achieve goals like losing weight or recovering from surgery to battling diagnoses of diabetes, asthma, ALS, and cancer. The University of Pennsylvania ran an independent, controlled, randomized trial of the game for depression. The results, with 250 participants, showed that the game helped players eliminate six symptoms of depression from their lives in six weeks of gameplay. I get letters every day from players who say they have really improved their own lives with this game. I love that game designers have the power to change or even save lives!
>
> **Advice to designers:**
> Seek to have a real-life or real-world positive impact with every game you make. You can strengthen relationships by designing multiplayer games, especially if they have co-op. You can improve players’ physical health by having physical activity as a part of the gameplay. You can improve cognitive function with action games or puzzle games. You can teach empathy with different kinds of people through just about any kind of adventure game. You can simply focus on a single positive emotion, like curiosity or surprise, and try to give players as much of that emotion as possible. In my dream world, every game designer can speak intelligently and passionately about the real impacts their games have on players.

---

## Designer Perspective: Randy Smith

> [!example]+ Interview: Randy Smith (Creative Director, Tiger Style)
> Randy Smith is a game designer whose credits include *Thief: The Dark Project* (1998), *Thief II: The Metal Age* (2000), and *Thief: Deadly Shadows* (2004). In 2009, Smith started Tiger Style and released the award-winning *Spider: The Secret of Bryce Manor* for the iPhone, followed by *Waking Mars* (2012) and *Spider: Rite of the Shrouded Moon* (2015).
>
> ![Randy Smith](https://cdn-mineru.openxlab.org.cn/result/2026-12-15/92ab8bfd-939a-4add-a95c-5f62279f2d24/1b97f6dc57949c0aa3e5e131902124300507761b5ac8511da71fbbf38ed1be38.jpg)
>
> **How did you become a game designer?**
> When I attended college in 1992, gaming degrees weren’t offered. I majored in computer science with minors in philosophy and media arts, which turned out to be a great substitute, even by today’s standards. I had a normal computer-y job the summer after college, and in my spare time I compiled a list of every video game company that might be hiring, sorted by my interest in working for them. The very top of the list was Looking Glass Studios, whose work I deeply respected based on *System Shock*, a seminal immersive sim, which to this day is one of my all-time favorite games. Looking Glass’s website at the time was an incredibly evocative teaser, all tone and mood with no details, for a game known only as *The Dark Project*. I wanted to work on it more than anything, so I looked up the information for project director, Greg LoPiccolo, and cold called the phone sitting on his desk. I would not recommend this approach today, but Greg didn’t hang up on me, and he entertained my request to drive myself down to Cambridge, Massachusetts, for an interview. After a couple of interviews and some homework assignments to prove my potential, I was hired on as a hybrid designer/programmer on the game that would become *Thief*. Eventually the senior staff pushed me into a pure design role, due to more confidence in those skills than my iffy programming abilities.
>
> **On games that have inspired him:**
> The *Ultima* games, especially IV and V, for crafting enormous, believable worlds and enabling a personal and spiritual journey through them, thereby demonstrating that games can have resonance and substance. *System Shock*, for presenting a seamlessly immersive experience and going far beyond even most modern games in giving ownership of it back to the player. *Rogue* and its descendants, especially *ADOM*, for using procedural generation to make game systems the foundation of the player experience, not designer-authored content. And *Zelda*, for showing how much powerful player control you can cram in without complicating the interface or making the gameplay fussy.
>
> **What is the most exciting development in the recent game industry?**
> The democratization of game development. Even five years ago, it felt like the major studios had a chokehold on the games industry and were forcing their risk-averse, hits-driven agenda. It was a sad period of cultural homogeny and regurgitated formulas. A number of recent developments including more powerful authoring tools, digital distribution, and platforms that enable self-publishing have turned things around and made it very possible for small studios and risky ideas to survive and even excel. All of this has contributed to the fantastic rise of indie games and their active audience. Today indies in gaming play a role similar to what we see in film and music: a viable and self-sustaining alternative to the offerings of the mainstream. This is huge and has contributed profoundly to the evolution of gaming, essentially freeing us from where we were stuck less than a decade ago.
>
> **On his design process:**
> I use a multilateral process where ideas can come from any direction and gradually inform an amorphous vision until it coheres. The top-down direction can include plot structure, product vision, central game mechanics, and the major themes of the work, both interactive and fictional ones. So, for example, *Waking Mars* is all about “ecosystems” and their role in our lives, so the majority of the gameplay, environments, story beats, and dialog were crafted with that in mind. *Spider* deals with relatable domestic dramas and spaces that are overlaid with a larger mystery, all seen through the unsympathetic eyes of a spider who leaves the place covered in cobwebs, so each level’s design plays a role in presenting those ideas. The bottom-up direction is isolated moments that might have a place in the work, including specific locations, interactions, story beats, and scenes. One of the early images from *Spider* was a heart-shaped locket thrown down a well: an emotionally moving set piece very appropriate to the project’s goals, so much so that I knew I had to figure out how it fit into the higher-level story. For *Waking Mars*, I really liked the idea that dead life forms would decay and leave something useful behind, since that’s representative of what makes real ecosystems fascinating, but we had to figure out what that object would be and how it connected to the rest of the gameplay. I feel there are numerous “lateral” directions, too, ideas that come seemingly at random from a stray comment, the right kind of brainstorm meeting, being inspired by happenstance, or research. *Waking Mars* required months of research into how planets form, the history of Mars, and the evolution of life on Earth, and much of that was passed into the project as realistic details or top-down constraints.
>
> Generally I try to assemble ideas from all directions, far more than can possibly fit into one project, then treat it as a constraints problem where multiple solutions exist but the ideal solution assembles as many of the best ideas as possible in a harmonious way that nails the project goals and ideally isn’t too difficult to implement. The top-down direction of the game solidifies out of this approach; at first it might be any of a few possibilities, and then the stars start to fall into alignment and either you realize which vision will return the best results or it sort of imposes itself on you as something you had been unknowingly working toward all along.
>
> **What are you most proud of in your career?**
> I founded Tiger Style with a couple things in mind. One, I wanted to show that the casual audience is ready for sophisticated interactive concepts. Just because they don’t devote dozens of hours per week gaming and don’t want to read enormous stat sheets doesn’t mean they won’t understand *Spider*’s environmental storytelling or be able to manage *Waking Mars*’s emergent interactions. Two, and more importantly, I wanted to create engaging action games that don’t rely on violence. The “action drawing” of *Spider* and the “ecosystem gameplay” of *Waking Mars* were inventions of the Tiger Style teams, and both are completely nonviolent. It’s not that we are against violence per se; our issue is that it’s been unfathomably overdone and is typically handled in a way that makes our art form appear emotionally stunted. I’m proud that our studio has joined others that eschew convention and push themselves into uncharted design frontiers, something I believe is necessary for the continued evolution of the interactive medium.
>
> **On advice to designers:**
> Don’t do what everyone else is doing. Don’t accidentally make a career out of being a fan, paying homage to your favorite games. Don’t implement combat, racing, and platforming gameplay just because that’s what’s already been done, solved, and expected by the audience. Really think about your subject matter and how your game can convey it. Treat the interactive medium like an art form. Notice dogmas and challenge them. Games don’t have to be fun, fair, balanced, clear, and certainly not “addictive.” Games can have meaning and resonance like any other art form, and we are just starting to explore all the ways that’s possible. The day will come when everyone will have forgotten about the *Black Ops* clones, but the games pushing the medium boundaries will be remembered as classics. Strive to design one of those!

---

## Further Reading

> [!cite] Recommended Books
> - DeKoven, Bernie. *The Well-Played Game: A Playful Path to Wholeness*. Lincoln: Writers Club Press, 2002.
> - Huizinga, Johan. *Homo Ludens: A Study of the Play Element in Culture*. Boston: The Beacon Press, 1955.
> - Salen, Katie, and Eric Zimmerman. *Rules of Play: Game Design Fundamentals*. Cambridge: The MIT Press, 2004.
> - Suits, Bernard. *The Grasshopper: Games, Life and Utopia*. Boston: Godine, 1990.
> - Sutton-Smith, Brian. *The Ambiguity of Play*. Cambridge: Harvard University Press, 1997.

---

## End Notes

[^1]: It can be argued that single- and multiplayer *Quake* are completely different games, or at least they provide very different player experiences. For the sake of this discussion, I have chosen to look at the single-player version to establish a greater contrast between it and the multiplayer card game *Go Fish*.
