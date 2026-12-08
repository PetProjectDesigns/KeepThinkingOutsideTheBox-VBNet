# Keep Thinking Outside the Box: VB.NET Practice Projects

Companion source code for the VB.NET book
*Keep Thinking Outside the Box: A Beginner's Guide To VB.NET For ADHD Brains*.

**Looking for the code from Chapters 2 to 13?** It is in the [`Chapter-Examples`](Chapter-Examples/) folder: every code listing from those chapters, ready to run. Open [`Chapter-Examples-Guide.html`](Chapter-Examples/Chapter-Examples-Guide.html) in your browser for a readable version of its README and the "does not compile" notes.

**Chapter 14** has nine complete Windows Forms applications. Every one is a small tool you can keep and actually use. They are the `Project-01` to `Project-09` folders here.

---

## What you need

- **Visual Studio Community** (free) with the **.NET desktop development** workload ticked during installation, or
- the **.NET SDK** and any editor, if you prefer the command line.

The projects are Windows Forms applications, so they run on **Windows**.

---

## Step 1: Get the code

**New to GitHub? You do not need an account and you do not need Git.**

1. Click the green **Code** button near the top of this page.
2. Choose **Download ZIP**.
3. Unzip it somewhere you will find again. Your Desktop is fine.

Windows sometimes marks downloaded ZIP files as untrusted, which makes Visual Studio behave strangely. If anything looks odd, **right-click the ZIP before you extract it**, choose **Properties**, tick **Unblock**, press OK, and extract again.

---

## Step 2: Open one project

**Each project is completely independent.** You do not open all nine at once. Open the single one you are interested in.

Go into that project's folder and **double-click the `.vbproj` file**. Visual Studio opens with just that project loaded.

If double-clicking opens Notepad, open Visual Studio first, then **File > Open > Project/Solution**, and pick the `.vbproj` that way.

---

## Step 3: Run it

Press **F5**, or click the green **Start** button. The program builds and its window appears.

From a terminal instead, go into the project folder and run:

```
dotnet run
```

To stop it, close the program's window, or click the red **Stop** square in Visual Studio (Ctrl+C in a terminal).

---

## What is in each project folder

```
Project-01-FocusSessionTimer/
    Program.vb               <- the complete program, as printed in the book
    FocusSessionTimer.vbproj <- double-click this
    *.png                    <- screenshots of the finished program
```

There is no `Form1.vb`, no Designer file and no generated code: every one of these programs builds its window in code, which is why the book can print the entire thing and why you can read it top to bottom.

---

## The nine projects

| # | Project |
| --- | --- |
| 01 | [Focus Session Timer](Project-01-FocusSessionTimer/) |
| 02 | [Brain Dump Board](Project-02-BrainDumpBoard/) |
| 03 | [Body Double Checklist](Project-03-BodyDoubleChecklist/) |
| 04 | [Word Count Focus Pad](Project-04-WordCountFocusPad/) |
| 05 | [Priority Task Cards](Project-05-PriorityTaskCards/) |
| 06 | [Impulse Spending Log](Project-06-ImpulseSpendingLog/) |
| 07 | [Snippet Idea Vault](Project-07-SnippetIdeaVault/) |
| 08 | [Downloads Declutterer](Project-08-DownloadsDeclutterer/) |
| 09 | [My ADHD Dashboard](Project-09-AdhdDashboard/) |

The projects are a curriculum: later ones assume ideas from earlier ones, but each one **runs on its own**.

---

## Every project stands alone

No project here depends on any other. None of the nine projects uses a NuGet package and none has a project reference. **Copy any single folder anywhere on your machine and it still builds.**

(The `Chapter-Examples` folder is different: Chapter 10's examples use the `System.Data.SqlClient` package to talk to SQL Server LocalDB. Its README explains the one-time setup.)

---

## Building all of them at once

`!-BUILD-ALL.bat` builds every project in turn and then runs a headless test of all of them. You do not need it to use any single project. It is there so you can confirm the whole set compiles on your machine. You can also open `All-9-Projects.sln` in Visual Studio.

---

## Change everything

These are a starting point, not a finished product. The colours are the ones the author liked and the window sizes are guesses. Change the timer from 25 minutes to whatever actually works for you. Rewrite the messages. Delete a button you never press. A tool that fits you exactly is worth more than a tool that is well designed in general.

---

## Licence

[MIT](LICENSE). Use this code for anything you like, including your own projects and your own tools. Just keep the copyright notice with it. It comes with no warranty, which for a set of learning projects that move files around is worth reading literally.
