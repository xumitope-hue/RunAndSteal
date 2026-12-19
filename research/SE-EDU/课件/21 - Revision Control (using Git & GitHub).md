---
title: "SE-EDU: Revision Control (using Git & GitHub)"
source: "https://se-education.org/se-book/gitAndGithub/trail/tours.html"
book: "Software Engineering for Self-Directed Learners (SE-EDU)"
---

> [!info] Source
> Converted from [SE-EDU: Software Engineering for Self-Directed Learners — Revision Control (using Git & GitHub)](https://se-education.org/se-book/gitAndGithub/trail/tours.html).

# Revision Control (Using Git & GitHub)

This topic is divided into several 'tours', each aiming to cover the knowledge required to perform a general revision control use case.

Tour 1: Recording the History of a Folder

**Destination**: To be able to use Git to systematically record the history of a folder in your own computer. More specifically, to use Git to save a snapshot of the folder at specific points of time.

**Motivation**: Recording the history of files in a folder (e.g, code files of a software project, case notes, files related to an article/book that you are authoring) can be useful in case you need to refer to past versions.

**Lesson plan**:

Before learning about Git, let us first **understand what *revision control*** is.

**[T1L1. Introduction to Revision Control](#t1l1-introduction-to-revision-control)** covers that part.

Before you start learning Git, **you need to install some tools** on your computer.

**[T1L2. Preparing to Use Git](#t1l2-preparing-to-use-git)** covers that part.

To be able to save snapshots of a folder using Git, **you must first put the folder under Git's control by initialising a Git *repository*** in that folder.

**[T1L3. Putting a Folder Under Git's Control](#t1l3-putting-a-folder-under-git-s-control)** covers that part.

To save a snapshot, **you start by specifying what to include in it, also called *staging***.

**[T1L4. Specifying What to Include in a Snapshot](#t1l4-specifying-what-to-include-in-a-snapshot)** covers that part.

After staging, you can now proceed to **save the snapshot, aka creating a *commit***.

**[T1L5. Saving a Snapshot](#t1l5-saving-a-snapshot)** covers that part.

### T1L1. Introduction to Revision Control

Before learning about Git, let us first **understand what *revision control*** is.

This lesson covers that part.

Given below is a general introduction to revision control, adapted from bryan-mercurial-guide:

> [!note]
> **[Revision control]** **is the process of managing multiple versions of a piece of information.** In its simplest form, this is something that many people do by hand: every time you modify a file, save it under a new name that contains a number, each one higher than the number of the preceding version.
>
> Manually managing multiple versions of even a single file is an error-prone task, though, so software tools to help automate this process have long been available. The earliest automated revision control tools were intended to help a single user to manage revisions of a single file. Over the past few decades, the scope of revision control tools has expanded greatly; they now manage multiple files, and help multiple people to work together. The best modern revision control tools have no problem coping with thousands of people working together on projects that consist of hundreds of thousands of files.
>
> There are a number of reasons why you or your team might want to use an automated revision control tool for a project.
>
> - **It will track the history and evolution of your project**, so you don't have to. For every change, you'll have a log of who made it; why they made it; when they made it; and what the change was.
> - **It makes it easier for you to collaborate** when you're working with other people. For example, when people more or less simultaneously make potentially incompatible changes, the software will help you to identify and resolve those conflicts.
> - **It can help you to recover from mistakes**. If you make a change that later turns out to be an error, you can revert to an earlier version of one or more files. In fact, a good revision control tool will even help you to efficiently figure out exactly when a problem was introduced.
> - **It will help you to work simultaneously on, and manage the drift between, multiple versions of your project.**
>
> Most of these reasons are equally valid, at least in theory, whether you're working on a project by yourself, or with a hundred other people.

**A **[revision]** is a state of a piece of information at a specific time that is a result of some changes to it** e.g., if you modify the code and save the file, you have a new *revision* (or a new *version*) of that file. Some seem to use this term interchangeably with *version* while others seem to distinguish the two -- here, let us treat them as the same, for simplicity.
**[Revision Control Software (RCS)]** **are the software tools that automate the process of Revision Control** i.e., managing revisions of software artifacts. RCS are also known as *Version Control Software (VCS)*, and by a few other names.

**[Git](https://git-scm.com/) is the most widely used RCS today.** Other RCS tools include Mercurial, Subversion (SVN), Perforce, CVS (Concurrent Versions System), Bazaar, TFS (Team Foundation Server), and Clearcase.

**[Github](https://github.com/) is a web-based project hosting platform for projects using Git for revision control.** Other similar services include GitLab, BitBucket, and SourceForge.

### T1L2. Preparing to Use Git

Before you start learning Git, **you need to install some tools** on your computer.

This lesson covers that part.

#### Installing Git

**Git is a free and open source software used for revision control.** To use Git, you need to install Git on your computer.

#### PREPARATION: **Install Git**

**Windows**

**Download the Git installer** from the [official Git website](https://git-scm.com/downloads/win).
**Run the installer** and make sure to **select the option to install Git Bash** when prompted.

> [!info] Info
> > [!note] Screenshots given below provide some guidance on the dialogs you might encounter when installing Git. In other cases, go with the default option.
> > ![selectGitBash](assets/gitAndGithub/selectGitBash.png)
> >
> > ![chooseTextEditor](assets/gitAndGithub/chooseTextEditor.png)
> >
> > ![chooseGitCredentialManager](assets/gitAndGithub/chooseGitCredentialManager.png)
> >
> > ![chooseCheckoutStyle](assets/gitAndGithub/chooseCheckoutStyle.png)
> >
> > ![choosePullBehaviour](assets/gitAndGithub/choosePullBehaviour.png)

> [!warning] Warning
> When running Git commands, we recommend Windows users to **use the Git Bash terminal** that comes with Git. To open Git Bash terminal, hit the key and type `git-bash`.
>
> **Tip:** It may be possible that the installation didn't add a shortcut to the Start Menu.
> You can navigate to the directory where `git-bash.exe` is (most likely `C:\Program Files\Git\git-bash.exe`), double click `git-bash.exe` to open Git Bash.
>
> You can also right-click it and choose `Pin to Start` or `Pin to taskbar`.

> [!info] ****SIDEBAR: Git Bash Terminal****
> **Git Bash is a terminal application that lets you use Git from the command line on Windows.** Since Git was originally developed for Unix-like systems (like Linux and macOS), Windows does not come with a native shell that supports all the commands and utilities commonly used with Git.
>
> ![gitBashWindow](assets/gitAndGithub/gitBashWindow.png)
>
> **Git Bash provides a Unix-like command-line environment on Windows.** It includes:
>
> - A Bash shell (Bash stands for *Bourne Again SHell*), which is a widely used command-line interpreter on Linux and macOS.
> - Common Unix tools and commands (like `ls`, `cat`, `ssh`, etc.) that are useful when working with Git and scripting.
>
> > [!tip] Tip
> > **When copy-pasting text onto a Git Bash terminal**, you will not be able to use the familiar Ctrl+V key combo to paste. Instead, right-click on the terminal and use the `Paste` menu option.

**MacOS**

**Install [homebrew](https://brew.sh/)** if you don't already have it, and then, **run `brew install git`**

**Linux**

**Use your Linux distribution's package manager to install Git.** Examples:

- Debian/Ubuntu, run `sudo apt-get update` and then `sudo apt-get install git`.
- Fedora: run `sudo dnf update` and then `sudo dnf install git`.

**Verify Git is installed**, by running the following command in a terminal.

```bash
git --version
```

**⤷**

```bash
git version 2._._
```

The output should display the version number.

#### Configuring `user.name` and `user.email`

**Git needs to know *who you are* to record changes properly.** When you save a snapshot of your work in Git, it records your name and email as the author of that change. This ensures everyone working on the project can see who made which changes. **Accordingly, you should set the config settings `user.name` and `user.email` before you start Git for revision control.**

#### PREPARATION: **Set `user.name` and `user.email`**

**To set the two config settings**, run the following commands in your terminal window:

```bash
git config --global user.name "Your Name"
git config --global user.email "your_email@example.com"
```

**To check if they are set as intended**, you can use the following two commands:

```bash
git config --global user.name
git config --global user.email
```

#### Interacting with Git: CLI vs GUI

**Git is fundamentally a command-line tool.** You primarily interact with it through its CLI *(Command-Line Interface)* by typing commands. This gives you full control over its features and helps you understand what’s really happening under the hood.

**GUI *(Graphical User Interface)* clients for Git also exist,** such as Sourcetree, GitKraken, and the built-in Git support in editors like Intellij IDEA and VS Code. These tools provide a more visual way to perform some Git operations.

**If you're new to Git, it's best to learn the CLI first.** The CLI is universal, always available (even on servers), and helps you build a solid understanding of Git’s concepts. You can use GUI clients as a supplement — for example, to visualise complex history structures.

**Mastering the CLI gives you confidence and flexibility, while GUI tools can serve as helpful companions.**

#### PREPARATION: **[Optional] Install a GUI client**

**Optionally, you can install a Git GUI client.**
e.g., Sourcetree ([installation instructions](https://se-education.org/guides/tutorials/sourcetree.html)).

Our Git lessons show how to perform Git operations in Git CLI, and in Sourcetree -- the latter just to illustrate how Git GUIs work. It is perfectly fine for you to learn the CLI only.

![sourcetreeUi](assets/gitAndGithub/sourcetreeUi.png)
<sub>[image credit: [https://www.sourcetreeapp.com](https://www.sourcetreeapp.com)]</sub>

### T1L3. Putting a Folder Under Git's Control

To be able to save snapshots of a folder using Git, **you must first put the folder under Git's control by initialising a Git *repository*** in that folder.

This lesson covers that part.

**Normally, we use Git to manage a revision history of a specific folder**, which gives us the ability to revision-control any file in that folder and its subfolders.

**To put a folder under the control of Git, we *initialise* a **[repository *(A Git *repository* (short name: *repo*) is a database that tracks files and their version history of a folder.)*]** (short name: **[repo]** )** in that folder. This way, we can initialise repos in different folders, to revision-control different clusters of files independently of each other e.g., files belonging to different projects.

You can follow the hands-on practical below to learn how to initialise a repo in a folder.

**What is this?** **[HANDS-ON]** panels contain hands-on activities you can do as you learn Git. If you are new to Git, ==we strongly recommend that you do them yourself== (even if they appear straightforward), as hands-on usage will help you internalise the concepts and operations better.

**[HANDS-ON: Initialise a git repo in a folder]**

> [!important] Important
> **1** **First, choose a folder.** The folder may or may not have any files in it already. For this practical, let us create a folder named `things` for this purpose.
>
> ```bash
> cd my-projects
> mkdir things
> ```
>
> **2** **Then `cd` into it.**
>
> ```bash
> cd things
> ```
>
> **3** **Run the `git status` command** to check the status of the folder.
>
> ```bash
> git status
> ```
>
> **⤷**
>
> ```
> fatal: not a git repository (or any of the parent directories): .git
> ```
>
> Don't panic. The error message is expected. It confirms that the folder currently does not have a Git repo.
>
> **4** **Now, initialise a repository** in that folder.
>
> **CLI**
>
> Use the command `git init` which should initialise the repo.
>
> ```bash
> git init
> ```
>
> **⤷**
>
> ```
> Initialized empty Git repository in things/.git/
> ```
>
> The output might also contain a hint about a name for an initial branch (e.g., `hint: Using 'master' as the name for the initial branch ...`). You can ignore that for now.
>
> Note how the output mentions the repo being created in `things/.git/` (not `things/`). More on that later.
>
> **Sourcetree**
>
> - ​
>
>   Windows: Click `File` → `Clone/New…` → Click on `+ Create` button on the top menu bar.
>   ![sourcetree_1](assets/gitAndGithub/sourcetree_1.png)
>
>   Enter the location of the directory and click `Create`.
> - ​
>
>   Mac: `New...` → `Create Local Repository` (or `Create New Repository`) → Click `...` button to select the folder location for the repository → click the `Create` button.
>
> **done!**

**Initialising a repo results in two things:**

- a)

  **First, Git now recognises this folder as a Git repository**, which means it can now help you track the version history of files inside this folder.

**[HANDS-ON: Verifying a folder is a Git repo]**

> [!important] Important
> To confirm, you can run the `git status` command. It should respond with something like the following:
>
> ```
> git status
> ```
>
> **⤷**
>
> ```
> On branch master
>
> No commits yet
>
> nothing to commit (create/copy files and use "git add" to track)
> ```
>
> Don't worry if you don't understand the output (we will learn about them later); what matters is that it no longer gives an error message as it did before.
>
> **done!**

- b)

  **Second, Git created a hidden subfolder named `.git`** inside the `things` folder. This folder will be used by Git to store metadata about this repository.

**A Git-controlled folder is divided into two main parts:**

1. **The repository** – stored in the hidden `.git` subfolder, which contains all the metadata and history.
2. **The **[working directory]**** – everything else in that folder, where you create and edit files.

**What is this?** **[DETOUR]** panels contain related directions you can optionally explore. We recommend that you ==only skim them the first time you are going through a tour== (i.e., just to know *what* each detour covers); you can revisit them later, to deepen your knowledge further, or when you encounter a use case related to the concepts covered by the detour.

> [!note] DETOUR: **Undoing a Repo Initialisation**
> When Git initialises a repo in a folder, it does not touch any files in the folder, other than create the `.git` folder its contents. So, reversing the operation is as simple as deleting the newly-created `.git` folder.
>
> ```bash
> git status #run this to confirm a repo exists
>
> rm -rf .git  #delete the .git folder
>
> git status #this should give an error, as the repo no longer exists
> ```

### T1L4. Specifying What to Include in a Snapshot

To save a snapshot, **you start by specifying what to include in it, also called *staging***.

This lesson covers that part.

**Git considers new files that you add to the working directory as **['untracked']**** i.e., Git is aware of them, but they are not yet under Git's control. The same applies to files that existed in the working folder at the time you initialised the repo.

**A Git repo has an internal space called the **[staging area]** which it uses to build the next snapshot**. Another name for the staging area is the **[index]** .

**We can **[stage *(In Git, *staging* is how you indicate which changes to be included in the next snapshot (i.e., the next *commit*).)*]** an untracked file** to tell Git that we want its current version to be included in the next snapshot. Once you stage an untracked file, it becomes **['tracked']** (i.e., under Git's control).

In the example below, you can see how staging files change the status of the repo as you go from (a) to (c).

Working Directory

.git Folder

**[staging area]**

[empty]

**[other metadata ...]**

├─ fruits.txt (untracked!)

└─ colours.txt (untracked!)

(a) State of the repo, just after initialisation, and creating two files. Both are untracked.

Working Directory

.git Folder

**[staging area]**

└─ ==fruits.txt==

**[other metadata ...]**

├─ fruits.txt ==(tracked)==

└─ colours.txt (untracked!)

(b) State after staging `fruits.txt`.

Working Directory

.git Folder

**[staging area]**

├─ fruits.txt

└─ ==colours.txt==

**[other metadata ...]**

├─ fruits.txt (tracked)

└─ colours.txt ==(tracked)==

(c) State after staging `colours.txt`.

**[HANDS-ON: Adding untracked files]**

> [!important] Important
> **1** **First, add a file** (e.g., `fruits.txt`) to the `things` folder.
>
> > [!tip] Tip
> > Here is an easy way to do that with a single terminal command.
> >
> > ```bash
> > echo -e "apples\nbananas\ncherries\n" > fruits.txt
> > ```
> >
> > **⤷**
> >
> > things/fruits.txt
> >
> > ```
> > apples
> > bananas
> > cherries
> > ```
> >
> > When using the `echo` command to write to text files from git-bash, you might see a warning `LF will be replaced by CRLF the next time Git touches it` when Git interacts with such a file. This warning is caused by the way line endings are handled differently by Git and Windows. You can simply ignore it, or suppress it in future by running the following command:
> >
> > ```bash
> > git config --global core.safecrlf false
> > ```
>
> **2** **Stage the new file**.
>
> **CLI**
>
> **2.1** **Check the status of the folder** using the `git status` command.
>
> ```bash
> git status
> ```
>
> **⤷**
>
> ```
> On branch master
>
> No commits yet
>
> Untracked files:
>   (use "git add <file>..." to include in what will be committed)
>
>   fruits.txt
> nothing added to commit but untracked files present (use "git add" to track)
> ```
>
> **2.2** **Use the `add` command** to stage the file.
>
> ```bash
> git add fruits.txt
> ```
>
> > [!tip] Tip
> > You can replace the `add` with `stage` (e.g., `git stage fruits.txt`) and the result is the same (they are synonyms).
>
> **2.3** **Check the status again.** You can see the file is no longer 'untracked'.
>
> ```bash
> git status
> ```
>
> **⤷**
>
> ```
> On branch master
>
> No commits yet
>
> Changes to be committed:
>   (use "git rm --cached <file>..." to unstage)
>
>       new file:   fruits.txt
> ```
>
> As before, don't worry if you don't understand the content of the output (we'll unpack it in a later lesson). The point to note is that the file is no longer listed as 'untracked'.
>
> **Sourcetree**
>
> **2.1** **Note how the file is shown as ‘unstaged’.** The question mark icon indicates the file is untracked.
>
> ![sourcetreeWinAddedFile](assets/gitAndGithub/sourcetreeWinAddedFile.png)
>
> > [!tip] Tip
> > If the newly-added file does not show up in Sourcetree UI, refresh the UI (: F5
> > | ⌥+R)
>
> **2.2** **Stage the file**:
>
> Select the `fruits.txt` and click on the `Stage Selected` button.
> ![sourcetreeWinStageButton](assets/gitAndGithub/sourcetreeWinStageButton.png)
>
> Staging can be done using tick boxes or the `...` menu in front of the file.
> ![sourcetreeMacStageFile](assets/gitAndGithub/sourcetreeMacStageFile.png)
>
> **2.3** **Note how the file is staged now** i.e., `fruits.txt` appears in the `Staged files` panel now.
>
> ![sourcetreeWinNewFileStaged](assets/gitAndGithub/sourcetreeWinNewFileStaged.png)
>
> > [!info] Info
> > **If Sourcetree shows a `\ No newline at the end of the file` message** below the staged lines (i.e., below the `cherries` line in the above screenshot), that is because you did not hit enter after entering the last line of the file (hence, Git is not sure if that line is complete). To rectify, move the cursor to the end of the last line in that file and hit enter (like you are adding a blank line below it). This new change will now appear as an 'unstaged' change. Stage it as well.
>
> **done!**

**If you modify a staged file, it goes into the **['modified']** state** i.e., the file contains modifications that are not present in the copy that is waiting (in the staging area) to be included in the next snapshot. If you wish to include these new changes in the next snapshot, you need to stage the file again, which will overwrite the copy of the file that was previously in the staging area.

The example below shows how the status of a file changes when it is modified *after* it was staged.

Working Directory

.git Folder

**[staging area]**

names.txt`Alice
`

**[other metadata ...]**

names.txt`Alice
`

(a) The file names.txt is staged. The copy in the staging area is an exact match to the one in the working directory.

Working Directory

.git Folder

**[staging area]**

names.txt`Alice
`

**[other metadata ...]**

names.txt (modified)`Alice
Bob
`

(b) State after adding a line to the file. Git indicates it as 'modified' because it now differs from the version in the staged area.

Working Directory

.git Folder

**[staging area]**

names.txt`Alice
Bob
`

**[other metadata ...]**

names.txt`Alice
Bob
`

(c) After staging the file again, the staging area is updated with the latest copy of the file, and it is no longer marked as 'modified'.

**[HANDS-ON: Re-staging 'modified' files]**

> [!important] Important
> **1** **First, add another line to `fruits.txt`**, to make it 'modified'.
>
> > [!tip] Tip
> > Here is a way to do that with a single terminal command.
> >
> > ```bash
> > echo "dragon fruits" >> fruits.txt
> > ```
> >
> > **⤷**
> >
> > things/fruits.txt
> >
> > ```
> > apples
> > bananas
> > cherries
> > dragon fruits
> > ```
>
> **2** **Now, verify that Git sees that file as 'modified'.**
>
> **CLI**
>
> Use the `git status` command to check the status of the working directory.
>
> ```
> $ git status
> ```
>
> **⤷**
>
> ```
> On branch master
>
> No commits yet
>
> Changes to be committed:
> (use "git rm --cached <file>..." to unstage)
> new file:   fruits.txt
>
> Changes not staged for commit:
> (use "git add <file>..." to update what will be committed)
> (use "git restore <file>..." to discard changes in working directory)
> modified:   fruits.txt
> ```
>
> Note how `fruits.txt` now appears twice, once as `new file: ...` (representing the version of the file we staged earlier, which had only three lines) and once as `modified: ...` (representing the latest version of the file which now has a fourth line).
>
> **Sourcetree**
>
> Note how `fruits.txt` appears in the `Staged files` panel as well as 'Unstaged files'.
>
> ![sourcetreeMacStagedFileModified](assets/gitAndGithub/sourcetreeMacStagedFileModified.png)
>
> **3** **Stage the file again**, the same way you added/staged it earlier.
>
> **4** **Verify that Git no longer sees it as 'modified'**, similar to step 2.
>
> **done!**

**Git does not track empty folders**. You can test this by adding an empty subfolder inside the `things` folder (e.g., `things/more-things`) and checking if it shows up as 'untracked' (it will not). If you add a file to that folder (e.g., `things/more-things/food.txt`) and then staged that file (e.g., `git add more-things/food.txt`), the folder will now be included in the next snapshot.

> [!note] DETOUR: **Staging File Deletions**
> When you delete a tracked file from your working directory, Git doesn’t automatically assume you want that change to be part of your next commit. **To tell Git you intend to record a file deletion in the repository’s history, you need to stage the deletion explicitly.**
>
> When you stage a deleted file, **you’re adding the *removal* of the file to the staging area**, just like you’d stage a modified or newly created file. After staging, the next commit will reflect that the file was removed from the project.
>
> **CLI**
>
> **To delete a file and stage the deletion in one go**, you can use the `git rm <file-name(s)>` command. It removes the file from the working directory and stages the deletion at the same time.
>
> ```bash
> git rm data/list.txt plan.txt
> ```
>
> **If you’ve already deleted the file manually** (for example, using `rm` or deleting it in your file explorer), you can still stage the deletion using the `git add <file-name(s)>` command. Even though the file no longer exists, git add records its deletion into the staging area.
>
> ```bash
> git add data/list.txt
> ```
>
> **Sourcetree**
>
> Staging a file deletion is done similar to staging other changes.

> [!note] DETOUR: **Unstaging Changes**
> **You can **[unstage]** a staged file, which simply removes it from the staging area but keeps the changes in your working directory.** This is useful if you later realise that you don’t actually want to include a staged file in the next commit — perhaps you staged it by mistake, or you want to include that change in a later commit.
>
> **CLI**
>
> - **To unstage a file you added or modified**, run `git restore --staged <file-name(s)>`. This command removes the file from the staging area, leaving your working directory untouched.
>
>   ```bash
>   git restore --staged plan.txt budget.txt data/list.txt
>   ```
> - 
>
>   **To unstage a file deletion** (staged using `git rm`), use the same command as above. It will unstage the deletion and restore the file in the staging area.
>   **If you also deleted the file from your working directory**, you may need to recover it separately with `git restore <file-name(s)>`
>
>   ```bash
>   git restore data/list.txt data/plan.txt
>   ```
>
> **Sourcetree**
>
> To unstage a file, locate the file among the `staged files` section, click the `...` in front the file, and choose `Unstage file`:
> ![sourcetreeUnstageFile](assets/gitAndGithub/sourcetreeUnstageFile.png)

### T1L5. Saving a Snapshot

After staging, you can now proceed to **save the snapshot, aka creating a *commit***.

This lesson covers that part.

**Saving a snapshot is called **[committing]** and a saved snapshot is called a **[commit]** .**

**A Git commit is a full snapshot of your working directory based on the files you have staged**, more precisely, a record of the exact state of all files in the staging area (index) at that moment -- even the files that have not changed since the last commit. This is in contrast to other revision control software that only store the delta *(i.e., the changes made since the last commit)* in a commit. Consequently, a Git commit has all the information it needs to recreate the snapshot of the working directory at the time the commit was created.
**A commit also includes metadata** such as the author, date, and an optional **[commit message]** describing the change.

> [!important] Important
> A Git commit is a snapshot of *all* tracked files, not simply a delta of *what changed since the last commit*.

**[HANDS-ON: Creating your first commit]**

> [!important] Important
> Assuming you have previously staged changes to the `fruits.txt`, go ahead and create a commit.
>
> **CLI**
>
> **1** **First, let us do a sanity check** using the `git status` command.
>
> ```bash
> git status
> ```
>
> **⤷**
>
> ```bash
> On branch master
>
> No commits yet
>
> Changes to be committed:
> (use "git rm --cached <file>..." to unstage)
>   new file:   fruits.txt
> ```
>
> **2** **Now, create a commit** using the `commit` command. The `-m` switch is used to specify the commit message.
>
> ```bash
> git commit -m "Add fruits.txt"
> ```
>
> **⤷**
>
> ```bash
> [master (root-commit) d5f91de] Add fruits.txt
>  1 file changed, 5 insertions(+)
>  create mode 100644 fruits.txt
> ```
>
> **3** **Verify the staging area is empty** using the `git status` command again.
>
> ```bash
> git status
> ```
>
> **⤷**
>
> ```bash
> On branch master
> nothing to commit, working tree clean
> ```
>
> Note how the output says `nothing to commit` which means the staging area is now empty.
>
> **Sourcetree**
>
> Click the `Commit` button, enter a commit message (e.g. `add fruits.txt`) into the text box, and click `Commit`.
>
> ![sourcetree_4](assets/gitAndGithub/sourcetree_4.png)
>
> **done!**

**Git commits form a timeline**, as each corresponds to a point in time when you asked Git to take a snapshot of your working directory. Each commit links to at least one previous commit, forming a structure that we can traverse.
**A timeline of commits is called a **[branch]**** . By default, Git names the initial branch `master` -- though many now use `main` instead. You'll learn more about branches in future lessons. For now, just be aware that the commits you create in a new repo will be on a branch called `master` (or `main`) by default.

```
gitGraph
    %%{init: { 'theme': 'default', 'gitGraph': {'mainBranchName': 'master (or main)'}} }%%
    commit id: "Add fruits.txt"
    commit id: "Update fruits.txt"
    commit id: "Add colours.txt"
    commit id: "..."
```

**Git can show you the list of commits** in the Git history.

**[HANDS-ON: Viewing the list of commits]**

> [!important] Important
> **1** **View the list of commits**, which should show just the one commit you created just now.
>
> **CLI**
>
> You can use the `git log` command to see the commit history.
>
> ```bash
> git log
> ```
>
> **⤷**
>
> ```bash
> commit d5f91de... (HEAD -> master)
> Author: ... <...@...>
> Date:   ...
>
> Add fruits.txt
> ```
>
> > [!tip] Tip
> > Use the Q key to exit the output screen of the `git log` command.
>
> Note how the output has some details about the commit you just created. You can ignore most of it for now, but notice it also shows the commit message you provided.
>
> **Sourcetree**
>
> Expand the `BRANCHES` menu and click on the `master` to view the history graph, which contains only one node at the moment, representing the commit you just added. For now, ignore the label `master` attached to the commit.
>
> ![sourcetree_5](assets/gitAndGithub/sourcetree_5.png)
>
> **2** **Create a few more commits** (i.e., a few rounds of add/edit files -> stage -> commit), and observe how the list of commits grows.
>
> **CLI**
>
> Here is an example list of bash commands to add two commits while observing the list of commits
>
> ```bash
> $ echo "figs" >> fruits.txt  # add another line to fruits.txt
> $ git add fruits.txt  # stage the updated file
> $ git commit -m "Insert figs into fruits.txt"  # commit the changes
> $ git log  # check commits list
>
> $ echo "a file for colours" >> colours.txt  # add a colours.txt file
> $ echo "a file for shapes" >> shapes.txt  # add a shapes.txt file
> $ git add colours.txt shapes.txt  # stage both files in one go
> $ git commit -m "Add colours.txt, shapes.txt"  # commit the changes
> $ git log  # check commits list
> ```
>
> The output of the final `git log` should be something like this:
>
> ```bash
> commit 18300... (HEAD -> master)
> Author: ... <...@...>
> Date:   ...
>
>     Add colours.txt, shapes.txt
>
> commit 2beda...
> Author: ... <...@...>
> Date:   ...
>
>     Insert figs into fruits.txt
>
> commit d5f91...
> Author: ... <...@...>
> Date:   ...
>
>     Add colours.txt, shapes.txt
> ```
>
> **Sourcetree**
>
> To see the list of commits, click on the `History` item (listed under the `WORKSPACE` section) on the menu on the right edge of Sourcetree.
>
> ![sourcetree_8](assets/gitAndGithub/sourcetree_8.png)
>
> After adding two more commits, the list of commits should look something like this:
>
> ![sourcetree_7](assets/gitAndGithub/sourcetree_7.png)
>
> **done!**

#### Related DETOUR: **Updating the Last Commit**

**Git allows you to amend the most recent commit.** This is useful when you realise there’s something you’d like to change — e.g., fix a typo in the commit message, or to exclude some unintended change from the commit.

That aspect is covered in a detour **in the lesson [*T5L3. Reorganising Commits*](https://se-education.org/se-book/gitAndGithub/interactiveRebase#updateLastCommit)**.

#### Related DETOUR: **Resetting Uncommitted Changes**

**At times, you might need to get rid of uncommitted changes** so that you have a fresh start to the next commit.

That aspect is covered in a detour **in the lesson [*T4L6. Rewriting History to Start Over*](https://se-education.org/se-book/gitAndGithub/reset#resetUncommitedChanges)**.

#### Related DETOUR: **Undoing/Deleting Recent Commits**

**How do you undo or delete the last few commits** if you realise they were incorrect, unnecessary, or done too soon?

That aspect is covered in a detour **in the lesson [*T4L6. Rewriting History to Start Over*](https://se-education.org/se-book/gitAndGithub/reset#undoRecentCommits)**.

**At this point**: You should now be able to initialise a Git repository in a folder and commit snapshots of its files at times of your choice. So far, you did not learn how to actually make use of those snapshots (other than to show a list of them) -- we will do that in later tours.

**What's next**: [Tour 2: Backing up a Repo on the Cloud](https://se-education.org/se-book/gitAndGithub/trail/backingUpOnCloud/)

Tour 2: Backing up a Repo on the Cloud

**Destination**: To be able to back up a Git repository on a cloud-based Git service such as GitHub.

**Motivation**: One (of several) benefits of maintaining a copy of a repo on a cloud server: it acts as a safety net (e.g., against the folder becoming inaccessible due to a hardware fault).

**Lesson plan**:

To back up your Git repo on the cloud, **you’ll need to use a *remote repository* service, such as GitHub**.

**[T2L1. Remote Repositories](#t2l1-remote-repositories)** covers that part.

To use GitHub, **you need to sign up for an account, and configure related tools/settings** first.

**[T2L2. Preparing to use GitHub](#t2l2-preparing-to-use-github)** covers that part.

The first step of backing up a local repo on GitHub: **create an empty repository on GitHub**.

**[T2L3. Creating a Repo on GitHub](#t2l3-creating-a-repo-on-github)** covers that part.

The second step of backing up a local repo on GitHub: **link the *local* repo with the *remote* repo** on GitHub.

**[T2L4. Linking a Local Repo With a Remote Repo](#t2l4-linking-a-local-repo-with-a-remote-repo)** covers that part.

The third step of backing up a local repo on GitHub: **push a copy of the local repo to the remote repo**.

**[T2L5. Updating the Remote Repo](#t2l5-updating-the-remote-repo)** covers that part.

Git allows you to **specify which files should be omitted from revision control**.

**[T2L6. Omitting Files from Revision Control](#t2l6-omitting-files-from-revision-control)** covers that part.

### T2L1. Remote Repositories

To back up your Git repo on the cloud, **you’ll need to use a *remote repository* service, such as GitHub**.

This lesson covers that part.

**A repo you have on your computer is called a **[local repo]** . A **[remote repo]** is a repo hosted on a remote computer** and allows remote access. Some use cases for remote repositories:

- a)

  as a backup of your local repo
- b)

  as an intermediary repo to work on the same files from multiple computers
- c)

  for sharing the revision history of a codebase among team members of a multi-person project

**It is possible to set up a Git remote repo on your own server**, but an easier option is to use a remote repo hosting service such as GitHub.

### T2L2. Preparing to use GitHub

To use GitHub, **you need to sign up for an account, and configure related tools/settings** first.

This lesson covers that part.

**GitHub is a web-based service that hosts Git repositories and adds collaboration features** on top of Git. Two other similar platforms are GitLab and Bitbucket. While Git manages version control locally, such platforms make it easier for individuals and teams to work together by providing shared access to repositories, issue tracking, pull requests, and permission controls. They are widely used in both open-source and commercial software development. Here we'll be using GitHub.

**On GitHub, a Git repo can be put in one of two spaces:**

- **A **[GitHub user account]** represents an individual user.** It is created when you sign up for GitHub and includes a username, profile page, and personal settings. With a user account, you can create your own repositories, contribute to others’ projects, and manage collaboration settings for any repositories you own.
- **A **[GitHub organisation]** (**[org]** for short) is a shared account used by a group** such as a team, company, or open-source project. Organisations can own repositories and manage access to them through teams, roles, and permissions. Organisations are especially useful when managing repositories with shared ownership or when working at scale.

**Every GitHub user must have a user account**, even if they primarily work within an organisation.

#### PREPARATION: **Create a GitHub account**

**Create a personal GitHub account** as described in [GitHub Docs → Creating an account on GitHub](https://docs.github.com/en/get-started/start-your-journey/creating-an-account-on-github), if you don't have one yet.

> [!tip] Tip
> **Choose a sensible GitHub username** as you are likely to use it for years to come in professional contexts e.g., in job applications.

**[Optional, but recommended] Set up your GitHub profile**, as explained in [GitHub Docs → Setting up your profile](https://docs.github.com/en/get-started/start-your-journey/setting-up-your-profile).

**Before you can interact with GitHub from your local Git client, you need to set up authentication.** In the past, you could simply enter your GitHub username and password, but GitHub no longer accepts passwords for Git operations. Instead, you’ll use a more secure method — such as a Personal Access Token (PAT) or SSH keys — to prove your identity.

> [!info] Info
> A **[Personal Access Token (PAT)]** is essentially a long, random string that acts like a password, but it can be scoped to specific permissions (e.g., read-only or full access) and revoked at any time. This makes it more secure and flexible than a traditional password.

**Git supports two main protocols for communicating with GitHub: HTTPS and SSH.**

- **With HTTPS, you connect over the web** and authenticate using your GitHub username and a Personal Access Token.
- **With SSH, you connect using a cryptographic key pair** you generate on your machine. Once you add your public key to your GitHub account, GitHub recognises your machine and lets you authenticate without typing anything further.

#### PREPARATION: **Set up authentication with GitHub**

Set up your computer's GitHub authentication, as described in the se-edu guide [Setting up GitHub Authentication](https://se-education.org/guides/tutorials/githubAuthentication.html).

**GitHub associates a commit to a user based on the email address in the commit metadata.** When you push a commit, GitHub checks if the email matches a verified email on a GitHub account. If it does, the commit is shown as authored by that user. If the email doesn’t match any account, the commit is still accepted but won’t be linked to any profile.

**GitHub provides a no-reply email** (e.g., `12345678+username@users.noreply.github.com`) that you can use as your Git `user.email` to hide your real email while still associating commits with your GitHub account.

#### PREPARATION: **[Optional] Configure `user.email` to use the no-reply email from GitHub**

**If you prefer not to include your real email address in commits,** you can do the following:

1. 

  **Find your no-reply email provided by GitHub:** Navigate to the email settings of your GitHub account and select the option to `Keep my email address private`. The no-reply address will then be displayed, typically in the format `ID+USERNAME@users.noreply.github.com`.
  ![seeNoReplyEmail](assets/gitAndGithub/seeNoReplyEmail.png)
2. **Update your `user.email`** with that email address e.g.,

  ```bash
  git config --global user.email "12345678+username@users.noreply.github.com"
  ```

**GitHub offers its own clients to make working with GitHub more convenient.**

- **The **[GitHub Desktop]** app provides a GUI for performing GitHub operations** from your desktop, without needing to visit the GitHub web UI.
- **The **[GitHub CLI (`gh`)]** brings GitHub-specific commands to your terminal**, letting you perform operations on GitHub from your commandline.

### T2L3. Creating a Repo on GitHub

The first step of backing up a local repo on GitHub: **create an empty repository on GitHub**.

This lesson covers that part.

**You can create a remote repository based on an existing local repository**, to serve as a remote copy of your local repo. For example, suppose you created a local repo and worked with it for a while, but now you want to upload it onto GitHub. The first step is to create an empty repository on GitHub.

**[HANDS-ON: Creating an empty remote repo]**

> [!important] Important
> **1** **Login to your GitHub account and choose to create a new repo.**
> ![createNewRemoteRepo](assets/gitAndGithub/createNewRemoteRepo.png)
>
> **2** **In the next screen, provide a name for your repo** but keep the `Initialize this repo ...` tick box unchecked.
> ![fillNewRepoInfo](assets/gitAndGithub/fillNewRepoInfo.png)
>
> **3** **Note the URL of the repo.** It will be of the form
> `https://github.com/{your_user_name}/{repo_name}.git`.
>
> e.g., `https://github.com/johndoe/foobar.git` (note the `.git` at the end)
> ![newRepoUrl](assets/gitAndGithub/newRepoUrl.png)
>
> **done!**

### T2L4. Linking a Local Repo With a Remote Repo

The second step of backing up a local repo on GitHub: **link the *local* repo with the *remote* repo** on GitHub.

This lesson covers that part.

**A Git **[remote]** is a reference to a repository hosted elsewhere**, usually on a server like GitHub, GitLab, or Bitbucket. It allows your local Git repo to communicate with another remote copy — for example, to upload locally-created commits that are missing in the remote copy.

**By *adding a remote*, you are informing the local repo details of a remote repo it can communicate with**, for example, where the repo exists and what name to use to refer to the remote.

**The URL you use to connect to a remote repo depends on the protocol — HTTPS or SSH**:

- **HTTPS URLs use the standard web protocol** and start with `https://github.com/` (for GitHub users). e.g.,

  ```
  https://github.com/username/repo-name.git
  ```
- **SSH URLs use the secure shell protocol** and start with `git@github.com:`. e.g.,

  ```
  git@github.com:username/repo-name.git
  ```

**A Git repo can have multiple remotes.** You simply need to specify different names for each remote (e.g., `upstream`, `central`, `production`, `other-backup` ...).

**[HANDS-ON: Add a remote to a repo]**

> [!important] Important
> Add the empty remote repo you created on GitHub as a remote of a local repo you have.
>
> **CLI**
>
> **1** **In a terminal, navigate to the folder containing the local repo** `things` your created earlier.
>
> **2** **List the current list of remotes** using the `git remote -v` command, for a sanity check. No output is expected if there are no remotes yet.
>
> **3** **Add a new remote repo** using the `git remote add <remote-name> <remote-url>` command.
>
> i.e., if using HTTPS, `git remote add origin https://github.com/{YOUR-GITHUB-USERNAME}/things.git`
>
> **4** **List the remotes again to verify** the new remote was added.
>
> ```bash
> git remote -v
> ```
>
> **⤷**
>
> ```
> origin  https://github.com/johndoe/things.git (fetch)
> origin  https://github.com/johndoe/things.git (push)
> ```
>
> The same remote will be listed twice, to show that you can do two operations (`fetch` and `push`) using this remote. You can ignore that for now. The important thing is the remote you added is being listed.
>
> **Sourcetree**
>
> **1** **Open the local repo** in Sourcetree.
>
> **2** **Choose `Repository` → `Repository Settings`** menu option.
>
> **3** **Add a new *remote*** to the repo with the following values.
>
> ![fillRemoteInfoForSourceTree](assets/gitAndGithub/fillRemoteInfoForSourceTree.png)
>
> - `Remote name`: the name you want to assign to the remote repo i.e., `origin`
> - `URL/path`: the URL of your remote repo i.e., `https://github.com/{YOUR-GITHUB-USERNAME}/things.git`
> - `Username`: your GitHub username
>
> **4** **Verify the remote was added** by going to `Repository` → `Repository Settings` again.
>
> **5** **Add another *remote***, to verify that a repo can have multiple remotes. You can use any name (e.g., `backup` and any URL for this).
>
> **done!**

> [!note] DETOUR: **Managing Details of a Remote**
> **To change the URL of a remote** (e.g., origin), use `git remote set-url <remote-name> <new-url>` e.g.,
>
> ```bash
> git remote set-url origin https://github.com/user/repo.git
> ```
>
> **To rename a remote**, use `git remote rename <old-name> <new-name>` e.g.,
>
> ```bash
> git remote rename origin upstream
> ```
>
> **To delete a remote** from your Git repository, use `git remote remove <remote-name>` e.g.,
>
> ```bash
> git remote remove origin
> ```
>
> **To check the current remotes** and their URLs, use:
>
> ```
> git remote -v
> ```

### T2L5. Updating the Remote Repo

The third step of backing up a local repo on GitHub: **push a copy of the local repo to the remote repo**.

This lesson covers that part.

**You can **[push]** content of one repository to another**. Pushing can transfer Git history (e.g., past commits) as well as files in the working directory. Note that pushing to a remote repo requires you to have write-access to it.

When pushing to a remote repo, you typically need to specify the following information:

- The name of the remote (e.g., `origin`).
- The name of your current local branch (e.g., `master`).

**If this is the first time you are pushing this branch to the remote repo, you can also ask Git to **[track]** this remote/branch pairing** (e.g., remember that this local `master` branch is *tracking* the `master` branch in the upstream *('upstream' is commonly used to refer to the remote repo connected to a local repo)* repo `origin` i.e., local `master` branch is tracking upstream `origin/master` branch), so in future you can push the same remote/branch without needing to specify them again.

**[HANDS-ON: Pushing a local repo to an empty remote repo]**

> [!important] Important
> Here, we assume you already have a local repo that is connected to an empty remote repo, from previous hands-on practicals:
>
> **CLI**
>
> ```bash
> # format: git push -u <remote-repo-name> <branch-name>
> git push -u origin master
> ```
>
> Explanation:
>
> - `push`: the Git sub-command that pushes the current local repo content to a remote repo
> - `origin`: name of the remote
> - `master`: branch to push
> - `-u` (or `--set-upstream`): the flag that tells Git to track that this local `master` is tracking `origin/master` branch
>
> **Sourcetree**
>
> Click the `Push` button on the buttons ribbon at the top.
>
> ![Sourcetree top menu](assets/gitAndGithub/sourcetreeTopMenu.png)
>
> - Look within this box
>
> In the next dialog, ensure the settings are as follows, ensure the `Track` option is selected, and click the `Push` button on the dialog.
>
> ![push to empty remote](assets/gitAndGithub/sourcetreePushToEmptyRemote.png)
>
> - Look within this box
>
> **done!**

**The push command can be used repeatedly to send further updates to another repo** e.g., to update the remote with commits you created since you pushed the first time.

**[HANDS-ON: Pushing to send further updates to a repo]**

> [!important] Important
> Add a few more commits to your local repo, and push those commits to the remote repo, as follows:
>
> **1** **Commit** some changes in your local repo.
>
> **CLI**
>
> Use the `git commit` command to create commits, as you did before.
>
> Optionally, you can run the `git status` command, which should confirm that your local branch is 'ahead' by one commit (i.e., the local branch has one new commit that is not in the corresponding branch in the remote repo).
>
> ```bash
> git status
> ```
>
> **⤷**
>
> ```bash
> On branch master
> Your branch is ahead of 'origin/master' by 1 commit.
>   (use "git push" to publish your local commits)
>
> nothing to commit, working tree clean
> ```
>
> **Sourcetree**
>
> Create commits as you did before.
>
> Before pushing the new commit, Sourcetree will indicate that your local branch is 'ahead' by one commit (i.e., the local branch has one new commit that is not in the corresponding branch in the remote repo).
>
> ![sourcetreeLocalBranchAhead](assets/gitAndGithub/sourcetreeLocalBranchAhead.png)
>
> **2** **Push** the new commits to your fork on GitHub.
>
> **CLI**
>
> To push the newer commit(s) to the remote, any of the following commands should work:
>
> - `git push origin master`
> - `git push origin` (due to tracking you set up earlier, Git will assume you are pushing the`master` branch)
> - `git push` (due to tracking, Git will assume you are pushing to the remote `origin` and to the branch `master` i.e., `origin/master`)
>
> **Sourcetree**
>
> To push, click the `Push` button on the top buttons ribbon, ensure the settings are as follows in the next dialog, and click the `Push` button on the dialog.
>
> ![sourcetreePushDialog](assets/gitAndGithub/sourcetreePushDialog.png)
>
> **done!**

**Note that you can push between two repos only if those repos have a shared history** among them (i.e., one should have been created by copying the other).

> [!note] DETOUR: **Pushing to Multiple Repos**
> **You can push to any number of repos**, as long as the target repos and your repo have a shared history.
>
> 1. Add the GitHub repo URL as a remote while giving a suitable name (e.g., `upstream`, `central`, `production`, `backup` ...), if you haven't done so already.
> 2. Push to the target repo -- remember to select the correct target repo when you do.
>
> **CLI**
>
> e.g., `git push backup master`
>
> **Sourcetree**
>
> ![sourcetreePushDialog](assets/gitAndGithub/sourcetreePushDialog.png)

### T2L6. Omitting Files from Revision Control

Git allows you to **specify which files should be omitted from revision control**.

This lesson covers that part.

**You can specify which files Git should **[ignore]** from revision control**. While you can always omit files from revision control simply by not staging them, having an 'ignore-list' is more convenient, especially if there are files inside the working folder that are not suitable for revision control (e.g., temporary log files) or files you want to prevent from accidentally including in a commit (files containing confidential information).

**A repo-specific ignore-list of files can be specified in a `.gitignore` file**, stored in the root of the repo folder.

**The `.gitignore` file itself can be either revision controlled or ignored.**

- To version control it (the more common choice – which allows you to track how the `.gitignore` file changes over time), simply commit it as you would commit any other file.
- To ignore it, simply add its name to the `.gitignore` file itself.

**The `.gitignore` file supports file patterns** e.g., adding `temp/*.tmp` to the `.gitignore` file prevents Git from tracking any `.tmp` files in the `temp` directory.

> [!info] ****SIDEBAR: `.gitignore` File Syntax****
> - Blank lines: Ignored and can be used for spacing.
> - Comments: Begin with `#` (lines starting with # are ignored).
>
>   ```bash
>    # This is a comment
>   ```
> - Write the name or pattern of files/directories to ignore.
>
>   ```bash
>   log.txt          # Ignores a file named log.txt
>   ```
> - Wildcards:
>   - `*` matches any number of characters, except `/` (i.e., for matching a string within a single directory level):
>
>     ```bash
>     abc/*.tmp     # Ignores all .tmp files in abc directory
>     ```
>   - `**` matches any number of characters (including `/`)
>
>     ```bash
>     **/foo.tmp    # Ignores all foo.tmp files in any directory
>     ```
>   - `?` matches a single character
>
>     ```bash
>     config?.yml   # Ignores config1.yml, configA.yml, etc.
>     ```
>   - `[abc]` matches a single character (a, b, or c)
>
>     ```bash
>     file[123].txt # Ignores file1.txt, file2.txt, file3.txt
>     ```
> - Directories:
>   - Add a trailing `/` to match directories.
>
>     ```bash
>     logs/         # Ignores the logs directory
>     ```
>   - Patterns without `/` match files/folders recursively.
>
>     ```bash
>     *.bak         # Ignores all .bak files anywhere
>     ```
>   - Patterns with `/` are relative to the `.gitignore` location.
>
>     ```bash
>     /secret.txt   # Only ignores secret.txt in the root directory
>     ```
> - Negation: Use `!` at the start of a line to not ignore something.
>
>   ```bash
>   *.log           # Ignores all .log files
>   !important.log  # Except important.log
>   ```
>
> Example:
>
> .gitignore
>
> ```bash
> # Ignore all log files
> *.log
>
> # Ignore node_modules folder
> node_modules/
>
> # Don’t ignore main.log
> !main.log
> ```

**[HANDS-ON: Adding a file to the ignore-list]**

> [!important] Important
> **1** **Add a file into your repo's working folder that you presumably do not want to revision-control** e.g., a file named `temp.txt`. Observe how Git has detected the new file.
>
> Add a few other files with `.tmp` extension.
>
> **2** **Configure Git to ignore those files:**
>
> **CLI**
>
> Create a file named `.gitignore` in the working directory root and add the following line in it.
>
> .gitignore
>
> ```
> temp.txt
> ```
>
> Observe how `temp.txt` is no longer detected as 'untracked' by running the `git status` command (but now it will detect the `.gitignore` file as 'untracked'.
>
> Update the `.gitignore` file as follows:
>
> .gitignore
>
> ```
> temp.txt
> *.tmp
> ```
>
> Observe how `.tmp` files are no longer detected as 'untracked' by running the `git status` command.
>
> **Sourcetree**
>
> The file should be currently listed under `Unstaged files`. Right-click it and choose `Ignore...`. Choose `Ignore exact filename(s)` and click `OK`.
>
> Also take note of other options available e.g., `Ignore all files with this extension` etc. They may be useful in future.
>
> ![sourcetreeIgnoreFileDialog](assets/gitAndGithub/sourcetreeIgnoreFileDialog.png)
>
> Note how the `temp.text` is no longer listed under `Unstaged files`. Observe that a file named `.gitignore` has been created in the working directory root and has the following line in it. This new file is now listed under `Unstaged files`.
>
> .gitignore
>
> ```
> temp.txt
> ```
>
> Right-click on any of the `.tmp` files you added, and choose `Ignore...` as you did previously. This time, choose the option `Ignore files with this extension`.
>
> Note how `.temp` files are no longer shown as unstaged files, and the `.gitignore` file has been updated as given below:
>
> .gitignore
>
> ```
> temp.txt
> *.tmp
> ```
>
> **3** **Optionally, stage and commit the `.gitignore` file.**
>
> **done!**

**Files recommended to be omitted from version control**

- **Binary files** *generated* when building your project e.g., `*.class`, `*.jar`, `*.exe` (reasons: 1. no need to version control these files as they can be generated again from the source code 2. Revision control systems are optimized for tracking text-based files, not binary files.
- **Temporary files** e.g., log files generated while testing the product
- **Local files** i.e., files specific to your own computer e.g., local settings of your IDE
- **Sensitive content** i.e., files containing sensitive/personal information e.g., credential files, personal identification data (especially, if there is a possibility of those files getting leaked via the revision control system).

**At this point**: You should now be able to create a copy of your repo on GitHub, and keep it updated as you add more commits to your local repo. If something goes wrong with your local repo (e.g., disk crash), you can now recover the repo using the remote repo (this tour did not cover how exactly you can do that -- it will be covered in a future tour).

**What's next**: [Tour 3: Working Off a Remote Repo](https://se-education.org/se-book/gitAndGithub/trail/workingWithRemotes/)

Tour 3: Working Off a Remote Repo

**Destination**: To be able to work with an existing remote repository.

**Motivation**: Often, you will need to start with an existing remote repository. In such cases, you may have to create your own copies of that repository, and keep those copies updated when more changes appear in the remote repository.

**Lesson plan**:

GitHub allows you to **create a remote copy of another remote repo, called *forking***.

**[T3L1. Duplicating a Remote Repo on the Cloud](#t3l1-duplicating-a-remote-repo-on-the-cloud)** covers that part.

The next step is to **create a local copy of the remote repo, by *cloning* the remote repo**.

**[T3L2. Creating a Local Copy of a Repo](#t3l2-creating-a-local-copy-of-a-repo)** covers that part.

When there are new changes in the remote, you need to ***pull* those changes down to your local repo**.

**[T3L3. Downloading Data Into a Local Repo](#t3l3-downloading-data-into-a-local-repo)** covers that part.

### T3L1. Duplicating a Remote Repo on the Cloud

GitHub allows you to **create a remote copy of another remote repo, called *forking***.

This lesson covers that part.

**A **[fork]** is a copy of a remote repository** created on the same hosting service such as GitHub, GitLab, or Bitbucket. On GitHub, you can fork a repository from another user or organisation into your own space (i.e., your user account or an organisation you have sufficient access to). **[Forking]** is particularly useful if you want to experiment with a repo but don’t have write permissions to the original -- you can fork it and work on your own remote copy without affecting the original repository.

**[HANDS-ON: Forking a repo on GitHub]**

> [!important] Important
> **0** **Create a GitHub account if you don't have one yet.**
>
> **1** **Go to the GitHub repo you want to fork** e.g., [samplerepo-things](https://github.com/se-edu/samplerepo-things)
>
> **2** **Click on the ![fork](assets/gitAndGithub/fork.png) button** in the top-right corner. In the next step,
>
> - choose to fork to your own account or to another GitHub organization that you are an admin of.
> - ==un-tick the `[ ] Copy the master branch only` option==, so that you get copies of other branches (if any) in the repo.
>
> **done!**

> [!important] Important
> **Forking is not a Git feature**, but a feature provided by hosted Git services like GitHub, GitLab, or Bitbucket.

> [!info] Info
> GitHub does not allow you to fork the same repo more than once to the same destination. If you want to re-fork, you need to delete the previous fork.

### T3L2. Creating a Local Copy of a Repo

The next step is to **create a local copy of the remote repo, by *cloning* the remote repo**.

This lesson covers that part.

**You can **[clone]** a repository to create a full copy of it on your computer.** This copy includes the entire revision history, branches, and files of the original, so it behaves just like the original repository. For example, you can clone a repository from a hosting service like GitHub to your computer, giving you a complete local version to work with.

**Cloning a repo automatically creates a remote named `origin`** which points to the repo you cloned from.

**The repo you cloned from is often referred to as the **[upstream]** repo.**

**[HANDS-ON: Cloning a remote repo]**

> [!important] Important
> **1** **Clone the remote repo** to your computer. For example, you can clone the [samplerepo-things](https://github.com/se-edu/samplerepo-things) repo, or the fork your created from it in a previous lesson.
>
> > [!warning] Warning
> > Note that the URL of the GitHub project is different from the URL you need to clone a repo in that GitHub project.
> > e.g.
> >
> > ```bash
> > https://github.com/se-edu/samplerepo-things  # GitHub project URL
> > https://github.com/se-edu/samplerepo-things.git # the repo URL
> > ```
>
> **CLI**
>
> You can use the `git clone <repository-url> [directory-name]` command to clone a repo.
>
> - `<repository-url>`: The URL of the remote repository you want to copy.
> - `[directory-name]` (optional): The name of the folder where you want the repository to be cloned. If you omit this, Git will create a folder with the same name as the repository.
>
> ```bash
> git clone https://github.com/se-edu/samplerepo-things.git  # if using HTTPS
> git clone git@github.com:se-edu/samplerepo-things.git  # if using SSH
>
> git clone https://github.com/foo/bar.git my-bar-copy  # also specifies a dir to use
> ```
>
> For exact steps for cloning a repo from GitHub, refer to [this GitHub document](https://docs.github.com/en/repositories/creating-and-managing-repositories/cloning-a-repository#cloning-a-repository).
>
> **Sourcetree**
>
> **Windows**
>
> `File` → `Clone / New ...` and provide the URL of the repo and the destination directory.
>
> **Mac**
>
> `File` → `New ...` → Choose as shown below → Provide the URL of the repo and the destination directory in the next dialog.
> ![sourcetreeMacChooseToCloneFromUrl](assets/gitAndGithub/sourcetreeMacChooseToCloneFromUrl.png)
> ![sourcetreeMacGiveUrl](assets/gitAndGithub/sourcetreeMacGiveUrl.png)
>
> **2** **Verify the clone has a remote named `origin`** pointing to the upstream repo.
>
> **CLI**
>
> Use the `git remote -v` command that you learned earlier.
>
> **Sourcetree**
>
> Choose `Repository` → `Repository Settings` menu option.
>
> **done!**

### T3L3. Downloading Data Into a Local Repo

When there are new changes in the remote, you need to ***pull* those changes down to your local repo**.

This lesson covers that part.

**There are two steps to bringing down changes from a remote repository into a local repository: *fetch* and *merge*.**

- ****[Fetch]** is the act of downloading the latest changes from the remote repository, but without applying them to your current branch yet.** It updates metadata in your repo so that repo knows what has changed in the remote repo, but your own local branch remain untouched.
- ****[Merge]** is what you do after fetching, to actually incorporate the fetched changes into your local branch.** It combines your local branch with the changes from the corresponding branch from the remote repo.

**[HANDS-ON: Fetch and merge from a remote]**

> [!important] Important
> **1** **Clone the repo [se-edu/samplerepo-finances](https://github.com/se-edu/samplerepo-finances)**. It has 3 commits. Your clone now has a remote `origin` pointing to the remote repo you cloned from.
>
> **2** **Change the remote `origin`** to point to [samplerepo-finances-2](https://github.com/se-edu/samplerepo-finances-2.git). This remote repo is a copy of the one you cloned, but it has two extra commits.
>
> **CLI**
>
> ```bash
> git remote set-url origin https://github.com/se-edu/samplerepo-finances-2.git
> ```
>
> **Sourcetree**
>
> Go to `Repository` → `Repository settings ...` to update remotes.
>
> **3** **Verify the local repo is unaware of the extra commits** in the remote.
>
> **CLI**
>
> ```bash
> git status
> ```
>
> **⤷**
>
> ```bash
> On branch master
> Your branch is up to date with 'origin/master'.
>
> nothing to commit, working tree clean
> ```
>
> **Sourcetree**
>
> The revision graph should look like the below:
>
> ![sourcetreeStartingPoint](assets/gitAndGithub/sourcetreeStartingPoint.png)
>
> If it looks like the below, it is possible that Sourcetree is auto-fetching data from the repo periodically.
>
> ![sourcetreeAfterFetching](assets/gitAndGithub/sourcetreeAfterFetching.png)
>
> **3** **Fetch from the new remote.**
>
> **CLI**
>
> Use the `git fetch <remote>` command to fetch changes from a remote. If the `<remote>` is not specified, the default remote `origin` will be used.
>
> ```bash
> git fetch origin
> ```
>
> **⤷**
>
> ```bash
> remote: Enumerating objects: 8, done.
> ... # more output ...
>    afbe966..cc6a151  master     -> origin/master
>  * [new tag]         beta       -> beta
> ```
>
> **Sourcetree**
>
> Click on the `Fetch` button on the top menu:
>
> ![Sourcetree top menu](assets/gitAndGithub/sourcetreeTopMenu.png)
>
> - Look within this box
>
> **4** **Verify the fetch worked** i.e., the local repo is now aware of the two missing commits. Also observe how the local branch ref of the `master` branch, the staging area, and the working directory remain unchanged after the fetch.
>
> **CLI**
>
> Use the `git status` command to confirm the repo now knows that it is behind the remote repo.
>
> ```bash
> git status
> ```
>
> **⤷**
>
> ```bash
> On branch master
> Your branch is behind 'origin/master' by 2 commits, and can be fast-forwarded.
>   (use "git pull" to update your local branch)
>
> nothing to commit, working tree clean
> ```
>
> **Sourcetree**
>
> Now, the revision graph should look something like the below. Note how the `origin/master` ref is now two commits ahead of the `master` ref.
>
> ![sourcetreeAfterFetching](assets/gitAndGithub/sourcetreeAfterFetching.png)
>
> **5** **Merge the fetched changes.**
>
> **CLI**
>
> Use the `git merge <remote-tracking-branch>` command to merge the fetched changes. Check the status and the revision graph to verify the branch tip has now moved by two more commits.
>
> ```bash
> git merge origin/master
>
> git status
> git log --oneline --decorate
> ```
>
> **Sourcetree**
>
> To merge the fetched changes, right-click on the latest commit on `origin/remote` branch and choose `Merge`.
>
> ![sourcetreeRightClickToMerge](assets/gitAndGithub/sourcetreeRightClickToMerge.png)
>
> In the next dialog, choose as follows:
> ![sourcetreeMergeDialog](assets/gitAndGithub/sourcetreeMergeDialog.png)
>
> The final result should be something like the below (same as the repo state before we started this hands-on practical):
> ![sourcetreeAfterMerging](assets/gitAndGithub/sourcetreeAfterMerging.png)
>
> Note that merging the fetched changes can get complicated if there are multiple branches or the commits in the local repo conflict with commits in the remote repo. We will address them when we learn more about Git branches, in a later lesson.
>
> **done!**

****[Pull]** is a shortcut that combines fetch and merge** — it fetches the latest changes from the remote and immediately merges them into your current branch. In practice, Git users typically use the pull instead of the fetch-then-merge.

> [!info] Info
> **[pull]** = **[fetch]** + **[merge]**

**[HANDS-ON: Pull from a remote]**

> [!important] Important
> **1** **Similar to the previous hands-on practical, clone the repo** [se-edu/samplerepo-finances](https://github.com/se-edu/samplerepo-finances) (to a new location).
> **Change the remote** `origin` to point to [samplerepo-finances-2](https://github.com/se-edu/samplerepo-finances-2.git).
>
> **2** **Pull the newer commits from the remote**, instead of a fetch-then-merge.
>
> **CLI**
>
> Use the `git pull <remote> <branch>` command to pull changes.
>
> ```bash
> git pull origin master
> ```
>
> The following works too. If the `<remote>` and `<branch>` are not specified, Git will pull to the current branch from the remote branch it is tracking.
>
> ```bash
> git pull
> ```
>
> **Sourcetree**
>
> Click on the `Pull` button on the top menu:
>
> ![Sourcetree top menu](assets/gitAndGithub/sourcetreeTopMenu.png)
>
> - Look within this box
>
> In the next dialog, choose as follows:
>
> ![sourcetreePullDialog](assets/gitAndGithub/sourcetreePullDialog.png)
>
> **3** **Verify the outcome** is same as the fetch + merge steps you did in the previous hands-on practical.
>
> **done!**

**You can pull from any number of remote repos**, provided the repos involved have a shared history. This can be useful when the upstream repo you forked from has some new commits that you wish to bring over to your copies of the repo (i.e., your fork and your local repo).

**[HANDS-ON: Sync your repos with the upstream repo]**

> [!important] Important
> **Fork [se-edu/samplerepo-finances](https://github.com/se-edu/samplerepo-finances)** to your GitHub account.
> **Clone your fork to your computer**.
>
> Now, let's pretend that there are some new commits in upstream repo that you would like to bring over to your fork, and your local repo. Here are the steps:
>
> **1** **Add the upstream repo [se-edu/samplerepo-finances](https://github.com/se-edu/samplerepo-finances) as remote** named `upstream` in your local repo.
>
> **2** **Pull from the upstream repo.** If there are new commits (in this case, there will be none), those will come over to your local repo. For example:
>
> ```bash
> git pull upstream master
> ```
>
> .**3** **Push to your fork.** Any new commits you pulled from the upstream repo will now appear in your fork as well. For example:
>
> ```bash
> git push origin master
> ```
>
> **Tip:** The method given above is the more 'standard' method of synchronising a fork with the upstream repo. In addition, platforms such as GitHub can provide other ways (example: GitHub's [Sync fork](https://docs.github.com/en/pull-requests/collaborating-with-pull-requests/working-with-forks/syncing-a-fork) feature).
>
> **4** **For good measure, let's pull from another repo.**
>
> - 4.1)
>
>   Add the upstream repo [se-edu/samplerepo-finances-2](https://github.com/se-edu/samplerepo-finances-2) as remote named `other-upstream` in your local repo.
> - 4.2)
>
>   Pull from it to your local repo; this will bring some new commits.
> - 4.3)
>
>   Now, you can push those new commits to your fork.
>
> ```bash
> git remote add other-upstream https://github.com/se-edu/samplerepo-finances-2.git
> git pull other-upstream master
> git push origin master
> ```
>
> **done!**

> [!note] DETOUR: **Pulling from Multiple Remotes**
> **You can pull from any number of repos**, provided the repos involved have a shared history.
>
> 1. Add the GitHub repo URL as a remote while giving a suitable name (e.g., `upstream`, `central`, `production`, `backup` ...), if you haven't done so already.
> 2. Pull (or fetch) from the remote repo -- remember to select the correct remote repo when you do.
>
> **CLI**
>
> e.g., `git pull backup master`
>
> **Sourcetree**
>
> Similar to before, but remember to choose the intended remote to pull from.

**At this point**: Now you can create you own remote and local copies of any repo on GitHub, and update your copy when there are new changes in the upstream repo.

**What's next**: [Tour 4: Using the Revision History of a Repo](https://se-education.org/se-book/gitAndGithub/trail/usingRevisionHistory/)

Tour 4: Using the Revision History of a Repo

**Destination**: To be able to make use of the revision history stored by Git.

**Motivation**: Having put in effort to record the revision history of the working folder, it only makes sense that we use the revision history to our benefit. For example, to be able to answer questions such as "What did I change in this file since last Monday?"

**Lesson plan**:

It is useful to be able to **visualise the commits timeline, aka the *revision graph*.**

**[T4L1. Examining the Revision History](#t4l1-examining-the-revision-history)** covers that part.

It is also useful to be able to **see what changes were included in a specific commit**.

**[T4L2. Examining a Commit](#t4l2-examining-a-commit)** covers that part.

When working with many commits, it helps to **tag specific commits with custom names** so they’re easier to refer to later.

**[T4L3. Tagging Commits](#t4l3-tagging-commits)** covers that part.

Git can tell you **the net effect of changes between two points of history**.

**[T4L4. Comparing Points of History](#t4l4-comparing-points-of-history)** covers that part.

Another useful feature of revision control is to be able to **view the working directory as it was at a specific point in history, by *checking out*** a commit created at that point.

**[T4L5. Traversing to a Specific Commit](#t4l5-traversing-to-a-specific-commit)** covers that part.

Git can also ***reset* the revision history to a specific point** so that you can start over from that point.

**[T4L6. Rewriting History to Start Over](#t4l6-rewriting-history-to-start-over)** covers that part.

Git can add a new commit to **reverse the changes done in a specific past commit**, called *reverting* a commit.

**[T4L7. Reverting a Specific Commit](#t4l7-reverting-a-specific-commit)** covers that part.

### T4L1. Examining the Revision History

It is useful to be able to **visualise the commits timeline, aka the *revision graph*.**

This lesson covers that part.

**The Git data model consists of two types of entities: **[objects]** and **[refs]**** (short for *references*). In this lesson, you will encounter examples of both.

**A Git **[revision graph]** is visualisation of a repo's revision history**, contains examples of both objects and refs. First, let us learn to work with simpler revision graphs consisting of one branch, such as the one given below.

C3

|

C2

|

C1

**Nodes in the revision graph represent commits.**

- **A commit is one of four main types of Git **[objects]**** (*blobs*, *trees*, and *annotated tags* are the other three, to be covered later).
- **A commit identified by its **[SHA]** value**. A SHA (Secure Hash Algorithm) value is a unique identifier generated by Git to represent each commit. It is produced by using SHA-1 (i.e., one of the algorithms in the SHA family of cryptographic hash functions) on the entire content of the commit. It's a 40-character hexadecimal string (e.g., `f761ea63738a67258628e9e54095b88ea67d95e2`) that acts like a fingerprint, ensuring that every commit can be referenced unambiguously.
- A commit is a full snapshot of the working directory, constructed based on the previous commit, and the changes staged. **The previous commit a commit is based on is called the **[parent commit]**** (some commits can have multiple parent commits -- we’ll cover that later).

**Edges in the revision graph represent links between a commit and its parent commit(s)** In some revision graph visualisations, you might see arrows (instead of lines) showing how each commit points to its parent commit.

C3

↓

C2

↓

C1

**Git uses refs to name and keep track of various points in a repository’s history.** These refs are essentially 'named-pointers' that can serve as bookmarks to reach a certain point in the revision graph using the ref name.

C3**[master]** ←**[HEAD]**

|

C2

|

C1

In the revision graph above, there are two refs **[master]** and  ←**[HEAD]** .

- **[master]** is a **[branch ref]** . A branch points to the latest commit on a branch (in this visualisation, the commit shown alongside the ref is the one it points to i.e., `C3`). **When you create a new commit, the ref of the current *(the currently active branch)* branch moves to the new commit.**
- ←**[HEAD]** is a special ref. Normally, it points to the current branch (in this example, it is pointing to the `master` branch), and moves together with the branch ref.

C3**[master]** ←**[HEAD]** **[origin/master]**

|

C2

|

C1

In the revision graph above you see a third type of ref (**[origin/master]** ). This is a **[remote-tracking branch]** ref that represents the state of a corresponding branch in a remote repository (if you previously set up the branch to 'track' a remote branch). In this example, the `master` branch in the remote `origin` is also at the commit `C3` (which means you have not created new commits after you pushed to the remote).

If you now create a new commit `C4`, the state of the revision graph will be as follows:

C4**[master]** ←**[HEAD]**

|

C3**[origin/master]**

|

C2

|

C1

Explanation: When you create `C4`, the current branch `master` moves to `C4`, and `HEAD` moves along with it. However, the `master` branch in the remote `origin` remains at `C3` (because you have not pushed `C4` yet). The `origin/master` ref will move to `C4` after you push your repo to the remote again.

**[HANDS-ON: View the revision graph]**

> [!important] Important
> **Use Git features to examine the revision graph of a simple repo.** For this, use a repo with just a few commits and only one branch for this hands-on practical.
>
> **CLI**
>
> **1** **First, use a simple `git log`** to view the list of commits.
>
> ```bash
> git log
> ```
>
> **⤷**
>
> ```bash
> commit f761ea63738a... (HEAD -> master, origin/master)
> Author: ... <...@...>
> Date:   Sat ...
>
>     Add colours.txt, shapes.txt
>
> commit 2bedace69990...
> Author: ... <...@...>
> Date:   Sat ...
>
>     Add figs to fruits.txt
>
> commit d5f91de5f0b5...
> Author: ... <...@...>
> Date:   Fri ...
>
>     Add fruits.txt
> ```
>
> For comparison, given below the visual representation of the same revision graph. As you can see, the `log` output shows the refs slightly differently, but it is not hard to see what they mean.
>
> C3**[master]** ←**[HEAD]** **[origin/master]** Add colours.txt, shapes.txt
>
> |
>
> C2Add figs to fruits.txt
>
> |
>
> C1Add fruits.txt
>
> > [!info] ****SIDEBAR: Working with the 'less' pager****
> > **Some Git commands — such as `git log`— may show their output through a **[pager]** .** A pager is a program that lets you view long text one screen at a time, so you don’t miss anything that scrolls off the top. For example, the output of `git log` command will temporarily hide the current content of the terminal, and enter the pager view that shows output one screen at a time. When you exit the pager, the `git log` output will disappear from view, and the previous content of the pager will reappear.
> >
> > ```
> > command 1
> > output 1
> >
> > git log
> > ```
> >
> > →
> >
> > ```
> > commit f761ea63738a...
> > Author: ... <...@...>
> > Date:   Sat ...
> >
> >     Add colours.txt
> > ```
> >
> > **By default, Git uses a pager called [less](https://en.wikipedia.org/wiki/Less_(Unix))**. Given below are some useful commands you can use inside the less pager.
> >
> > | Command | Description |
> > | --- | --- |
> > | `q` | Quit `less` and return to the terminal |
> > | `↓` or `j` | Move down one line |
> > | `↑` or `k` | Move up one line |
> > | `Space` | Move down one screen |
> > | `b` | Move up one screen |
> > | `G` | Go to the end of the content |
> > | `g` | Go to the beginning of the content |
> > | `/pattern` | Search forward for *pattern* (e.g., `/fix`) |
> > | `n` | Repeat the last search (forward) |
> > | `N` | Repeat the last search (backward) |
> > | `h` | Show help screen with all `less` commands |
> >
> > **If you’d rather see the output directly**, without using a pager, you can add the --no-pager flag to the command e.g.,
> >
> > ```bash
> > git --no-pager log
> > ```
> >
> > It is possible to ask Git to not use less at all, use a different pager, or fine-tune how less is used. For example, **you can reduce Git's use of the pager** (recommended), using the following command:
> >
> > ```bash
> > git config --global core.pager "less -FRX"
> > ```
> >
> > Explanation:
> >
> > - `-F` : Quit if the output fits on one screen (don’t show pager unnecessarily)
> > - `-R` : Show raw control characters (for coloured Git output)
> > - `-X` : Keep content visible after quitting the pager (so output stays on the terminal)
>
> **2** **Use the `--oneline` flag to get a more concise view.** Note how the commit SHA has been truncated to first seven characters (first seven characters of a commit SHA is enough for Git to identify a commit).
>
> ```bash
> git log --oneline
> ```
>
> **⤷**
>
> ```bash
> f761ea6 (HEAD -> master, origin/master) Add colours.txt, shapes.txt
> 2bedace Add figs to fruits.txt
> d5f91de Add fruits.txt
> ```
>
> **3** **The `--graph` flag makes the result closer to a graphical revision graph**. Note the `*` that indicates a node in a revision graph.
>
> ```bash
> git log --oneline --graph
> ```
>
> **⤷**
>
> ```bash
> * f761ea6 (HEAD -> master, origin/master) Add colours.txt, shapes.txt
> * 2bedace Add figs to fruits.txt
> * d5f91de Add fruits.txt
> ```
>
> The `--graph` option is more useful when examining a more complicated revision graph consisting of multiple parallel branches.
>
> **Sourcetree**
>
> Click the `History` to see the revision graph.
>
> - In some versions of Sourcetree, the `HEAD` ref may not be shown -- it is implied that the `HEAD` ref is pointing to the same commit the currently active branch ref is pointing.
> - If the remote-tracking branch ref (e.g., `origin/master`) is not showing up, you may need to enable the `Show Remote Branches` option.
>
> ![sourcetreeShowSimpleGraph](assets/gitAndGithub/sourcetreeShowSimpleGraph.png)
>
> **Observe how the revision graph changes** as you add a commit, and push that commit to the remote repo.
>
> For example, we can update the `fruits.txt` in the `things` repo as follows, and commit it with the message `Update fruits list`.
>
> fruits.txt
>
> ```
> apples
> bananas
> cherries
> dragon fruits
> elderberries
> figs
> ```
>
> →
> [update file as...]
>
> fruits.txt
>
> ```
> apples, apricots
> bananas
> blueberries
> cherries
> dragon fruits
> figs
> ```
>
> **CLI**
>
> After creating the new commit, the output of `git log --oneline --decorate` should be of the form:
>
> ```
> e60deae (HEAD -> master) Update fruits list
> f761ea6 (origin/master) Add colours.txt, shapes.txt
> 2bedace Add figs to fruits.txt
> d5f91de Add fruits.txt
> ```
>
> After pushing the new commit to the remote, the remote-tracking branch ref should move to the new commit:
>
> ```
> e60deae (HEAD -> master, origin/master) Update fruits list
> f761ea6 Add colours.txt, shapes.txt
> 2bedace Add figs to fruits.txt
> d5f91de Add fruits.txt
> ```
>
> **Sourcetree**
>
> After creating the new commit, the branch ref (`master`) will move to the new commit, but the remote-tracking branch ref (`origin/master`) will remain at the previous commit. Sourcetree will also indicate that your local branch is *1 commit ahead* (i.e., has one more commit than) the remote-tracking branch.
>
> ![sourcetreeBeforePushing](assets/gitAndGithub/sourcetreeBeforePushing.png)
>
> After pushing the new commit to the remote, the remote-tracking branch ref should move to the new commit:
>
> ![sourcetreeAfterPushing](assets/gitAndGithub/sourcetreeAfterPushing.png)
>
> **done!**

### T4L2. Examining a Commit

It is also useful to be able to **see what changes were included in a specific commit**.

This lesson covers that part.

**When you examine a commit, normally what you see is the 'changes since the previous commit'.** This should not be interpreted as Git commits contain only the changes. As you recall, a Git commit contains a full snapshot of the working directory. However, tools used to examine commits show only the changes, as that is the more informative part.

**Git shows changes included in a commit by *dynamically calculating* the difference** between the snapshots stored in the target commit and the parent commit. This is because Git commits stores snapshots of the working directory, not changes themselves.

**To address a specific commit, you can use its SHA** (e.g., `e60deaeb2964bf2ebc907b7416efc890c9d4914b`). In fact, just the first few characters of the SHA is enough to uniquely address a commit (e.g., `e60deae`), provided the partial SHA is long enough uniquely identify the commit (i.e., only one commit has that partial SHA).
**Naturally, a commit can be addressed using any ref pointing to it** too (e.g., `HEAD`, `master`).
**Another related technique is to use the `<ref>~<n>` notation** (e.g., `HEAD~1`) to address the commit that is `n` commits prior to the commit pointed by `<ref>` i.e., "start with the commit pointed by `<ref>` and go back `n` commits".

A further shortcut of this notation is to use `HEAD~`, `HEAD~~`, `HEAD~~~`, ... to mean `HEAD~1`, `HEAD~2`, `HEAD~3` etc.

C3**[master]** ←**[HEAD]** This commit can be addressed as `HEAD` or `master`

|

C2Can be addressed as `HEAD~1` or `master~1` or `HEAD~` or `master~`

|

C1Can be addressed as `HEAD~2` or `master~2`

**Git uses the **[diff]** format to show file changes in a commit.** The diff format was originally developed for Unix, later extended with headers and metadata to show changes between file versions and commits. Here is an example diff showing the changes to a file.

```diff
diff --git a/fruits.txt b/fruits.txt
index 7d0a594..f84d1c9 100644
--- a/fruits.txt
+++ b/fruits.txt
@@ -1,6 +1,6 @@
-apples
+apples, apricots
 bananas
 cherries
 dragon fruits
-elderberries
 figs
@@ -20,2 +20,3 @@
 oranges
+pears
 raisins
diff --git a/colours.txt b/colours.txt
new file mode 100644
index 0000000..55c8449
--- /dev/null
+++ b/colours.txt
@@ -0,0 +1 @@
+a file for colours
```

A Git diff can consist of multiple **[file diffs]** , one for each changed file. Each file diff can contain one or more **[hunk]** i.e., a localised group of changes within the file — including lines added, removed, or left unchanged (included for context).

Given below is how the above diff is divided into its components:

All changes in the commit:

File diff for `fruits.txt`:

```diff
diff --git a/fruits.txt b/fruits.txt
index 7d0a594..f84d1c9 100644
--- a/fruits.txt
+++ b/fruits.txt
```

Hunk 1:

```diff
@@ -1,6 +1,6 @@
-apples
+apples, apricots
 bananas
 cherries
 dragon fruits
-elderberries
 figs
```

Hunk 2:

```diff
@@ -20,2 +20,3 @@
 oranges
+pears
 raisins
```

File diff for `colours.txt`:

```diff
diff --git a/colours.txt b/colours.txt
new file mode 100644
index 0000000..55c8449
--- /dev/null
+++ b/colours.txt
```

Hunk 1:

```diff
@@ -0,0 +1 @@
+a file for colours
```

Here is an explanation of the diff:

| **Part of Diff** | **Explanation** |
| --- | --- |
| `diff --git a/fruits.txt b/fruits.txt` | The diff header, indicating that it is comparing the file `fruits.txt` between two versions: the old (`a/`) and new (`b/`). |
| `index 7d0a594..f84d1c9 100644` | Shows the SHA of the *file* (not the commit) *(just like Git uses a SHA to identify a commit, it uses SHA values to identify binary objects such as files)* before and after the change, and the file mode (`100` means a regular file, `644` are file permission indicators). |
| `--- a/fruits.txt`<br>`+++ b/fruits.txt` | Marks the old version of the file (`a/fruits.txt`) and the new version of the file (`b/fruits.txt`). |
| `@@ -1,6 +1,6 @@` | This **[hunk header]** shows that lines 1-6 (i.e., starting at line `1`, showing `6` lines) in the old file were compared with lines 1–6 in the new file. |
| `-apples`<br>`+apples, apricots` | Removed line `apples` and added line `apples, apricots`. |
| ` bananas`<br>`cherries`<br>`dragon fruits` | Unchanged lines, shown for context. |
| `-elderberries` | Removed line: `elderberries`. |
| ` figs` | Unchanged line, shown for context. |
| `@@ -20,2 +20,3 @@` | Hunk header showing that lines 20-21 in the old file were compared with lines 20–22 in the new file. |
| `oranges`<br>`+pears`<br>`raisins` | Unchanged line.<br>Added line: `pears`.<br>Unchanged line. |
| `diff --git a/colours.txt b/colours.txt` | The usual diff header, indicates that Git is comparing two versions of the file `colours.txt`: one before and one after the change. |
| `new file mode 100644` | This is a new file being added. `100644` means it’s a normal, non-executable file with standard read/write permissions. |
| `index 0000000..55c8449` | The usual SHA hashes for the two versions of the file. ==`0000000` indicates the file did not exist before.== |
| `--- /dev/null`<br>`+++ b/colours.txt` | Refers to the "old" version of the file (==`/dev/null` means it didn’t exist before)==, and the new version. |
| `@@ -0,0 +1 @@` | Hunk header, saying: “0 lines in the old file were replaced with 1 line in the new file, starting at line 1.” |
| `+a file for colours` | Added line |

Points to note:

- `+` indicates a line being added. `-` indicates a line being deleted.
- Editing a line is seen as deleting the original line and adding the new line.

**[HANDS-ON: View specific commits]**

> [!important] Important
> **View contents of specific commits** in a repo (e.g., the `things` repo):
>
> **CLI**
>
> **1** **Locate the commits to view**, using the revision graph.
>
> ```bash
> git log --oneline --decorate
> ```
>
> **⤷**
>
> ```bash
>  e60deae (HEAD -> master, origin/master) Update fruits list
>  f761ea6 Add colours.txt, shapes.txt
>  2bedace Add figs to fruits.txt
>  d5f91de Add fruits.txt
> ```
>
> **2** **Use the `git show` command to view specific commits**.
>
> ```bash
> git show  # shows the latest commit
> ```
>
> **⤷**
>
> ```diff
> commit e60deaeb2964bf2ebc907b7416efc890c9d4914b (HEAD -> master, origin/master)
> Author: damithc <...@...>
> Date:   Sat Jun ...
>
>     Update fruits list
>
> diff --git a/fruits.txt b/fruits.txt
> index 7d0a594..6d502c3 100644
> --- a/fruits.txt
> +++ b/fruits.txt
> @@ -1,6 +1,6 @@
> -apples
> +apples, apricots
>  bananas
> +blueberries
>  cherries
>  dragon fruits
> -elderberries
>  figs
> ```
>
> To view the parent commit of the latest commit, you can use any of these commands:
>
> ```bash
> git show HEAD~1
> git show master~1
> git show e60deae  # first few characters of the SHA
> git show e60deae.....  # run git log to find the full SHA and specify the full SHA
> ```
>
> To view the one two commits prior to the latest commit, you can use `git show HEAD~2` etc.
>
> **Sourcetree**
>
> Click on the commit. The remaining panels (indicated in the image below) will be populated with the details of the commit.
>
> ![sourcetreeViewCommitInfo](assets/gitAndGithub/sourcetreeViewCommitInfo.png)
>
> **done!**

> [!success] ****PRO-TIP: Use Git Aliases to Work Faster****
> **The Git **[alias]** feature allows you to create custom shortcuts for frequently used Git commands.** This saves time and reduces typing, especially for long or complex commands. Once an alias is defined, you can use the alias just like any other Git command e.g., use `git lod` as an alias for `git log --oneline --decorate`.
>
> **To define a global git alias, you can use the `git config --global alias.<alias> "command"` command.** e.g.,
>
> ```bash
> git config --global alias.lod "log --oneline --graph --decorate"
> ```
>
> **You can also create shell-level aliases using your shell configuration (e.g., `.bashrc`, `.zshrc`) to make even shorter aliases.** This lets you create shortcuts for any command, including Git commands, and even combine them with other tools. e.g., instead of the Git alias `git lod`, you can define a shorter shell-level alias `glod`.
>
> **Windows + Git-Bash**
>
> **1. Locate your `.bash_profile` file** (likely to be in : `C:\Users\<YourName>\.bash_profile` -- if it doesn’t exist, create it.)
>
> **Windows + WSL (Ubuntu or other Linux distro)**
>
> **1. Locate your shell's config file e.g., `.bashrc` or `.zshrc`** (likely to be in your `~` folder)
>
> **MacOS | Linux**
>
> **1. Locate your shell's config file e.g., `.bashrc` or `.zshrc`** (likely to be in your `~` folder)
>
> > [!tip] Tip
> > [Oh-My-Zsh for Zsh terminal](https://ohmyz.sh) supports a [Git plugin](https://github.com/ohmyzsh/ohmyzsh/tree/master/plugins/git) that adds a wide array of Git command aliases to your terminal.
>
> **2. Add aliases to that file:**
>
> ```bash
> alias gs='git status'
> alias glod='git log --oneline --graph --decorate'
> ```
>
> **3. Apply changes** by running the command `source ~/.zshrc` or `source ~/.bash_profile` or `source ~/.bashrc`, depending on which file you put the aliases in.

### T4L3. Tagging Commits

When working with many commits, it helps to **tag specific commits with custom names** so they’re easier to refer to later.

This lesson covers that part.

**Git lets you **[tag]** commits with names, making them easy to reference later.** This is useful when you want to mark specific commits -- such as releases or key milestones (e.g., `v1.0` or `v2.1`). Using tags to refer to commits is much more convenient than using SHA hashes. In the diagram below, **[v1.0]** and **[interim]** are tags.

C3**[master]** ←**[HEAD]** **[interim]** Update list

|

C2**[v1.0]** Populate list

|

C1Add empty list

**A tag stays fixed to the commit.** Unlike branch refs or `HEAD`, tags do not move automatically as new commits are made. As you see below, after adding a new commit, tags stay in the previous commits while **[master]** ←**[HEAD]** have moved to the new commit.

C4**[master]** ←**[HEAD]** Trim the list

|

C3**[interim]** Update list

|

C2**[v1.0]** Populate list

|

C1Add empty list

**Git supports two kinds of tags:**

1. **A **[lightweight tag]**** is just a ref that points directly to a commit, like a branch that doesn’t move.
2. **An **[annotated tag]**** is a full Git object that stores a reference to a commit along with metadata such as the tagger’s name, date, and a message.

**Annotated tags are generally preferred for versioning and public releases,** while lightweight tags are often used for less formal purposes, such as marking a commit for your own reference.

**[HANDS-ON: Adding tags]**

> [!important] Important
> **0** **Preparation: fork and clone the [samplerepo-preferences](https://github.com/se-edu/samplerepo-preferences).** Use the cloned repo on your computer for the following steps.
>
> **CLI**
>
> **1** **Add a lightweight tag to the current commit** as `v1.0`:
>
> ```bash
> git tag v1.0
> ```
>
> **2** **Verify the tag was added.**
> To view tags:
>
> ```bash
> git tag
> ```
>
> **⤷**
>
> ```bash
> v1.0
> ```
>
> To view tags in the context of the revision graph:
>
> ```bash
> git log --oneline --decorate
> ```
>
> **⤷**
>
> ```bash
> 507bb74 (HEAD -> master, tag: v1.0, origin/master, origin/HEAD) Add donuts
> de97f08 Add cake
> 5e6733a Add bananas
> 3398df7 Add food.txt
> ```
>
> **3** **Use the tag to refer to the commit** e.g., `git show v1.0` should show the changes in the tagged commit.
>
> **4** **Add an annotated tag to an earlier commit**. The example below adds a tag `v0.9` to the commit `HEAD~2` with the message `First beta release`. The `-a` switch tells Git this is an annotated tag.
>
> ```bash
> git tag -a v0.9  HEAD~2 -m "First beta release"
> ```
>
> **5** **Check the new annotated tag**. While both types of tags appear similarly in the revision graph, the `show` command on an annotated tag will show the details of the tag and the details of the commit it points to.
>
> ```bash
> git show v0.9
> ```
>
> **⤷**
>
> ```bash
> tag v0.9
> Tagger: ... <...@...>
> Date:   Sun Jun ...
>
> First beta release
>
> commit ....999087124af... (tag: v0.9)
> Author: ... <...@...>
> Date:   Sat Jun ...
>
>     Add figs to fruits.txt
>
> diff --git a/fruits.txt b/fruits.txt
> index a8a0a01..7d0a594 100644
> # rest of the diff goes here
> ```
>
> **Sourcetree**
>
> Right-click on the commit (in the graphical revision graph) you want to tag and choose `Tag…`.
>
> Specify the tag name e.g., `v1.0` and click `Add Tag`.
>
> Configure tag properties in the next dialog and press `Add`. For example, you can choose whether to make it a lightweight tag or an annotated tag (default).
>
> ![sourcetreeAddTag](assets/gitAndGithub/sourcetreeAddTag.png)
>
> Tags will appear as labels in the revision graph, as seen below. To see the details of an annotated tag, you need to use the menu indicated in the screenshot.
>
> ![sourcetreeSeeTagDetails](assets/gitAndGithub/sourcetreeSeeTagDetails.png)
>
> **done!**

**If you need to change what a tag points to, you must delete the old one and create a new tag with the same name.** This is because tags are designed to be fixed references to a specific commit, and there is no built-in mechanism to 'move' a tag.

**[HANDS-ON: Deleting/moving tags]**

> [!important] Important
> **Move the `v1.0` tag to the commit `HEAD~1`**, by deleting it first and creating it again at the destination commit.
>
> **CLI**
>
> **Delete the previous `v1.0` tag** by using the `-d` switch. Add it again to the other commit, as before.
>
> ```bash
> git tag -d v1.0
> git tag v1.0 HEAD~1
> ```
>
> **Sourcetree**
>
> The same dialog used to add a tag can be used to delete and even move a tag. Note that the 'moving' here translates to deleting and re-adding behind the scene.
>
> ![sourcetreeMoveTag](assets/gitAndGithub/sourcetreeMoveTag.png)
>
> **done!**

> [!warning] Warning
> **Tags are different from commit messages**, in purpose and in form. A commit message is a description of the commit that is *part of* the commit itself. A tag is a short name for a commit, which you can use to address a commit.

**Pushing commits to a remote does not push tags automatically.** You need to push tags specifically.

**[HANDS-ON: Pushing tags to a remote]**

> [!important] Important
> **Push tags you created earlier to the remote.**
>
> > [!info] Info
> > You can go to your remote on GitHub link `https://github.com/{USER}/{REPO}/tags` (e.g., `https://github.com/johndoe/samplerepo-prefrences/tags`) to verify the tag is present there.
> >
> > ![githubListTags](assets/gitAndGithub/githubListTags.png)
> >
> > Note how GitHub assumes these tags are meant as releases, and automatically provides zip and tar.gz archives of the repo (as at that tag).
>
> **CLI**
>
> **1** **Push a specific tag in the local repo to the remote** (e.g., `v1.0`) using the `git push <origin> <tag-name>` command.
>
> ```bash
> git push origin v1.0
> ```
>
> > [!tip] Tip
> > In addition to verifying the tag's presence via GitHub, you can also use the following command to list the tags presently in the remote.
> >
> > ```bash
> > git ls-remote --tags origin
> > ```
>
> **2** **Delete a tag in the remote**, using the `git push --delete <remote> <tag-name>` command.
>
> ```bash
> git push --delete origin v1.0
> ```
>
> **3** **Push all tags to the remote repo**, using the `git push <remote> --tags` command.
>
> ```bash
> git push origin --tags
> ```
>
> **Sourcetree**
>
> To push a specific tag, use the following menu:
>
> ![sourcetreePushTag](assets/gitAndGithub/sourcetreePushTag.png)
>
> To push all tags, you can tick the `Push all tags` option when pushing commits:
>
> ![sourcetreePushAllTags](assets/gitAndGithub/sourcetreePushAllTags.png)
>
> **done!**

### T4L4. Comparing Points of History

Git can tell you **the net effect of changes between two points of history**.

This lesson covers that part.

**Git's **[diff]** feature can show you what changed between two points** in the revision history. Given below are some use cases.

**Usage 1: Examining changes in the working directory**

Example use case: To verify the next commit will include exactly what you intend it to include.

**[HANDS-ON: Examining staged and unstaged changes]**

> [!important] Important
> **Preparation** **For this, you can use the `things` repo** you created earlier. If you don't have it, you can clone a copy of a similar repo given [here](https://github.com/se-edu/samplerepo-things2).
>
> **1** **Do some changes to the working directory. Stage some (but not all) changes.** For example, you can run the following commands.
>
> ```bash
> echo -e "blue\nred\ngreen" >> colours.txt
> git add .  # a shortcut to stage all changes
> echo "no shapes added yet" >> shapes.txt
> ```
>
> **2** **Examine the staged and unstaged changes.**
>
> **CLI**
>
> **The `git diff` command shows unstaged changes** in the working directory (tracked files only). The output of the `diff` command, is a diff view (introduced in [this lesson](https://se-education.org/se-book/gitAndGithub/show/index.html)).
>
> ```bash
> git diff
> ```
>
> **⤷**
>
> ```diff
> diff --git a/shapes.txt b/shapes.txt
> index 5c2644b..949c676 100644
> --- a/shapes.txt
> +++ b/shapes.txt
> @@ -1 +1,2 @@
> a file for shapes
> +no shapes added yet!
> ```
>
> **The `git diff --staged` command shows the staged changes** (same as `git diff --cached`).
>
> ```bash
> git diff --staged
> ```
>
> **Sourcetree**
>
> Select the two commits: Click on one commit, and Ctrl-Click (or Cmd-Click) on the second commit. The changes between the two selected commits will appear in the other panels, as shown below:
>
> ![sourcetreeStagedAndUnstaged](assets/gitAndGithub/sourcetreeStagedAndUnstaged.png)
>
> **done!**

**Usage 2: Comparing two commits at different points of the revision graph**

Example use case: Suppose you’re trying to improve the performance of a piece of software by experimenting with different code tweaks. You commit after each change (as you should). After several commits, you now want to review the overall effect of all those changes on the code.

**[HANDS-ON: Comparing two commits]**

> [!important] Important
> **Compare two commits** in a repo (e.g., the `things` repo).
>
> **CLI**
>
> You can use the `git diff <commit1> <commit2>` command for this.
>
> - You may use any valid way to refer to commits (e.g., SHA, tag, HEAD~n etc.).
> - You may also use the `..` notation to specify the commit range too e.g., `0023cdd..fcd6199`, `HEAD~2..HEAD`
>
> ```bash
> git diff v0.9 HEAD
> ```
>
> **⤷**
>
> ```diff
> diff --git a/colours.txt b/colours.txt
> new file mode 100644
> index 0000000..55c8449
> --- /dev/null
> +++ b/colours.txt
> @@ -0,0 +1 @@
> +a file for colours
> # rest of the diff ...
> ```
>
> **Swap the commit order** in the command and see what happens.
>
> ```bash
> git diff HEAD v0.9
> ```
>
> **⤷**
>
> ```diff
> diff --git a/colours.txt b/colours.txt
> deleted file mode 100644
> index 55c8449..0000000
> --- a/colours.txt
> +++ /dev/null
> @@ -1 +0,0 @@
> -a file for colours
> # rest of the diff ...
> ```
>
> As you can see, the `diff` is *directional* i.e., `dif <commit1> <commit2>` shows what changes you need to do to go from the `<commit1>` to `<commit2>`. If you swap `<commit1>` and `<commit2>`, the output will change accordingly e.g., lines previously shown as 'added' will now be shown as 'deleted'.
>
> **Sourcetree**
>
> Select the two commits: Click on one commit, and Ctrl-Click (or Cmd-Click) on the second commit. The changes between the two selected commits will appear in the other panels, as shown below:
>
> ![sourcetreeCompareCommits](assets/gitAndGithub/sourcetreeCompareCommits.png)
>
> The same method can be used to compare the current state of the working directory (which might have uncommitted changes) to a point in the history.
>
> ![sourcetreeDiffCommitAndWorkingDir](assets/gitAndGithub/sourcetreeDiffCommitAndWorkingDir.png)
>
> **done!**

**Usage 3: Examining changes to a specific file**

Example use case: Similar to other use cases but when you are interested in a specific file only.

**[HANDS-ON: Examining changes to a specific file]**

> [!important] Important
> Examine the changes done to a file between two different points in the version history (including the working directory).
>
> **CLI**
>
> Add the `-- path/to/file` to a previous diff command to narrow the output to a specific file. Some examples:
>
> ```bash
> git diff -- fruits.txt               # unstaged changes to fruits.txt
> git diff --staged -- src/main.java   # staged changes to src/main.java
> git diff HEAD~2..HEAD -- fruits.txt  # changes to fruits.txt between commits
> ```
>
> **Sourcetree**
>
> Sourcetree UI shows changes to one file at a time by default; just click on the file to view changes to that file. To view changes to multiple files, Ctrl-Click (or Cmd-Click) on multiple files to select them.
>
> ![sourcetreeStagedAndUnstaged](assets/gitAndGithub/sourcetreeStagedAndUnstaged.png)
>
> **done!**

### T4L5. Traversing to a Specific Commit

Another useful feature of revision control is to be able to **view the working directory as it was at a specific point in history, by *checking out*** a commit created at that point.

This lesson covers that part.

Suppose you added a new feature to a software product, and while testing it, you noticed that another feature added two commits ago doesn’t handle a certain edge case correctly. Now you’re wondering: *did the new feature break the old one, or was it already broken?* Can you go back to the moment you committed the old feature and test it in isolation, and come back to the present after you found the answer? With Git, you can.

**To view the working directory at a specific point in history, you can **[check out]** a commit** created at that point.

**When you check out a commit, Git:**

1. **Updates your working directory to match the snapshot in that commit**, overwriting current files as needed.
2. **Moves the `HEAD` ref to that commit**, marking it as the current state you’re viewing.

C3**[master]** ←**[HEAD]**

|

C2

|

C1

→
[check out commit `C2`...]

C3**[master]**

|

C2←**[HEAD]** detached head!

|

C1

**Checking out a specific commit puts you in a **["detached `HEAD`"]** state**: i.e., the `HEAD` no longer points to a branch, but directly to a commit (see the above diagram for an example). This isn't a problem by itself, but any commits you make in this state *can* be lost, unless certain follow-up actions are taken. It is perfectly fine to be in a detached state if you are only examining the state of the working directory at that commit.

**To get out of a "detached HEAD" state, you can simply check out a branch**, which "re-attaches" `HEAD` to the branch you checked out.

C3**[master]**

|

C2←**[HEAD]** detached head!

|

C1

→
[check out `master`...]

C3**[master]** ←**[HEAD]** head re-attached!

|

C2

|

C1

**[HANDS-ON: Checking out some commits]**

> [!important] Important
> **Checkout a few commits in a local repo** (e.g., the `things` repo), while examining the working directory to verify that it matches the state when you created the corresponding commit:
>
> **CLI**
>
> **1** **Examine the revision tree**, to get your bearing first.
>
> ```bash
> git log --oneline --decorate
> ```
>
> **Tip:** Reminder: You can use aliases to reduce typing Git commands.
>
> **⤷**
>
> ```bash
> e60deae (HEAD -> master, origin/master) Update fruits list
> f761ea6 (tag: v1.0) Add colours.txt, shapes.txt
> 2bedace (tag: v0.9) Add figs to fruits.txt
> d5f91de Add fruits.txt
> ```
>
> **2** **Use the `checkout <commit-identifier>` command to check out a commit** other than the one currently pointed by `HEAD`. You can use any of the following methods:
>
> - `git checkout v1.0`: checks out the commit tagged `v1.0`
> - `git checkout 0023cdd`: checks out the commit with the hash `0023cdd`
> - `git checkout HEAD~2`: checks out the commit 2 commits behind the most recent commit.
>
> ```bash
> git checkout HEAD~2
> ```
>
> **⤷**
>
> ```bash
> Note: switching to 'HEAD~2'.
>
> You are in 'detached HEAD' state.
> # rest of the warning about the detached head ...
>
> HEAD is now at 2bedace Add figs to fruits.txt
> ```
>
> **3** **Verify `HEAD` and the working directory have updated** as expected.
>
> - `HEAD` should now be pointing at the target commit
> - The working directory should match the state it was in at that commit (e.g., files added after that commit -- such as `shapes.txt` should not be in the folder).
>
> ```bash
> git log --one-line --decorate
> ```
>
> **⤷**
>
> ```bash
> 2bedace (HEAD, tag: v0.9) Add figs to fruits.txt
> d5f91de Add fruits.txt
> ```
>
> `HEAD` is indeed pointing at the target commit.
>
> But note how the output does not show commits you added *after* the checked-out commit.
>
> > [!info] Info
> > **The `--all` switch tells `git log` to show commits from *all* refs**, not just those reachable from the current `HEAD`. This includes commits from other branches, tags, and remotes.
>
> ```bash
> git log --one-line --decorate --all
> ```
>
> **⤷**
>
> ```bash
> e60deae (origin/master, master) Update fruits list
> f761ea6 (tag: v1.0) Add colours.txt, shapes.txt
> 2bedace (HEAD, tag: v0.9) Add figs to fruits.txt
> d5f91de Add fruits.txt
> ```
>
> **4** **Go back to the latest commit** by checking out the `master` branch again.
>
> ```bash
> git checkout master
> ```
>
> **Sourcetree**
>
> In the revision graph, double-click the commit you want to check out, or right-click on that commit and choose `Checkout...`.
>
> ![sourcetreeCheckoutMenu](assets/gitAndGithub/sourcetreeCheckoutMenu.png)
>
> Click `OK` to the warning about ‘detached HEAD’ (similar to below).
>
> ![sourcetreeDetachedHeadWarning](assets/gitAndGithub/sourcetreeDetachedHeadWarning.png)
>
> The specified commit is now loaded onto the working folder, as indicated by the `HEAD` label.
>
> ![sourcetreeHeadMoved](assets/gitAndGithub/sourcetreeHeadMoved.png)
>
> To go back to the latest commit on the `master` branch, double-click the `master` branch.
>
> ![sourcetreeMasterBranch](assets/gitAndGithub/sourcetreeMasterBranch.png)
>
> > [!info] Info
> > If you check out a commit that comes before the commit in which you added a certain file (e.g., `temp.txt`) to the `.gitignore` file, and if the `.gitignore` file is version controlled as well, Git will now show it under ‘unstaged modifications’ because at that point *(the point of time at which the currently checked out commit was created)* Git hasn’t been told to ignore that file yet.
>
> **done!**

**If there are uncommitted changes in the working directory, Git proceeds with a checkout *only* if it can preserve those changes**.

- Example 1: There is a new file in the working directory that is not committed yet. → Git will proceed with the checkout and will keep the uncommitted file as well.
- Example 2: There is an uncommitted change to a file that conflicts with the version of that file in the commit you wish to check out. → Git will abort the checkout, and the repo will remain in the current commit.

**The Git **[stash]** feature temporarily set aside uncommitted changes** you’ve made (in your working directory and staging area), without committing them. This is useful when you’re in the middle of some work, but need to switch to another state (e.g., checkout a previous commit), and your current changes are not yet ready to be committed or discarded. You can later reapply the stashed changes when you’re ready to resume that work.

> [!note] DETOUR: **Stashing Uncommitted Changes Temporarily**
> For basic usage, you can use the following two commands:
>
> - `git stash`: Stash staged and unstaged changes
> - `git stash pop`: Reapplies the latest stashed changes and removes it from the stash list.
>
> #### RESOURCES
>
> - **A more detailed explanation of stashing:** [https://www.atlassian.com/git/tutorials/saving-changes/git-stash](https://www.atlassian.com/git/tutorials/saving-changes/git-stash)
> - **A video explanation:**

> [!note] DETOUR: **Dealing with Uncommitted Confilicting Changes at a Checkout**
> **To proceed with a checkout when there are conflicting uncommitted changes in the working directory**, there are several options:
>
> - **Commit the changes**.
> - **Stash the changes**.
> - **Discard the changes**.

### T4L6. Rewriting History to Start Over

Git can also ***reset* the revision history to a specific point** so that you can start over from that point.

This lesson covers that part.

Suppose you realise your last few commits have gone in the wrong direction, and you want to go back to an earlier commit and continue from there — as if the “bad” commits never happened. Git’s *reset* feature can help you do that.

**Git **[reset]** moves the **[tip *(The most recent commit in the branch i.e., the commit at which the branch ref is pointing)*]** of the current branch to a specific commit**, optionally adjusting your staged and unstaged changes to match. **This effectively rewrites the branch's history** by discarding any commits that came after that point.

Resetting is different from the *checkout* feature:

- Reset: Lets you start over from a past state. It rewrites history by moving the branch ref to a new location.
- Checkout: Lets you explore a past state *without* rewriting history. It just moves the `HEAD` ref.

C3**[master]** ←**[HEAD]** (original *tip* of the branch)

|

C2

|

C1

→
[reset to `C2`...]

C3commit no longer in the `master` branch!

|

C2**[master]** ←**[HEAD]** (the new *tip*)

|

C1

**There are three types of resets: soft, mixed, hard.** All three moves the branch pointer to a new commit but they vary based on what happens to the staging area and the working directory.

- **[soft reset]** : Moves the cumulative changes from the discarded commits in to the staging area, waiting to be committed again. Any staged and unstaged changes that existed before the reset will remain untouched.
- **[mixed reset]** : Cumulative changes from the discarded commits, and any existing staged changes, are moved into the working directory.
- **[hard reset]** : All staged and unstaged changes are discarded. Both the working directory and the staging area are aligned with the target commit (as if no changes were done after that commit).

**[HANDS-ON: Resetting to past commits]**

> [!important] Important
> **1** **First, set the stage** as follows (e.g., in the `things` repo):
>
> i) Add four commits that are supposedly 'bad' commits.
>
> ii) Do a 'bad' change to one file and stage it.
>
> iii) Do a 'bad' change to another file, but don't stage it.
>
> B4**[master]** ←**[HEAD]** Add incorrect.txt
>
> |
>
> B3Incorrectly update fruits.txt
>
> |
>
> B2Incorrectly update shapes.txt
>
> |
>
> B1Incorrectly update colours.txt
>
> |
>
> C4Update fruits list
>
> |
>
> **Tip:** The following commands can be used to add commits `B1`-`B4`:
>
> ```bash
> echo "bad colour" >> colours.txt
> git commit -am "Incorrectly update colours.txt"
>
> echo "bad shape" >> shapes.txt
> git commit -am "Incorrectly update shapes.txt"
>
> echo "bad fruit" >> fruits.txt
> git commit -am "Incorrectly update fruits.txt"
>
> echo "bad line" >> incorrect.txt
> git add incorrect.txt
> git commit -m "Add incorrect.txt"
>
> echo "another bad colour" >> colours.txt
> git add colours.txt
>
> echo "another bad shape" >> shapes.txt
> ```
>
> Now we have some 'bad' commits and some 'bad' changes in both the staging area and the working directory. Let's use the reset feature to get rid of all of them, but do it in three steps so that you can learn all three types of resets.
>
> **2** **Do a *soft* reset to `B2`** (i.e., discard last two commits). Verify,
>
> - the `master` branch is now pointing at `B2`, and,
> - the changes that were in the discarded commits (i.e., `B3`and `B4`) are now in the staging area.
>
> **CLI**
>
> Use the `git reset --soft <commit>` command to do a soft reset.
>
> ```bash
> git reset --soft HEAD~2
> ```
>
> You can run the following commands to verify the current status of the repo is as expected.
>
> ```bash
> git status                    # check overall status
> git log --oneline --decorate  # check the branch tip
> git diff                      # check unstaged changes
> git diff --staged             # check staged changes
> ```
>
> **Sourcetree**
>
> Right-click on the commit that you want to reset to, and choose `Reset <branch-name> to this commit` option.
>
> ![sourcetreeResetBranchToCommit](assets/gitAndGithub/sourcetreeResetBranchToCommit.png)
>
> In the next dialog, choose `Soft - keep all local changes`.
>
> ![sourcetreeResetDialog](assets/gitAndGithub/sourcetreeResetDialog.png)
>
> **3** **Do a *mixed* reset to commit `B1`**. Verify,
>
> - the `master` branch is now pointing at `B1`.
> - the staging area is empty.
> - the accumulated changes from all three discarded commits (including those from the previous soft reset) are now appearing as unstaged changes in the working directory. Note how `incorrect.txt` appears as an 'untracked' file -- this is because unstaging a change of type 'add file' results in an untracked file.
>
> **CLI**
>
> Use the `git --mixed reset <commit>` command to do a mixed reset. The `--mixed` flag is the default, and can be omitted.
>
> ```bash
> git reset HEAD~1
> ```
>
> Verify the repo status, as before.
>
> **Sourcetree**
>
> Similar to the previous reset, but choose the `Mixed - keep working copy but reset index` option in the reset dialog.
>
> ![sourcetreeResetDialogMixed](assets/gitAndGithub/sourcetreeResetDialogMixed.png)
>
> **4** **Do a *hard* reset to commit `C4`**. Verify,
>
> - the `master` branch is now pointing at `C4` i.e., all 'bad' commits are gone.
> - the staging area is empty.
> - there are no unstaged changes (except for the untracked files `incorrect.txt` -- Git leaves untracked files alone, as untracked files are not meant to be under Git's control).
>
> **CLI**
>
> Use the `git --hard reset <commit>` command.
>
> ```bash
> git reset --hard HEAD~1
> ```
>
> Verify the repo status, as before.
>
> **Sourcetree**
>
> Similar to the previous reset, but choose the `Hard - discard all working copy changes` option.
>
> **done!**

**Rewriting history can cause your local repo to **[diverge]** from its remote counterpart.** For example, if you discard earlier commits and create new ones in their place, and you’ve already pushed the original commits to a remote repository, your local branch history will no longer match the corresponding remote branch. Git refers to this as a diverged history.

To protect the integrity of the remote, Git will reject attempts to push a diverged branch using a normal push. If you want **to *overwrite* the remote history with your local version, you must perform a **[force push]**** .

**[HANDS-ON: Force-push commits]**

> [!important] Important
> **Preparation** **Choose a local-remote repo pair under your control** e.g., the `things` repo from [Tour 2: Backing up a Repo on the Cloud](https://se-education.org/se-book/gitAndGithub/trail/backingUpOnCloud/).
>
> **1** **Rewrite the last commit**: Reset the current branch back by one commit, and add a new commit.
>
> For example, you can use the following commands.
>
> ```bash
> git reset --hard HEAD~1
> echo "water" >> drinks.txt
> git add .
> git commit -m "Add drinks.txt"
> ```
>
> **2** **Observe how the local branch is diverged**.
>
> ```bash
> git log --oneline --graph --all
> ```
>
> **⤷**
>
> ```bash
> * fc1d04e (HEAD -> master) Add drinks.txt
> | * e60deae (upstream/master, origin/master) Update fruits list
> |/
> * f761ea6 (tag: v1.0) Add colours.txt, shapes.txt
> * 2bedace (tag: v0.9) Add figs to fruits.txt
> * d5f91de Add fruits.txt
> ```
>
> **3** **Attempt to push to the remote.** Observe Git rejects the push.
>
> ```bash
> git push origin master
> ```
>
> **⤷**
>
> ```bash
> To https://github.com/.../things.git
>  ! [rejected]        master -> master (non-fast-forward)
> error: failed to push some refs to 'https://github.com/.../things.git'
> hint: Updates were rejected because the tip of your current branch is behind
> hint: its remote counterpart. If you want to integrate the remote changes,
> hint: ...
> ```
>
> **4** **Do a force-push.**
>
> You can use the `--force` (or `-f`) flag to force push.
>
> ```bash
> git push -f origin master
> ```
>
> > [!tip] Tip
> > **A safer alternative to `--force` is `--force-with-lease`** which overwrites the remote branch only if it hasn’t changed since you last fetched it (i.e., only if remote doesn't have recent changes that you are unaware of):
> >
> > ```bash
> > git push -force-with-lease origin master
> > ```
>
> **done!**

> [!note] DETOUR: **Resetting Uncommitted Changes**
> **At times, you might need to get rid of uncommitted changes** so that you have a fresh start to the next commit.
>
> **To get rid of uncommitted changes, you can reset the repo to the last commit (i.e., `HEAD`)**:
>
> **CLI**
>
> The command `git reset` (without specifying a commit) defaults to `git reset HEAD`.
>
> - `git reset`: moves any staged changes to working directory (i.e., unstage).
> - `git reset --hard`: get rid of any staged and unstaged changes.
>
> **Sourcetree**
>
> ![sourcetreeResetCurrentChanges](assets/gitAndGithub/sourcetreeResetCurrentChanges.png)

#### Related DETOUR: **Updating the Last Commit**

**Git allows you to amend the most recent commit.** This is useful when you realise there’s something you’d like to change — e.g., fix a typo in the commit message, or to exclude some unintended change from the commit.

That aspect is covered in a detour **in the lesson [*T5L3. Reorganising Commits*](https://se-education.org/se-book/gitAndGithub/interactiveRebase#updateLastCommit)**.

> [!note] DETOUR: **Undoing/Deleting Recent Commits**
> **How do you undo or delete the last few commits** if you realise they were incorrect, unnecessary, or done too soon?
>
> Undoing or deleting recent `n` commits is easily accomplished with Git's `reset` feature.
>
> - **To delete recent `n` commits and discard the those changes entirely, do a `hard` reset** the commit `HEAD~n` e.g.,
>
>   ```bash
>   git reset --hard HEAD~3
>   ```
> - **To undo recent `n` commits, but keep changes staged, do a `soft` reset** the commit `HEAD~n` e.g.,
>
>   ```bash
>   git reset --soft HEAD~3
>   ```
> - **To undo recent `n` commits, and move changes to the working directory, do a `mixe` reset** the commit `HEAD~n` e.g.,
>
>   ```bash
>   git reset --mixed HEAD~3
>   ```
>
> To do the above for the most recent commit only, use `HEAD~1` (or just `HEAD~`).

> [!note] DETOUR: **Resetting a Remote-Tracking Branch Ref**
> Suppose you moved back the current branch ref by two commits, as follows:
>
> ```bash
> git reset --hard HEAD~2
> ```
>
> C4**[master]** ←**[HEAD]** **[origin/master]**
>
> |
>
> C3
>
> |
>
> C2
>
> |
>
> C1
>
> →
>
> C4**[origin/master]**
>
> |
>
> C3
>
> |
>
> C2**[master]** ←**[HEAD]**
>
> |
>
> C1
>
> If you now wish to move back the remote-tracking branch ref by two commits, so that the local repo 'forgets' that it previously pushed two more commits to the remote, you can do:
>
> ```bash
> git update-ref refs/remotes/origin/master HEAD
> ```
>
> C4**[origin/master]**
>
> |
>
> C3
>
> |
>
> C2**[master]** ←**[HEAD]**
>
> |
>
> C1
>
> →
>
> |
>
> |
>
> C2**[master]** ←**[HEAD]** **[origin/master]**
>
> |
>
> C1
>
> The `git update-ref refs/remotes/origin/master HEAD` commands resets the remote-tracking branch ref `origin/master` to follow the current `HEAD`.
>
> **`update-ref` is an example of what are known as Git **[plumbing commands]** -- lower-level commands** used by Git internally. In contrast, day-to-day Git commands (such as `commit`, `log`, `push` etc.) are known as **[porcelain commands]** (as in, in bathrooms we see the porcelain parts but not the plumbing parts that operates below the surface to make everything work).

### T4L7. Reverting a Specific Commit

Git can add a new commit to **reverse the changes done in a specific past commit**, called *reverting* a commit.

This lesson covers that part.

**When a past commit introduced a bug or an unwanted change, but you do not want to modify that commit** — because rewriting history can cause problems if others have already based work on it — **you can instead **[revert]** that commit.**

**Reverting creates a new commit that cancels out the changes of the earlier one** i.e., Git computes the opposite of the changes introduced by that commit — essentially a reverse diff — and applies it as a new commit on top of the current branch. This way, the problematic changes are reversed while preserving the full history, including the "bad" commit and the "fix".

C3

|

C2

|

C1

→
[revert `C2`]

R2This commit is the reverse of `C2`

|

C3

|

C2

|

C1

**[HANDS-ON: Revert a commit]**

> [!important] Important
> **Preparation** **Run the following commands to create a repo with a few commits:**
>
> ```bash
> mkdir pioneers
> cd pioneers
> git init
>
> echo "hacked the matrix" >> neo.txt
> git add .
> git commit -m "Add Neo"
>
> echo "father of theoretical computing" >> alan-turing.txt
> git add .
> git commit -m "Add Turing"
>
> echo "created COBOL, compiler pioneer" >> grace-hopper.txt
> git add .
> git commit -m "Add Hopper"
> ```
>
> C3←**[HEAD]** Add Hopper
>
> |
>
> C2Add Turing
>
> |
>
> C1Add Neo
>
> **1** **Revert the commit `Add Neo`**.
>
> **CLI**
>
> **You can use the `git revert <commit>` command to revert a commit.** In this case, we want to revert the commit that is two commits behind the `HEAD`.
>
> ```bash
> git revert HEAD~2
> ```
>
> What happens next:
>
> 1. **Git prepares a new commit which reverses the target commit**
> 2. **Git opens your default text editor containing a proposed commit message.** You can edit it, or accept the proposed text.
> 3. **Once you close the editor, Git will create the new commit.**
>
> **Sourcetree**
>
> In the revision graph, right-click on the commit you want to revert, and choose `Reverse commit...`
>
> **done!**

> [!warning] Warning
> **A revert can result in a **[conflict]**** , if the new changes done to reverse the previous commit conflict with the changes done in other more recent commits. Then, you need to resolve the conflict before the revert operation can proceed. Conflict resolution is covered in a later topic.

**At this point**: You should now be able to use a repository’s revision history to understand how the working directory evolved over time -- and use that insight to inform your work.

How useful this history is depends greatly on how well it was constructed -- for example, how frequently and meaningfully commits were made -- we’ll explore that in a later tour.

**What's next**: [Tour 5: Fine-Tuning the Revision History](https://se-education.org/se-book/gitAndGithub/trail/fineTuningHistory/)

Tour 5: Fine-Tuning the Revision History

**Destination**: To be able to maintain a clean and meaningful revision history.

**Motivation**: The usefulness of the revision history increases if it consisted of well-crafted and well-documented commits.

**Lesson plan**:

To create well-crafted commits, you need to know **how to control which precise changes go into a commit**.

**[T5L1. Controlling What Goes Into a Commit](#t5l1-controlling-what-goes-into-a-commit)** covers that part.

Detailed and well-written **commit messages can increase the value of Git revision history**.

**[T5L2. Writing Good Commit Messages](#t5l2-writing-good-commit-messages)** covers that part.

When the revision history get 'messy', **Git has a way to 'tidy up' the recent commits.**

**[T5L3. Reorganising Commits](#t5l3-reorganising-commits)** covers that part.

### T5L1. Controlling What Goes Into a Commit

To create well-crafted commits, you need to know **how to control which precise changes go into a commit**.

This lesson covers that part.

**Crafting a commit involves two aspects:**

1. **What changes to include in it**: deciding what changes belong together in a single commit — this is about *commit granularity*, ensuring each commit represents a meaningful, self-contained change.
2. **How to include those changes**: carefully staging just those changes — this is about using Git’s tools to precisely control what ends up in the commit.

> [!info] ****SIDEBAR: Guidelines on what to include in a commit****
> **A good commit represents a single, logical unit of change** — something that can be described clearly in one sentence. For example, fixing a specific bug, adding a specific feature, or refactoring a specific function. If each commit tells a clear story about why the change was made and what it achieves, your repository history becomes a valuable narrative of the project’s development. Here are some (non-exhaustive) guidelines:
>
> - **No more than one change per commit**: Avoid lumping unrelated changes into one commit, as this makes the history harder to understand, review, or revert (if each commit contains one standalone change, to reverse that change can be done by deleting or reverting that specific commit entirely, without affecting any other changes).
> - **Make the commit standalone**: Don’t split a single logical change across multiple commits unnecessarily, as this can clutter the history and make it harder to follow the evolution of an idea or feature.
> - **Small enough to review easily, but large enough to stand on its own**: For example, fixing the same typo in five files can be one commit — splitting it into five separate commits is excessive. Conversely, implementing a big feature may be too much for one commit — instead, break it down into a series of commits, each containing a meaningful yet standalone step towards the final goal.

**Git can let you choose not just which files, but which specific changes within those files, to include in a commit.** Most Git tools — including the command line and many GUIs — let you interactively select which "hunks" or even individual lines of a file to stage. This allows you to separate unrelated changes and avoid committing unnecessary edits. If you make multiple changes in the same file, you can selectively stage only the parts that belong to the current logical change.

This level of control is particularly useful when:

- You noticed and fixed a small, unrelated issue while working on something else.
- You experimented with multiple approaches in the same file and now want to commit only the final, clean solution.
- You want your commit history to clearly separate concerns, even when the edits touch the same files.

**[HANDS-ON: Stage changes selectively]**

> [!important] Important
> You can use any repo for this.
>
> **1** **Do several changes to some tracked files.** Change multiple files. Also change multiple locations in the same file.
>
> **2** **Stage some changes in some files while keeping other changes in the same files unstaged.**
>
> **CLI**
>
> As you know, you can use `git add <filename>` to stage changes to an entire file.
>
> **To select which hunks to stage, you can use the `git add -p`** command instead (`-p` stands for 'by patch'):
>
> ```bash
> git add -p
> ```
>
> This command will take you to an interactive mode in which you can go through each hunk and decide if you want to stage it. The video below has contains a demonstration of how this feature works:
>
> **Sourcetree**
>
> To stage a hunk, you can click the `Stage` button above the hunk in question:
> ![sourcetreeStageHunk](assets/gitAndGithub/sourcetreeStageHunk.png)
>
> To stage specific lines, select the lines first before clicking the `Stage` button above the hunk in question:
>
> ![sourcetreeStageLine](assets/gitAndGithub/sourcetreeStageLine.png)
>
> Unstaging can be done similarly:
>
> ![sourcetreeStageHunk](assets/gitAndGithub/sourcetreeStageHunk.png)
>
> > [!tip] Tip
> > **Most git operations can be done faster through the CLI than equivalent Git GUI clients**, once you are familiar enough with the CLI commands.
> >
> > However, **selective staging is one exception where a good GUI can do better than the CLI**, *if* you need to do many fine-grained staging operations (e.g., frequently staging only parts of hunks).
>
> **done!**

### T5L2. Writing Good Commit Messages

Detailed and well-written **commit messages can increase the value of Git revision history**.

This lesson covers that part.

**Every commit you make in Git also includes a **[commit message]** that explains the change.** While one-line messages are fine for small or obvious changes, as your revision history grows, good commit messages become an important source of information — for example, to understand the rationale behind a specific change made in the past.

**A commit message is meant to explain the intent behind the changes, not just what was changed.** The code (or diff) already shows what changed. Well-written commit messages make collaboration, code reviews, debugging, and future maintenance easier by helping you and others quickly understand the project’s history without digging into the code of every commit.

**A complete commit message can include a short summary line (the **[subject]** ) followed by a more detailed **[body]** if needed.** The subject line should be a concise description of the change, while the body can elaborate on the context, rationale, side effects, or other details if the change is more complex.

Here is an example commit message:

```
Find command: make matching case-insensitive

Find command is case-sensitive.

A case-insensitive find is more user-friendly because users cannot be
expected to remember the exact case of the keywords.

Let's,
* update the search algorithm to use case-insensitive matching
* add a script to migrate stress tests to the new format
```

**Following a style guide makes your commit messages more consistent and fit-for-purpose.** Many teams adopt established guidelines. These style guides typically contain common conventions that Git users follow when writing commit messages. For example:

- Keep the subject line (the first line) under 50–72 characters.
- Write the subject in the imperative mood (e.g., `Fix typo in README` rather than `Fixed typo` or `Fixes typo`).
- Leave a blank line between the subject and the body, if you include a body.
- Wrap the body at around 72 characters per line for readability.

#### RESOURCES

- Recommended style guide for Git commit messages: **[Git Conventions @se-edu/guides](https://se-education.org/guides/conventions/git.html)**

### T5L3. Reorganising Commits

When the revision history get 'messy', **Git has a way to 'tidy up' the recent commits.**

This lesson covers that part.

**Git has a powerful tool called **[interactive rebasing]** which lets you review and reorganise your recent commits.** With it, you can reword commit messages, change their order, delete commits, combine several commits into one (squash), or split a commit into smaller pieces. This feature is useful for tidying up a commit history that has become messy — for example, when some commits are out of order, poorly described, or include changes that would be clearer if split up or combined.

**[HANDS-ON: Tidy-up commits]**

> [!important] Important
> **Run the following commands to create a sample repo** that we'll be using for this hands-on practical:
>
> ```bash
> mkdir samplerepo-sitcom
> cd samplerepo-sitcom
> git init
>
> echo "Aspiring actress" >> Penny.txt
> git add .
> git commit -m "C1: Add Penny.txt"
>
> echo "Scientist" >> Sheldon.txt
> git add .
> git commit -m "C3: Add Sheldon.txt"
>
> echo "Comic book store owner" >> Stuart.txt
> git add .
> git commit -m "C2: Add Stuart.txt"
>
> echo "Engineer" >> Stuart.txt
> git commit -am "X: Incorrectly update Stuart.txt"
>
> echo "Engineer" >> Howard.txt
> git add .
> git commit -m "C4: Adddd Howard.txt"
> ```
>
> Here are the commits that should be in the created repo, and **how each commit needs to be 'tidied up'**.
>
> - `C4: Adddd Howard.txt` -- Fix typo in the commit message `Adddd` → `Add`.
> - `X: Incorrectly update Stuart.txt` -- Drop this commit.
> - `C2: Add Stuart.txt` -- Swap this commit with the one below.
> - `C3: Add Sheldon.txt` -- Swap this commit with the one above.
> - `C1: Add Penny.txt` -- No change required.
>
> **CLI**
>
> **To start the interactive rebase, use the `git rebase -i <start-commit>` command.** `-i` stands for 'interactive'. In this case, we want to modify the last four commits (hence, `HEAD~4`).
>
> ```bash
> git rebase -i HEAD~4
> ```
>
> **⤷**
>
> ```bash
> pick 97a8c4a C3: Add Sheldon.txt
> pick 60bd28d C2: Add Stuart.txt
> pick 8b9a36f X: Incorrectly update Stuart.txt
> pick 8ab6941 C4: Adddd Howard.txt
>
> # Rebase ee04afe..8ab6941 onto ee04afe (4 commands)
> #
> # Commands:
> # p, pick <commit> = use commit
> # r, reword <commit> = use commit, but edit the commit message
> # e, edit <commit> = use commit, but stop for amending
> # s, squash <commit> = use commit, but meld into previous commit
> # f, fixup [-C | -c] <commit> = like "squash" but keep only the previous
> #                    commit's log message, unless -C is used, in which case
> #                    keep only this commit's message; -c is same as -C but
> #                    opens the editor
> # x, exec <command> = run command (the rest of the line) using shell
> # b, break = stop here (continue rebase later with 'git rebase --continue')
> # d, drop <commit> = remove commit
> # l, label <label> = label current HEAD with a name
> # t, reset <label> = reset HEAD to a label
> # m, merge [-C <commit> | -c <commit>] <label> [# <oneline>]
> #         create a merge commit using the original merge commit's
> #         message (or the oneline, if no original merge commit was
> #         specified); use -c <commit> to reword the commit message
> # u, update-ref <ref> = track a placeholder for the <ref> to be updated
> #                       to this position in the new commits. The <ref> is
> #                       updated at the end of the rebase
> #
> # These lines can be re-ordered; they are executed from top to bottom.
> #
> # If you remove a line here THAT COMMIT WILL BE LOST.
> #
> # However, if you remove everything, the rebase will be aborted.
> #
> ```
>
> The command will take you to the text editor, which will present you with a wall of text similar to the above. It has two parts:
>
> 1. **At the top, the list of commits and the action to take on each**, oldest commit first, with the action `pick` indicated by default (`pick` means 'use this commit in the result') for each.
> 2. **At the bottom, instructions on how to edit those lines**.
>
> **Edit the commit list to specify the rebase actions**, as follows:
>
> ```bash
> pick 60bd28d C2: Add Stuart.txt
> pick 97a8c4a C3: Add Sheldon.txt
> drop 8b9a36f X: Incorrectly update Stuart.txt
> reword 8ab6941 C4: Addddd Howard.txt
> ```
>
> **Once you exit the text editor, Git will perform the rebase** based on the actions you specified, from top to bottom.
>
> **At some steps, Git will pause the rebase and ask for your inputs.** In this case, it will ask you to specify the new commit message when it is processing the following line.
>
> ```bash
> reword 8ab6941 C4: Addddd Howard.txt
> ```
>
> **Sourcetree**
>
> **To go to the interactive rebase mode**, right-click the parent commit of the earliest commit you want to reorganise (in this case, it is `C1: Add Penny.txt`) and choose `Rebase children of <SHA> interactively...`
> ![sourcetreeRightClickToRebase](assets/gitAndGithub/sourcetreeRightClickToRebase.png)
>
> **To indicate what action you want to perform on each commit**, select the commit in the list and click on the button for the action you want to do on it:
> ![sourcetreeIndicateModifications](assets/gitAndGithub/sourcetreeIndicateModifications.png)
>
> **To execute the rebase**, after indicating the action for all commits (the dialog will look like the below), click `OK`.
> ![sourcetreeExecuteModifications](assets/gitAndGithub/sourcetreeExecuteModifications.png)
>
> **The final result** should be something like the below, 'tidied up' exactly as we wanted:
>
> ```
> * 727d877 C4: Add Howard.txt
> * 764fc29 C3: Add Sheldon.txt
> * 08a965a C2: Add Stuart.txt
> * 6436598 C1: Add Penny.txt
> ```
>
> **done!**

> [!warning] Warning
> **Rebasing rewrites history.** It is not recommended to rebase commits you have already shared with others.

> [!note] DETOUR: **Updating the Last Commit**
> **Git allows you to amend the most recent commit.** This is useful when you realise there’s something you’d like to change — e.g., fix a typo in the commit message, or to exclude some unintended change from the commit.
>
> **Updating the commit message**
>
> **CLI**
>
> **To change the commit message subject only**, use the `git commit --amend -m "<new commit message>"` command.
>
> ```bash
> git commit --amend -m "Fix bug that froze the GUI"
> ```
>
> **To change the entire commit message** (not just the subject), run the `git commit --amend` command, which will open the text editor for you to edit the commit message. The commit will be updated when you close the text editor.
>
> **Sourcetree**
>
> Click on the `Commit` button on the top menu. In the region that you use to enter the commit message, use one of the two methods given below to go into the 'Amend last commit' mode.
> ![sourcetreeAmendLastCommit](assets/gitAndGithub/sourcetreeAmendLastCommit.png)
>
> This will populate the text box with the previous commit message. Amend it as you wish, and click the `Commit` button to update the commit.
>
> **Updating changes in the commit**
>
> While there are multiple ways to do this, one method that will work universally is to do a 'soft reset' of the last commit, update the staging area as you wish, and commit again.
>
> > [!warning] Warning
> > **'Updating' a commit does not really update that commit -- it simply creates a new commit** with the new data. The original commit remains and is 'left behind' in the repo, and will be garbage-collected after a while if it is not referenced by anything else.

**At this point**: You should now be able to not only create more meaningful commits to begin with, but also, to tidy them up further *after* the commits were created.

**What's next**: [Tour 6: Branching Locally](https://se-education.org/se-book/gitAndGithub/trail/branchingLocally/)

Tour 6: Branching Locally

**Destination**: To be able to make use of multiple timelines of work in a local repository.

**Motivation**: At times, you need to do multiple parallel changes to files e.g., to try two alternative implementations of the same feature.

**Lesson plan**:

**To work in parallel timelines, you can use Git *branches*.**

**[T6L1. Creating Branches](#t6l1-creating-branches)** covers that part.

Most work done in **branches eventually gets *merged*** together.

**[T6L2. Merging Branches](#t6l2-merging-branches)** covers that part.

When merging branches, **you need to guide Git on how to resolve conflicting changes** in different branches.

**[T6L3. Resolving Merge Conflicts](#t6l3-resolving-merge-conflicts)** covers that part.

**Branches can be renamed**, for example, to fix a mistake in the branch name.

**[T6L4. Renaming Branches](#t6l4-renaming-branches)** covers that part.

**Branches can be deleted**, to get rid of them when they are no longer needed.

**[T6L5. Deleting Branches](#t6l5-deleting-branches)** covers that part.

### T6L1. Creating Branches

**To work in parallel timelines, you can use Git *branches*.**

This lesson covers that part.

**Git **[branches]** let you develop multiple versions of your work in parallel — effectively creating **[diverged]** timelines of your repository’s history.** For example, one team member can create a new branch to experiment with a change, while the rest of the team continues working on another branch. Branches can have meaningful names, such as `master`, `release`, or `draft`.

**A Git branch is simply a ref (a named label) that points to a commit and automatically moves forward as you add new commits to that branch.** As you’ve seen before, the `HEAD` ref indicates which branch you’re currently working on, by pointing to corresponding branch ref.
**When you add a commit, it goes into the branch you are currently on**, and the branch ref (together with the `HEAD` ref) moves to the new commit.

**Git creates a branch named `master` by default** (Git can be configured to use a different name e.g., `main`).

Given below is an illustration of how branch refs move as branches evolve. Refer to the text below it for explanations of each stage.

![branchesAsLabels1](assets/gitAndGithub/branchesAsLabels1.png)

- [1]

  There is only one branch (i.e., `master`) and there is only one commit on it. The `HEAD` ref is pointing to the `master` branch (as we are currently on that branch).
- [2]

  A new commit has been added. The `master` and the `HEAD` refs have moved to the new commit.
- [3]

  A new branch `fix1` has been added. The repo has switched to the new branch too (hence, the `HEAD` ref is attached to the `fix1` branch).
- [4]

  A new commit (`c`) has been added. The current branch ref `fix1` moves to the new commit, together with the `HEAD` ref.
- [5]

  The repo has switched back to the `master` branch. Hence, the `HEAD` has moved back to `master` branch's tip *(latest commit of that branch)*.

  At this point, the repo's working directory reflects the code at commit `b` (not `c`).

![branchesAsLabels2](assets/gitAndGithub/branchesAsLabels2.png)

- [6]

  A new commit (`d`) has been added. The `master` and the `HEAD` refs have moved to that commit.
- [7]

  The repo has switched back to the `fix1` branch and added a new commit (`e`) to it.

> [!warning] Warning
> Note that appearance of the revision graph (colors, positioning, orientation etc.) varies based on the Git client you use, and might not match the exact diagrams given above.

**[HANDS-ON: Work on parallel branches]**

> [!important] Important
> **1** **Fork the [samplerepo-things](https://github.com/se-edu/samplerepo-things) repo, and clone it** onto your computer.
>
> **2** **Observe that you are in the branch called `master`.**
>
> **CLI**
>
> ```bash
> $ git status
> ```
>
> **⤷**
>
> ```bash
> on branch master
> ```
>
> **Sourcetree**
>
> ![onMasterBranch](assets/gitAndGithub/onMasterBranch.png)
>
> **3** **Start a branch named `feature1` and switch to the new branch.**
>
> **CLI**
>
> You can use the `branch` command to create a new branch and the `checkout` command to switch to a specific branch.
>
> ```bash
> $ git branch feature1
> $ git checkout feature1
> ```
>
> One-step shortcut to create a branch and switch to it at the same time:
>
> ```bash
> $ git checkout –b feature1
> ```
>
> > [!info] The new `switch` command
> > Git recently introduced a [`switch` command](https://git-scm.com/docs/git-switch) that you can use instead of the `checkout` command given above.
> >
> > To create a new branch and switch to it:
> >
> > ```bash
> > $ git branch feature1
> > $ git switch feature1
> > ```
> >
> > One-step shortcut (by using `-c` or `--create` switch):
> >
> > ```bash
> > $ git switch –c feature1
> > ```
>
> **Sourcetree**
>
> Click on the `Branch` button on the main menu. In the next dialog, enter the branch name and click `Create Branch`.
>
> ![sourcetreeCreateBranch](assets/gitAndGithub/sourcetreeCreateBranch.png)
>
> Note how the `feature1` is indicated as the current branch (reason: Sourcetree automatically switches to the new branch when you create a new branch, if the `Checkout New Branch` was selected in the previous dialog).
>
> ![sourcetreeFeature1BranchActive](assets/gitAndGithub/sourcetreeFeature1BranchActive.png)
>
> **4** **Create some commits in the new branch.** Just commit as per normal. Commits you add while on a certain branch will become part of that branch.
>
> Note how the `master` ref and the `HEAD` ref moves to the new commit.
>
> **CLI**
>
> As before, you can use the `git log --one-line --decorate` command for this.
>
> **Sourcetree**
>
> - 
>
>   At times, the `HEAD` ref of the local repo is represented as in Sourcetree, as illustrated in the screenshot below
>   ![sourcetree_HEAD_dot](assets/gitAndGithub/sourcetree_HEAD_dot.png).
> - The `HEAD` ref is not shown in the UI if it is already pointing at the active branch.
>
> **5** **Switch to the `master` branch.** Note how the changes you did in the `feature1` branch are no longer in the working directory.
>
> **CLI**
>
> ```bash
> $ git switch master
> ```
>
> **Sourcetree**
>
> Double-click the `master` branch.
>
> ![sourcetreeMasterBranchSelected](assets/gitAndGithub/sourcetreeMasterBranchSelected.png)
>
> > [!info] Revisiting `master` vs `origin/master`
> > In the screenshot above, you see a `master` ref and a `origin/master` ref for the same commit. The former identifies the tip *(i.e., the most recent commit on the branch)* of the local `master` branch while the latter identifies the tip of the `master` branch at the remote repo named `origin`. The fact that both refs point to the same commit means the local `master` branch and its remote counterpart are in sync *(neither one has commits the other one doesn't)* with each other.
> > Similarly, `origin/HEAD` ref appearing against the same commit indicates that the `HEAD` ref *(`HEAD` ref indicates the currently checked-out branch's latest commit)* of the remote repo is pointing to this commit as well.
>
> **6** **Add a commit to the master branch.** Let’s imagine it’s a bug fix.
>
> To keep things simple for the time being, this commit should ==not involve the same content that you changed in the `feature1` branch==. To be on the safe side, you can change an entirely different file in this commit.
>
> ```
> gitGraph BT:
>     %%{init: { 'theme': 'default', 'gitGraph': {'mainBranchName': 'master'}} }%%
>     commit id: "m1"
>     commit id: "m2"
>     branch feature1
>     commit id: "f1"
>     commit id: "[feature] f2"
>     checkout master
>     commit id: "[HEAD → master] m3"
>     checkout feature1
> ```
>
> **7** **Switch between the two branches and see how the working directory changes accordingly.** That is, now you have two parallel timelines that you can freely switch between.
>
> **done!**

**You can also start a branch from an earlier commit**, instead of the latest commit in the current branch. For that, simply check out the commit you wish to start from.

**[HANDS-ON: Start a branch from an earlier commit]**

> [!important] Important
> In the `samplerepo-things` repo that you used above, let's create a new branch that starts from the same commit the `feature1` branch started from. Let's pretend this branch will contain an alternative version of the content we added in the `feature1` branch.
>
> ```
> gitGraph BT:
>     %%{init: { 'theme': 'default', 'gitGraph': {'mainBranchName': 'master'}} }%%
>     commit id: "m1"
>     commit id: "m2"
>     branch feature1
>     branch feature1-alt
>     checkout feature1
>     commit id: "f1"
>     commit id: "[feature1] f2"
>     checkout master
>     commit id: "[HEAD → master] m3"
>     checkout feature1-alt
>     commit id: "[HEAD → feature1-alt] a1"
> ```
>
> > [!important] Important
> > **Avoid this rookie mistake!**
> >
> > ==Always remember to switch back to the `master` branch before creating a new branch.== If not, your new branch will be created on top of the current branch.
>
> 1. Switch to the `master` branch.
> 2. Checkout the commit that is at which the `feature1` branch diverged from the `master` branch (e.g. `git checkout HEAD~1`). This will create a detached `HEAD`.
> 3. Create a new branch called `feature1-alt`. The `HEAD` will now point to this new branch (i.e., no longer 'detached').
> 4. Add a commit on the new branch.
>
> **done!**

### T6L2. Merging Branches

Most work done in **branches eventually gets *merged*** together.

This lesson covers that part.

****[Merging]** combines the changes from one branch into another**, bringing their diverged timelines back together.

When you merge, Git looks at the two branches and figures out how their histories have diverged since their **[merge base]** (i.e., the most recent common ancestor commit of two branches). It then applies the changes from the other branch onto your current branch, creating a new commit. **The new commit created when merging is called a **[merge commit]** — it records the result of combining both sets of changes.**

Given below is an illustration of how such a merge looks like in the revision graph:

![mergeWithCommit](assets/gitAndGithub/mergeWithCommit.png)

- [1]

  We are on the `fix1` branch (as indicated by `HEAD`).
- [2]

  We have switched to the `master` branch (thus, `HEAD` is now pointing to `master` ref).
- [3]

  The `fix1` branch has been merged into the `master` branch, creating a *merge commit* `f`. The repo is still on the `master` branch.

**A merge commit has two parent commits** e.g., in the above example, the merge commit `f` has both `d` and `e` as parent commits. **The parent commit on the receiving branch is considered the **[first parent]** and the other is considered the **[second parent]**** e.g., in the example above, `fix1` branch is being merged into the `master` branch (i.e., the receiving branch) -- accordingly, `d` is the first parent and `e` is the second parent.

**[HANDS-ON: Merge a branch (with a merge commit)]**

> [!important] Important
> In this hands-on practical, we continue with the `samplerepo-things` repo from earlier, which should look like the following. Note that we are ignoring the `feature1-alt` branch, for simplicity.
>
> ```
> gitGraph BT:
>     %%{init: { 'theme': 'default', 'gitGraph': {'mainBranchName': 'master'}} }%%
>     commit id: "m1"
>     commit id: "m2"
>     branch feature1
>     commit id: "f1"
>     commit id: "[feature] f2"
>     checkout master
>     commit id: "[HEAD → master] m3"
>     checkout feature1
> ```
>
> **1** **Switch back to the `feature1` branch.**
>
> ```
> gitGraph BT:
>     %%{init: { 'theme': 'default', 'gitGraph': {'mainBranchName': 'master'}} }%%
>     commit id: "m1"
>     commit id: "m2"
>     branch feature1
>     commit id: "f1"
>     commit id: "[HEAD → feature1] f2"
>     checkout master
>     commit id: "[master] m3"
>     checkout feature1
> ```
>
> **2** **Merge the `master` branch to the `feature1` branch**, giving an end-result like the following. Also note how Git has created a *merge commit* (shown as `mc1` in the diagram below).
>
> ```
> gitGraph BT:
>     %%{init: { 'theme': 'default', 'gitGraph': {'mainBranchName': 'master'}} }%%
>     commit id: "m1"
>     commit id: "m2"
>     branch feature1
>     commit id: "f1"
>     commit id: "f2"
>     checkout master
>     commit id: "[master] m3"
>     checkout feature1
>     merge master id: "[HEAD → feature1] mc1"
> ```
>
> **CLI**
>
> ```bash
> $ git merge master
> ```
>
> **Sourcetree**
>
> Right-click on the `master` branch and choose `merge master into the current branch`. Click `OK` in the next dialog.
>
> The revision graph should look like this now (colours and line alignment might vary but the graph structure should be the same):
> ![sourcetreeAfterMeringMaster](assets/gitAndGithub/sourcetreeAfterMeringMaster.png)
>
> Observe how the changes you did in the `master` branch (i.e., the imaginary bug fix in `m3`) is now available even when you are in the `feature1` branch.
>
> Furthermore, observe (e.g., `git show HEAD`) how the merge commit contains the sum of changes done in commits `m3`, `f1`, and `f2`.
>
> **3** **Add another commit to the `feature1` branch.**
> **Switch to the `master` branch and add one more commit.**
>
> ```
> gitGraph BT:
>     %%{init: { 'theme': 'default', 'gitGraph': {'mainBranchName': 'master'}} }%%
>     commit id: "m1"
>     commit id: "m2"
>     branch feature1
>     commit id: "f1"
>     commit id: "f2"
>     checkout master
>     commit id: "m3"
>     checkout feature1
>     merge master id: "mc1"
>     commit id: "[feature1] f3"
>     checkout master
>     commit id: "[HEAD → master] m4"
> ```
>
> **4** **Merge `feature1` to the master branch**, giving and end-result like this:
>
> ```
> gitGraph BT:
>     %%{init: { 'theme': 'default', 'gitGraph': {'mainBranchName': 'master'}} }%%
>     commit id: "m1"
>     commit id: "m2"
>     branch feature1
>     commit id: "f1"
>     commit id: "f2"
>     checkout master
>     commit id: "m3"
>     checkout feature1
>     merge master id: "mc1"
>     commit id: "[feature1] f3"
>     checkout master
>     commit id: "m4"
>     merge feature1 id: "[HEAD → master] mc2"
> ```
>
> **CLI**
>
> ```bash
> git merge feature1
> ```
>
> **Sourcetree**
>
> Right-click on the `feature1` branch and choose `Merge...`. The resulting revision graph should look like this:
>
> ![sourcetreeAfterMeringFeature1](assets/gitAndGithub/sourcetreeAfterMeringFeature1.png)
>
> Now, any changes you did in `feature1` branch are available in the master branch.
>
> **done!**

**When the branch you're merging into hasn't diverged** — meaning it hasn't had any new commits since the merge base — **Git simply moves the branch pointer forward to include all the new commits**, keeping the history clean and linear. This is **called a **[fast-forward merge]**** because Git simply "fast-forwards" the branch pointer to the tip of the other branch. The result looks as if all the changes had been made directly on one branch, without any branching at all.

```
gitGraph BT:
    %%{init: { 'theme': 'default', 'gitGraph': {'mainBranchName': 'master'}} }%%
    commit id: "m1"
    commit id: "[HEAD → master] m2"
    branch bug-fix
    commit id: "b1"
    commit id: "[bug-fix] b2"
    checkout master
```

→
[merge `bug-fix`]

```
gitGraph BT:
    %%{init: { 'theme': 'default', 'gitGraph': {'mainBranchName': 'master'}} }%%
    commit id: "m1"
    commit id: "m2"
    commit id: "b1"
    commit id: "[HEAD → master][bug-fix] b2"
    checkout master
```

In the example above, the `master` branch has not changed since the merge base (i.e., `m2`). Hence, merging the branch `bug-fix` onto `master` can be done by fast-forwarding the `master` branch ref to the tip of the `bug-fix` branch (i.e., `b2`).

**[HANDS-ON: Do a fast-forward merge]**

> [!important] Important
> Let's continue with the same `samplerepo-things` repo we used above, and do a fast-forward merge this time.
>
> **1** **Create a new branch called `add-countries`, switch to it, and add some commits to it**. You should have something like this now:
>
> ```
> gitGraph BT:
>     %%{init: { 'theme': 'default', 'gitGraph': {'mainBranchName': 'master'}} }%%
>     commit id: "[master] mc2"
>     branch add-countries
>     commit id: "a1"
>     commit id: "[HEAD → add-countries] a2"
> ```
>
> **2** **Go back to the `master` branch.**
>
> ```
> gitGraph BT:
>     %%{init: { 'theme': 'default', 'gitGraph': {'mainBranchName': 'master'}} }%%
>     commit id: "[HEAD → master] mc2"
>     branch add-countries
>     commit id: "a1"
>     commit id: "add-countries] a2"
> ```
>
> **3** **Merge the `add-countries` branch onto the `master` branch.** Observe that there is no merge commit. The `master` branch ref (and the `HEAD` ref along with it) moved to the tip of the `add-countries` branch (i.e., `a2`) and both branches now points to `a2`.
>
> ```
> gitGraph BT:
>     %%{init: { 'theme': 'default', 'gitGraph': {'mainBranchName': 'master (and add-countries)'}} }%%
>     commit id: "mc2"
>     commit id: "a1"
>     commit id: "[HEAD → master][add-countries] a2"
> ```
>
> **done!**

**It is possible to force Git to create a merge commit even if fast forwarding is possible.** This is useful if you wish the revision graph to visually show when each branch was merged to the main timeline.

**CLI**

To prevent Git from fast-forwarding, use the `--no-ff` switch when merging. Example:

```bash
git merge --no-ff add-countries
```

**Sourcetree**

Windows: Tick the box shown below when you merge a branch:

![mergeBranchDialog](assets/gitAndGithub/mergeBranchDialog.png)

---

Mac:

Trigger the branch operation using the following menu button:

![Sourcetree top menu](assets/gitAndGithub/sourcetreeTopMenu.png)

- Look within this box

In the next dialog, tick the following option:

![sourcetreeMergeWithoutFf](assets/gitAndGithub/sourcetreeMergeWithoutFf.png)

To permanently prevent fast-forwarding:

1. Go to Sourcetree `Settings`.
2. Navigate to the `Git` section.
3. Tick the box `Do not fast-forward when merging, always create commit`.

**A **[squash merge]** combines all the changes from a branch into a single commit on the receiving branch**, without preserving the full commit history of the branch being merged. This is especially useful when the feature branch contains many small or experimental commits that would clutter the main branch’s history. By squashing, you retain the final state of the changes while presenting them as one cohesive unit, making the project history easier to read and manage. It also helps maintain a linear, simplified commit log on the main branch.

```
gitGraph BT:
    %%{init: { 'theme': 'default', 'gitGraph': {'mainBranchName': 'master'}} }%%
    commit id: "[HEAD → master] m1"
    branch feature
    checkout feature
    commit id: "f1"
    commit id: "[feature] f2"
```

→
[squash merge...]

```
gitGraph BT:
    %%{init: { 'theme': 'default', 'gitGraph': {'mainBranchName': 'master'}} }%%
    commit id: "m1"
    branch feature
    checkout feature
    commit id: "f1"
    commit id: "[feature] f2"
    checkout master
    commit id: "[HEAD → master] s1 (same as f1+f2)" type: HIGHLIGHT
```

In the example above, the branch `feature` has been squash merged onto the `master` branch, creating a single 'squashed' commit `s1` that combines the all commits in `feature` branch.

> [!note] DETOUR: **Undoing a Merge**
> 1. Ensure you are in the branch that received the merge *(If you merged branch `foo` onto branch `bar`, branch `bar` is the *receiving branch*)*.
> 2. Do a hard reset of that branch to the commit that would be the tip of that branch had you not done the offending merge i.e., rewind that branch to the state it was in before the merge.
>
> ---
>
> In the example below, you merged `master` to `feature1`.
>
> ![sourcetreeAfterMeringMaster](assets/gitAndGithub/sourcetreeAfterMeringMaster.png)
>
> - Do a hard reset to this commit
>
> If you want to undo that merge,
>
> 1. Ensure you are in the `feature1` branch (because that's the branch that *received* the merge).
> 2. Reset the `feature1` branch to the commit highlighted (in yellow) in the screenshot above (because that was the tip of the `feature1` branch before you merged the `master` branch to it.

> [!note] DETOUR: **Comparing Branches**
> **Comparing branches in Git is useful when you want to understand how two lines of development differ — for example, before merging a branch**, you might want to review what changes it introduces to the main branch.
>
> Here are two ways to compare two branches:
>
> - **Double-dot notation** `git diff branchA..branchB`: Changes based on commits in `branchB` but not in `branchA`. This is the one used more commonly.
> - **Triple-dot notation** `git diff branchA...branchB`: This shows changes in all the commits that are reachable by either of two references but not by both of them. i.e., commits unique to `branchA` or `branchB`.
>
> #### RESOURCES
>
> - [**Notations used for referring commits/branches**, from git-scm.com](https://git-scm.com/book/en/v2/Git-Tools-Revision-Selection)

> [!note] DETOUR: **Doing a Squash Merge**
> To do a squash merge, you can use the `--squash` switch. It will prepare the squashed merge commit but will stop short of actually finalising the commit.
>
> ```bash
> git merge --squash feature-1
> ```
>
> **⤷**
>
> ```bash
> Squash commit -- not updating HEAD
> Automatic merge went well; stopped before committing as requested
> ```
>
> At that point, you can go ahead and make the commit yourself, th the commit message you want.

### T6L3. Resolving Merge Conflicts

When merging branches, **you need to guide Git on how to resolve conflicting changes** in different branches.

This lesson covers that part.

**A **[merge conflict]** happens when Git can't automatically combine changes from two branches** because the same parts of a file were modified differently in each branch. When this happens, **Git pauses the merge and marks the conflicting sections in the affected files so you can resolve them yourself.** Once you've reviewed and fixed the conflicts, you can tell Git they're resolved and complete the merge.

More generally, a conflict occurs when Git cannot automatically reconcile different changes made to the same part of a file -- branch merge conflicts is just one example.

**[HANDS-ON: Resolve merge conflict]**

> [!important] Important
> In this hands-on practical, we simulate a merge conflict and use it to learn how to resolve merge conflicts. You can use any repo with at least one commit in the `master` branch for this.
>
> **1** **Start a branch named `fix1` in the repo. Create a commit** that adds a line with some text to one of the files.
>
> **2** **Switch back to `master` branch. Create a commit with a conflicting change** i.e., it adds a line with some different text in the exact location the previous line was added.
>
> ![sourcetree_1](assets/gitAndGithub/sourcetree_1_609d6b.png)
>
> **3** **Try to merge the `fix1` branch onto the `master` branch.** Git will pause mid-way during the merge and report a merge conflict. If you open the conflicted file, you will see something like this:
>
> ```
> COLORS
> ------
> blue
> <<<<<< HEAD
> black
> =======
> green
> >>>>>> fix1
> red
> white
> ```
>
> **4** **Observe how the conflicted part is marked** between a line starting with `<<<<<< ` and a line starting with `>>>>>>`, separated by another line starting with `=======`.
>
> Highlighted below is the conflicting part that is coming from the `master` branch:
>
> ```
> blue
> <<<<<< HEAD
> black
> =======
> green
> >>>>>> fix1
> red
> ```
>
> This is the conflicting part that is coming from the `fix1` branch:
>
> ```
> blue
> <<<<<< HEAD
> black
> =======
> green
> >>>>>> fix1
> red
> ```
>
> **5** **Resolve the conflict by editing the file**. Let us assume you want to keep both lines in the merged version. You can modify the file to be like this:
>
> ```
> COLORS
> ------
> blue
> black
> green
> red
> white
> ```
>
> **6** **Stage the changes, and commit.** You have now successfully resolved the merge conflict.
>
> **done!**

### T6L4. Renaming Branches

**Branches can be renamed**, for example, to fix a mistake in the branch name.

This lesson covers that part.

**Local branches can be renamed easily.** Renaming a branch simply changes the branch reference (i.e., the name used to identify the branch) — it is just a cosmetic change.

**[HANDS-ON: Rename local branches]**

> [!important] Important
> **First, create the repo `samplerepo-books` for this hands-on practical**, by running the following commands in your terminal.
>
> ```bash
> mkdir samplerepo-books
> cd samplerepo-books
> git init
> echo "Horror Stories" >> horror.txt
> git add .
> git commit -m "Add horror.txt"
> git switch -c textbooks
> echo "Textbooks" >> textbooks.txt
> git add .
> git commit -m "Add textbooks.txt"
> git switch -c fantasy master
> echo "Fantasy Books" >> fantasy.txt
> git add .
> git commit -m "Add fantasy.txt"
> git checkout master
> git merge --no-ff -m "Merge branch textbooks" textbooks
> ```
>
> The above should give you a repo similar to the revision graph given below, on the left.
>
> ```
> gitGraph BT:
>     %%{init: { 'theme': 'default', 'gitGraph': {'mainBranchName': 'master'}} }%%
>     commit id: "m1"
>     branch textbooks
>     checkout textbooks
>     commit id: "[textbooks] t1"
>     checkout master
>     branch fantasy
>     checkout fantasy
>     commit id: "[fantasy] f1"
>     checkout master
>     merge textbooks id: "[HEAD → master] mc1"
> ```
>
> →
> [rename branches]
>
> ```
> gitGraph BT:
>     %%{init: { 'theme': 'default', 'gitGraph': {'mainBranchName': 'master'}} }%%
>     commit id: "m1"
>     branch study-books
>     checkout study-books
>     commit id: "[study-books] t1"
>     checkout master
>     branch fantasy-books
>     checkout fantasy-books
>     commit id: "[fantasy-books] f1"
>     checkout master
>     merge study-books id: "[HEAD → master] mc1"
> ```
>
> **Now, rename the `fantasy` branch to `fantasy-books`.** Similarly, rename `textbooks` branch to `study-books`. The outcome should be similar to the revision graph above, on the right.
>
> **CLI**
>
> To rename a branch, use the `git branch -m <current-name> <new-name>` command (`-m` stands for 'move'):
>
> ```bash
> git branch -m fantasy fantasy-books
> git branch -m textbooks study-books
> git log --one-line --decorate --graph --all  # verify the changes
> ```
>
> **⤷**
>
> ```bash
> *   443132a (HEAD -> master) Merge branch textbooks
> |\
> | * 4969163 (study-books) Add textbooks.txt
> |/
> | * 0586ee1 (fantasy-books) Add fantasy.txt
> |/
> * 7f28f0e Add horror.txt
> ```
>
> Note these additional switches to the `log` command:
>
> - `--all`: Shows all branches, not just the current branch.
> - `--graph`: Shows a graph-like visualisation (notice how `*` is used to indicate a commit, and branches are indicated using vertical lines.
>
> **Sourcetree**
>
> Right-click on the branch name and choose `Rename...`. Provide the new branch name in the next dialog.
>
> ![sourcetreeRightClickToRename](assets/gitAndGithub/sourcetreeRightClickToRename.png)
>
> **done!**

### T6L5. Deleting Branches

**Branches can be deleted**, to get rid of them when they are no longer needed.

This lesson covers that part.

**Deleting a branch deletes the corresponding branch ref from the revision history** (it does not delete any commits). The impact of the loss of the branch ref depends on whether the branch has been merged.

****When you delete a branch that has been merged,**** **the commits of the branch will still exist in the history and will be safe. Only the branch ref is lost.**

```
gitGraph BT:
    %%{init: { 'theme': 'default', 'gitGraph': {'mainBranchName': 'master'}} }%%
    commit id: "m1"
    branch bug-fix
    checkout bug-fix
    commit id: "[bug-fix] b1"
    checkout master
    merge bug-fix id: "[HEAD → master] mc1"
```

→
[delete branch `bug-fix`]

```
gitGraph BT:
    %%{init: { 'theme': 'default', 'gitGraph': {'mainBranchName': 'master'}} }%%
    commit id: "m1"
    branch _
    checkout _
    commit id: "b1"
    checkout master
    merge _ id: "[HEAD → master] mc1"
```

In the above example, the only impact of the deletion is the loss of the branch ref `bug-fix`. All commits remain reachable (via the `master` branch), and there is no other impact on the revision history.

In fact, some prefer to delete the branch soon after merging it, to reduce branch references cluttering up the revision history.

****When you delete a branch that has not been merged,**** **the loss of the branch ref can render some commits unreachable** (unless you know their commit IDs or they are reachable through other refs), putting them at risk of being lost eventually.

```
gitGraph BT:
    %%{init: { 'theme': 'default', 'gitGraph': {'mainBranchName': 'master'}} }%%
    commit id: "[HEAD → master] m1"
    branch bug-fix
    checkout bug-fix
    commit id: "[bug-fix] b1"
    checkout master
```

→
[delete branch `bug-fix`]

```
gitGraph BT:
    %%{init: { 'theme': 'default', 'gitGraph': {'mainBranchName': 'master'}} }%%
    commit id: "[HEAD → master] m1"
    branch _
    checkout _
    commit id: "b1"
    checkout master
```

In the above example, the commit `b1` is no longer reachable, unless we know its commit ID (i.e., the `SHA`).

> [!info] ****SIDEBAR: What makes a commit 'unreachable'?****
> **Recall that a commit only has a pointer to its parent commit** (not its descendent commits).
>
> **A commit is considered **[reachable]** if you can get to it by starting at a branch, tag, or other ref and walking backward through its parent commits.** This is the normal state for commits — they are part of the visible history of a branch or tag.
>
> **When no branch, tag, or ref points to a commit (directly or indirectly), it becomes **[unreachable]** .** This often happens when you delete a branch or rewrite history (e.g., with reset or rebase), leaving some commits **["orphaned"]** (or **["dangling"]** ) without a ref pointing to them.
>
> In the example below, `C4` is unreachable (i.e., cannot be reached by starting at any of the three refs: **[v1.0]** or **[master]** or ←**[HEAD]** ), but the other three are all reachable.
>
> C4unreachable!
>
> ↓
>
> C3**[v1.0]**
>
> ↓
>
> C2**[master]** ←**[HEAD]**
>
> ↓
>
> C1
>
> **Unreachable commits are not deleted immediately — Git keeps them for a while before cleaning them up.** By default, Git retains unreachable commits for at least **30 days**, during which they can still be recovered if you know their SHA. **After that, they will be garbage-collected, and will be lost for good.**

**[HANDS-ON: Delete branches]**

> [!important] Important
> **Preparation** **First, create the repo `samplerepo-books-2` for this hands-on practical**, by running the following commands in your terminal.
>
> ```bash
> mkdir samplerepo-books-2
> cd samplerepo-books-2
> git init
> echo "Horror Stories" >> horror.txt
> git add .
> git commit -m "Add horror.txt"
> git switch -c textbooks
> echo "Textbooks" >> textbooks.txt
> git add .
> git commit -m "Add textbooks.txt"
> git switch -c fantasy master
> echo "Fantasy Books" >> fantasy.txt
> git add .
> git commit -m "Add fantasy.txt"
> git checkout master
> git merge --no-ff -m "Merge branch textbooks" textbooks
> ```
>
> **1** **Delete the (the merged) `textbooks` branch.**
>
> **CLI**
>
> Use the `git branch -d <branch>` command to delete a local branch 'safely' -- this command will fail if the branch has unmerged changes.
>
> ```bash
> git branch -d textbooks
> git log --oneline --decorate --graph --all  # check the current revision graph
> ```
>
> **⤷**
>
> ```bash
> *   443132a (HEAD -> master) Merge branch textbooks
> |\
> | * 4969163 Add textbooks.txt
> |/
> | * 0586ee1 (fantasy) Add fantasy.txt
> |/
> * 7f28f0e Add horror.txt
> ```
>
> **Sourcetree**
>
> Right-click on the branch name and choose `Delete <branch>`:
> ![sourcetreeRightClickToDelete](assets/gitAndGithub/sourcetreeRightClickToDelete.png)
>
> In the next dialog, click `OK`:
> ![sourcetreeDeleteBranchDialog](assets/gitAndGithub/sourcetreeDeleteBranchDialog.png)
>
> Observe that all commits remain. The only missing thing is the `textbook` ref.
>
> **2** **Make a copy of the `SHA` of the tip of the (unmerged) `fantasy` branch.**
>
> **3** **Delete the `fantasy` branch..**
>
> **CLI**
>
> Attempt to delete the branch. It should fail, as shown below:
>
> ```bash
> git branch -d fantasy
> ```
>
> **⤷**
>
> ```bash
> error: the branch 'fantasy' is not fully merged
> hint: If you are sure you want to delete it, run 'git branch -D fantasy'
> ```
>
> As also hinted by the error message, you can replace the `-d` with `-D` to 'force' the deletion.
>
> ```bash
> git branch -D fantasy
> ```
>
> Now, check the revision graph:
>
> ```bash
> git log --oneline --decorate --graph --all
> ```
>
> **⤷**
>
> ```bash
> *   443132a (HEAD -> master) Merge branch textbooks
> |\
> | * 4969163 Add textbooks.txt
> |/
> * 7f28f0e Add horror.txt
> ```
>
> **Sourcetree**
>
> Attempt to delete the branch as you did before. It will fail because the branch has unmerged commits.
> ![sourcetreeBranchDeletionFailed](assets/gitAndGithub/sourcetreeBranchDeletionFailed.png)
>
> Try again but this time, tick the `Force delete` option, which will force Git to delete the unmerged branch:
> ![sourcetreeDeleteBranchDialog](assets/gitAndGithub/sourcetreeDeleteBranchDialog.png)
>
> Observe how the branch ref `fantasy` is gone, together with any unmerged commits on it.
>
> **4** **Attempt to view the 'unreachable' commit** whose `SHA` you noted in step 2.
>
> e.g., `git show 32b34fb` (use the `SHA` you copied earlier)
>
> Observe how the commit still exists and still reachable using the commit ID, although not reachable by other means, and not visible in the revision graph.
>
> **done!**

**At this point**: Now you can create, maintain, and merge multiple parallel branches in a local repo. This tour covered only the basic use of Git branches. More advanced usage will be covered in other tours.

**What's next**: [Tour 7: Keeping Branches in Sync](https://se-education.org/se-book/gitAndGithub/trail/syncingBranches/)

Tour 7: Keeping Branches in Sync

**Destination**: To be able to keep branches in a local repository synchronised with each other, as needed.

**Motivation**: While working on one branch, you might want to have access to changes introduced in another branch (e.g., take advantage of a bug fix introduced in another branch).

**Lesson plan**:

**Merging is one way to keep one branch synchronise itself** with changes introduced into another.

**[T7L1. Merging to Sync Branches](#t7l1-merging-to-sync-branches)** covers that part.

***Rebasing* is another way to synchronise** one branch with another.

**[T7L2. Rebasing to Sync Branches](#t7l2-rebasing-to-sync-branches)** covers that part.

***Cherry-picking* is a Git operation that copies over a specific commit** from one branch to another.

**[T7L3. Copying Specific Commits](#t7l3-copying-specific-commits)** covers that part.

### T7L1. Merging to Sync Branches

**Merging is one way to keep one branch synchronise itself** with changes introduced into another.

This lesson covers that part.

**When working in parallel branches, you’ll often need to **[sync]** (short for synchronise) one branch with changes made in another.** For example, while developing a feature in one branch, you might want to bring in a recent bug fix from another branch that your branch doesn’t yet have.

**The simplest way to sync branches is to merge** — that is, to sync a branch `b1` with changes from another branch `b2`, you merge `b2` into `b1`. In fact, you can merge them periodically to keep one branch up to date with the other.

```
gitGraph
    %%{init: { 'theme': 'default', 'gitGraph': {'mainBranchName': 'master'}} }%%
    commit id: "m1"
    branch bug-fix
    branch feature
    commit id: "f1"
    checkout master
    checkout bug-fix
    commit id: "b1"
    checkout master
    merge bug-fix
    checkout feature
    merge master id: "mc1"
    commit id: "f2"
    checkout master
    commit id: "m2"
    checkout feature
    merge master id: "mc2"
    checkout master
    commit id: "m3"
    checkout feature
    commit id: "[feature] f3"
    checkout master
    commit id: "[HEAD → master] m4"
```

In the example above, you can see how the `feature` branch is merging the `master` branch periodically to keep itself in sync with the changes being introduced to the `master` branch.

### T7L2. Rebasing to Sync Branches

***Rebasing* is another way to synchronise** one branch with another.

This lesson covers that part.

****[Rebasing]** is another way to synchronise one branch with another, while keeping the history cleaner and more linear.** Instead of creating a merge commit to combine the branches, rebasing moves the entire sequence of commits from your branch and "replays" them on top of another branch. This effectively **relocates the base of your branch to the tip of the other branch** (i.e., 're-base', hence the name), as if you had started your work from there in the first place.

Rebasing is especially useful when you want to update your branch with the latest changes from a main branch, but you prefer an uncluttered history with fewer merge commits.

Suppose we have the following revision graph, and we want to sync the `feature` branch with `master`, so that changes in commit `m2` become visible to the `feature` branch.

```
gitGraph
    %%{init: { 'theme': 'default', 'gitGraph': {'mainBranchName': 'master'}} }%%
    commit id: "m1"
    branch feature
    checkout feature
    commit id: "f1"
    checkout master
    commit id: "[master] m2"
    checkout feature
    commit id: "[HEAD → feature] f2"
```

If we merge the `master` branch to the `feature` branch as given below, `m2` become visible to `feature` branch. However, it creates a merge commit.

```
gitGraph
    %%{init: { 'theme': 'default', 'gitGraph': {'mainBranchName': 'master'}} }%%
    commit id: "m1"
    branch feature
    checkout feature
    commit id: "f1"
    checkout master
    commit id: "[master] m2"
    checkout feature
    commit id: "f2"
    merge master id: "[HEAD → feature] mc1"
```

Instead of merging, if we *rebased* the `feature` branch on the `master` branch, we would get the following.

```
gitGraph
    %%{init: { 'theme': 'default', 'gitGraph': {'mainBranchName': 'master'}} }%%
    commit id: "m1"
    checkout master
    commit id: "[branch: master] m2"
    branch feature
    checkout feature
    commit id: "f1a"
    commit id: "[HEAD → feature] f2a"
```

Note how the rebasing changed the base of the `feature` branch from `m1` to `m2`. As a result, changes done in `m2` are now visible to the `feature` branch. But there is no merge commit, and the revision graph is simpler.

Also note how the first commit in the feature branch, previously shown as `f1`, is now shown as `f1a` after the rebase. Although both commits contain the same changes, other details — such as the parent commit — are different, making them two distinct Git objects with different SHA values. Similarly, `f2` and `f2a` are also different. Thus, the history of the entire `feature` branch has changed after the rebase.

**Because rebasing rewrites the commit history of your branch, it's important to use it carefully.** You should avoid rebasing branches that you’ve already shared with others, because rewriting published history can cause confusion and conflicts for anyone else working on the same branch.

### T7L3. Copying Specific Commits

***Cherry-picking* is a Git operation that copies over a specific commit** from one branch to another.

This lesson covers that part.

****[Cherry-picking]** is another way to synchronise branches, by applying specific commits from one branch onto another.**

Unlike merging or rebasing — which bring over all changes since the branches diverged — cherry-picking lets you choose individual commits and apply just those, one at a time, to your current branch. This is useful when you want to bring over a bug fix or a small feature from another branch without merging the entire branch history.

Because cherry-picking copies only the chosen commits, it creates new commits on your branch with the same changes but different SHA values.

Suppose we have the following revision graph, and we want to bring over the changes introduced in `m3` (in the `master` branch) onto the `feature` branch.

```
gitGraph
    %%{init: { 'theme': 'default', 'gitGraph': {'mainBranchName': 'master'}} }%%
    commit id: "m1"
    branch feature
    checkout feature
    commit id: "f1"
    checkout master
    commit id: "m2"
    commit id: "m3" type: HIGHLIGHT
    commit id: "[master] m4"
    checkout feature
    commit id: "[HEAD → feature] f2"
```

After cherry-picking `m3` onto the `feature` branch, the revision graph should look like the following:

```
gitGraph
%%{init: { 'theme': 'default', 'gitGraph': {'mainBranchName': 'master'}} }%%
    commit id: "m1"
    branch feature
    checkout feature
    commit id: "f1"
    checkout master
    commit id: "m2"
    commit id: "m3" type: HIGHLIGHT
    commit id: "[master] m4"
    checkout feature
    commit id: "f3"
    commit id: "[HEAD → feature] m3a" type: HIGHLIGHT
```

Note how it makes the changes done in `m3` available (from now on) in the `feature` branch, with minimal changes to the revison graph.

Also note that the new commit `m3a` contains the same changes as `m3`, but it will a different Git object with a different SHA value.

**Cherry-picking is another Git operation that can result in conflicts** i.e., if the changes in the cherry-picked commit conflicts with the changes in the receiving branch.

**At this point**: Now you can bring over changes in one branch to another, in a local repository.

**What's next**: [Tour 8: Working with Remote Branches](https://se-education.org/se-book/gitAndGithub/trail/remoteBranches/)

Tour 8: Working with Remote Branches

**Destination**: To be able to synchronise branches in the local repo with a remote repo.

**Motivation**: It is useful to be able to have another copy of branches on a remote repo.

**Lesson plan**:

**Local branches can be replicated in a remote**.

**[T8L1. Pushing Branches to a Remote](#t8l1-pushing-branches-to-a-remote)** covers that part.

**Branches in a remote can be replicated in the local repo**, and maintained in sync with each other.

**[T8L2. Pulling Branches from a Remote](#t8l2-pulling-branches-from-a-remote)** covers that part.

Often, you'll need to **delete a branch in a remote repo** after it has served it purpose.

**[T8L3. Deleting Branches from a Remote](#t8l3-deleting-branches-from-a-remote)** covers that part.

Occasionally, you might need to **rename a branch in a remote repo**.

**[T8L4. Renaming Branches in a Remote](#t8l4-renaming-branches-in-a-remote)** covers that part.

### T8L1. Pushing Branches to a Remote

**Local branches can be replicated in a remote**.

This lesson covers that part.

**Pushing a copy of a local branches to the corresponding remote repo makes those branches available remotely.**

In a previous lesson, we saw how to push the default branch to a remote repository and have Git set up tracking between the local and remote branches using a remote-tracking reference. **Pushing any other local branch to a remote works the same way as pushing the default branch — you simply specify the target branch instead of the default branch.** Pushing any new commits in any local branch to a corresponding remote branch is done similarly as well.

```
gitGraph BT:
    %%{init: { 'theme': 'default', 'gitGraph': {'mainBranchName': 'master'}} }%%
    commit id: "m1"
    branch bug-fix
    checkout master
    commit id: "[origin/master][HEAD → master] m2"
    checkout bug-fix
    commit id: "[bug-fix] b1"
    checkout master
```

[`bug-fix` branch does not exist in the remote `origin`]

→

```
gitGraph BT:
    %%{init: { 'theme': 'default', 'gitGraph': {'mainBranchName': 'master'}} }%%
    commit id: "m1"
    branch bug-fix
    checkout master
    commit id: "[origin/master][HEAD → master] m2"
    checkout bug-fix
    commit id: "[origin/bug-fix][bug-fix] b1"
    checkout master
```

[after pushing `bug-fix` branch to origin,

and setting up a remote-tracking branch]

**[HANDS-ON: Push locla branches to remote]**

> [!important] Important
> **1** **Fork the [samplerepo-company](https://github.com/se-edu/samplerepo-company)** to your GitHub account. When doing so, ==un-tick the `Copy the master branch only` option==.
>
> After forking, go to the fork and ensure both branches (`master`, and `track-sales`) are in there.
>
> **2** **Clone the fork** to your computer. It should look something like this:
>
> ```
> gitGraph BT:
>     %%{init: { 'theme': 'default', 'gitGraph': {'mainBranchName': 'master'}} }%%
>     commit id: "m1"
>     commit id: "m2"
>     branch track-sales
>     checkout track-sales
>     commit id: "[origin/track-sales] s1"
>     checkout master
>     commit id: "[origin/master][origin/HEAD][HEAD → master] m3"
> ```
>
> > [!info] Info
> > The `origin/HEAD` remote-tracking ref indicates where the `HEAD` ref is in the remote `origin`.
>
> **3** **Create a new branch `hiring`, and add a commit to that branch.** The commit can contain any changes you want.
>
> > [!tip] Tip
> > Here are the commands you can run in the terminal to do this step in on shot:
> >
> > ```bash
> > git switch -c hiring
> > echo "Receptionist: Pam" >> employees.txt
> > git commit -am "Add Pam to employees.txt"
> > ```
>
> ```
> gitGraph BT:
>     %%{init: { 'theme': 'default', 'gitGraph': {'mainBranchName': 'master'}} }%%
>     commit id: "m1"
>     commit id: "m2"
>     branch track-sales
>     checkout track-sales
>     commit id: "[origin/track-sales] s1"
>     checkout master
>     commit id: "[origin/master][origin/HEAD][master] m3"
>     branch hiring
>     checkout hiring
>     commit id: "[HEAD → hiring] h1"
> ```
>
> The resulting revision graph should look like the one above.
>
> **4** **Push the `hiring` branch to the remote.**
>
> **CLI**
>
> You can use the usual `git push <remote> -u <branch>` command to push the branch to the remote, and set up a remote-tracking branch at the same time.
>
> ```bash
> git push origin -u hiring
> ```
>
> **Sourcetree**
>
> ![sourcetreeRightClickToPush](assets/gitAndGithub/sourcetreeRightClickToPush.png)
>
> **5** **Verify the branch has been pushed to the remote** by visiting the fork on GitHub, and looking for the `origin/hiring` remote-tracking ref in the local repo.
>
> **done!**

### T8L2. Pulling Branches from a Remote

**Branches in a remote can be replicated in the local repo**, and maintained in sync with each other.

This lesson covers that part.

Sometimes we need to create a local copy of a branch from a remote repository, make further changes to it, and keep it synchronised with the remote branch. Let's explore how to handle this in a few common use cases:

****Use case 1:**** **Working with branches that already existed in the remote repo when you cloned it to your computer.**

**When you clone a repository,**

1. **Git checks out the default branch.** You can start working on this branch immediately. This branch is tracking the default branch in the remote, which means you easily synchronise changes in this branch with the remote by pulling and pushing.
2. **Git also *fetches* all the other branches from the remote.** These other branches are not immediately available as local branches, but they are visible as remote-tracking branches. **You can think of remote-tracking branches as read-only references** to the state of those branches in the remote repository at the time of cloning. They allow you to see what work has been done on those branches without yet making local copies of them. **To work on one of these branches, you can create a new local branch based on the remote-tracking branch.** Once you do this, your local branch will usually be configured to track the corresponding branch on the remote, so you can easily synchronise your work later.

**[HANDS-ON: Work with a branch that existed in the remote]**

> [!important] Important
> This hands-on practical **uses the same [samplerepo-company](https://github.com/se-edu/samplerepo-company) repo** you used in [Lesson T8L1. Pushing Branches to a Remote](https://se-education.org/se-book/gitAndGithub/remoteBranchPush/index.html). Fork and clone it if you haven't done that already.
>
> **1** **Verify that the remote-tracking branch `origin/track-sales` exists in the local repo, but there is no local copy of it.**
>
> **CLI**
>
> You can use the `git branch -a` command to list all local and tracking branches.
>
> ```bash
> git branch -a
> ```
>
> **⤷**
>
> ```bash
> * hiring
>   master
>   remotes/origin/HEAD -> origin/master
>   remotes/origin/hiring
>   remotes/origin/master
>   remotes/origin/track-sales
> ```
>
> > [!tip] Tip
> > The `*` in the output above indicates the currently active branch.
>
> Note how there is no `track-sales` in the list of branches (i.e., no local branch named `track-sales`), but there is a `remotes/origin/track-sales` (i.e., the remote-tracking branch)
>
> **Sourcetree**
>
> Observe how the branch `track-sales` appear under `REMOTES` → `origin` but not under `BRANCHES`.
>
> ![sourcetreeCheckRemoteTrackingBranch](assets/gitAndGithub/sourcetreeCheckRemoteTrackingBranch.png)
>
> **2** **Create a local copy of the remote branch `origin/track-sales`**.
>
> **CLI**
>
> You can use the `git switch -c <branch> <remote-branch>` command for this e.g.,
>
> ```bash
> git switch -c track-sales origin/track-sales
> ```
>
> **Sourcetree**
>
> Locate the `track-sales` remote-tracking branch (look under `REMOTES` → `origin`), right-click, and choose `Checkout...`.
> ![sourcetreeRightClickToCheckout](assets/gitAndGithub/sourcetreeRightClickToCheckout.png)
>
> In the next dialog, choose as follows:
> ![sourcetreeBranchCheckoutDialog](assets/gitAndGithub/sourcetreeBranchCheckoutDialog.png)
>
> The above command/action does several things:
>
> 1. Creates a new branch `track-sales`.
> 2. Sets the new branch to track the remote branch `origin/track-sales`, which means the local branch ref `track-sales` will also move to where the `origin/track-sales` is.
> 3. Switch to the newly-created branch i.e., makes it the current branch.
>
> **3** **Add a commit to the `track-sales` branch and push to the remote**, to verify that the local branch is tracking the remote branch.
>
> > [!tip] Tip
> > Commands to perform this step in one shot:
> >
> > ```bash
> > echo "5 reams of paper" >> sales.txt
> > git commit -am "Update sales.txt"
> > git push origin track-sales
> > ```
>
> **done!**

****Use case 2:**** **Working with branches that were added to the remote repository after you cloned it** e.g., a branch someone else pushed to the remote after you cloned.

**Simply fetch to update your local repository with information about the new branch.** After that, you can create a local copy of it and work with it just as you did in Use Case 1.

### T8L3. Deleting Branches from a Remote

Often, you'll need to **delete a branch in a remote repo** after it has served it purpose.

This lesson covers that part.

**To delete a branch in a remote repository, you simply tell Git to remove the reference to that branch from the remote.** This does not delete the branch from your local repository — it only removes it from the remote, so others won’t see it anymore. This is useful for cleaning up clutter in the remote repo e.g., delete old or merged branches that are no longer needed on the remote.

**[HANDS-ON: Delete (and restore) branches in a remote]**

> [!important] Important
> **1** **Fork the [samplerepo-books](https://github.com/se-edu/samplerepo-books)** to your GitHub account. When doing so, ==un-tick the `Copy the master branch only` option==.
>
> After forking, go to the fork and ensure all three branches are in there.
>
> **2** **Clone the fork** to your computer.
>
> **3** **Create a local copy of the `fantasy` branch** in your clone.
>
> Follow instructions in [Lesson T8L1. Pushing Branches to a Remote](https://se-education.org/se-book/gitAndGithub/remoteBranchPush/index.html).
>
> **4** **Delete the remote branch `fantasy`.**
>
> **CLI**
>
> You can use the `git push <remote> --delete <branch>` command to delete a branch in a remote. This is like pushing changes in a branch to a remote, except we request the branch to be deleted instead by adding the `--delete` switch.
>
> ```bash
> git push origin --delete fantasy
> ```
>
> **Sourcetree**
>
> Locate the remote branch under `REMOTES` → `origin`, right-click on the branch name, and choose `Delete...`:
>
> ![sourcetreeRightClickToDelete](assets/gitAndGithub/sourcetreeRightClickToDelete_102023.png)
>
> **5** **Verify the branch was deleted** from the remote, by going to the fork on GitHub and checking the branches page `https://github.com/{YOUR_USERNAME}/samplerepo-books/branches`
> e.g., `https://github.com/johndoe/samplerepo-books/branches`.
>
> **Also verify the local copy has not been deleted**.
>
> **6** **Restore the remote branch from the local copy.**
>
> Push the local branch to the remote, while enabling the tracking option (as if pushing the branch to the remote for the first time), as covered in [Lesson T8L1. Pushing Branches to a Remote](https://se-education.org/se-book/gitAndGithub/remoteBranchPush/index.html).
>
> > [!info] Info
> > In the above steps, we first created a local copy of the branch before deleting it in the remote repo. Doing so is optional.
> > **You can delete a remote branch without ever checking it out locally** — you just need to know its name on the remote. Deleting the remote branch directly without creating a local copy is **recommended if you simply want to clean up a remote branch you no longer need.**
>
> **done!**

### T8L4. Renaming Branches in a Remote

Occasionally, you might need to **rename a branch in a remote repo**.

This lesson covers that part.

**You can't rename remote branches in place. Instead, you create a new branch with the desired name and delete the old one.** This involves renaming your local branch to the new name, pushing it to the remote (which effectively creates a new remote branch), and then removing the old branch from the remote. This ensures the remote reflects the updated name while preserving the commit history and any work already done on the branch.

**[HANDS-ON: Rename branches in a remote]**

> [!important] Important
> This hands-on practical can be done using the fork and the clone of the [samplerepo-books](https://github.com/se-edu/samplerepo-books) that you created in [Lesson T8L3. Deleting Branches from a Remote](https://se-education.org/se-book/gitAndGithub/remoteBranchDelete/index.html).
>
> **Rename the branch `fantasy`** in the remote (i.e., your fork) to `fantasy-books`.
>
> Here are the steps:
>
> 1. Ensure you are in the `master` branch.
> 2. Create a local copy of the remote-tracking branch `origin/fantasy`.
> 3. Rename the local copy of the branch to `fantasy-books`.
> 4. Push the renamed local branch to the remote, while setting up tracking for the branch as well.
> 5. Delete the remote branch.
>
> **CLI**
>
> ```bash
> git switch master                     # ensure you are on the master branch
> git switch -c fantasy origin/fantasy  # create a local copy, tracking the remote branch
> git branch -m fantasy fantasy-books   # rename local branch
> git push -u origin fantasy-books      # push the new branch to remote, and set it to track
> git push origin --delete fantasy      # delete the old branch
> ```
>
> You can run the `git log --oneline --decorate --graph --all` to check the revision graph after each step. The final outcome should be something like the below:
>
> ```bash
> * 355915c (HEAD -> fantasy-books, origin/fantasy-books) Add fantasy.txt
> | * 027b2b0 (origin/master, origin/HEAD, master) Merge branch textbooks
> |/|
> | * a6ebaec (origin/textbooks) Add textbooks.txt
> |/
> * d462638 Add horror.txt
> ```
>
> **Sourcetree**
>
> Perform the above steps (each step was covered in a previous lesson).
>
> **done!**

**At this point**: You should now be able to work with branches in a remote repo, and keep them synchronised with branches in the local repo.

**What's next**: coming soon ...
