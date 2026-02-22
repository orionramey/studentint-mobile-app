# Mobile Application Development Using C#

> .NET MAUI mobile application for tracking academic terms, courses, and assessments.
> WGU C971 | .NET MAUI | **No MVVM** | SQLite-net | Plugin.LocalNotification v11.1.0

## Project Overview

>Application name:
> - StudentINT

This is a multi-screen mobile application built with **.NET Multi-platform App UI (MAUI)** for Univeristy students to track their academic progress. The application supports:

- Adding, editing, and deleting **academic terms**
- Managing up to **six courses per term** with instructor details, status tracking, and notes
- Tracking **two assessments per course** (one objective, one performance)
- **Local notifications** for course and assessment start/end dates
- **Sharing** course notes via email or SMS
- **SQLite** local database for persistent storage

## Project Status

<!-- Check boxes as requirements are completed UPDATE -->
| Requirement | Description | Status |
|:-----------:|-------------|:------:|
| **A.1** | GitLab(GL) Repository setup| todo |
| **A.2** | GL commit history | will be built over course of project |
| **B.1** | Wireframe — academic terms | todo |
| **B.2** | Wireframe — courses | todo |
| **B.3** | Wireframe — assessments | todo |
| **C.1** | Term interface (title, dates) | todo |
| **C.2** | Term detail view (list 6 courses) | todo |
| **C.3** | Course detail editing | todo |
| **C.4** | Course features (assessments, notes, notifications, sharing) | todo |
| **C.5** | Assessment interface | todo |
| **C.6** | Seed/evaluation data | todo |
| **D** | Wireframe change review |todo |
| **E** | Source file submission | todo |
| **F** | Professional communication | todo |

## Dependencies 

> [!CAUTION]
> Any controls specified as part of the Microsoft .NET MAUI Toolkit are allowed in the project. **All other external plugins and libraries are not allowed.**
> - Specific Example: **MVVM architecture** has been postponed until implementation in D242 Capstone
>     - [CommunityToolKit.Mvvm](https://learn.microsoft.com/en-us/dotnet/communitytoolkit/mvvm/) package, see link for details
Since we are not using MVVM architecture: 

| Plugin | Purpose |
|--------|---------|
| [.NET MAUI Community Toolkit](https://learn.microsoft.com/en-us/dotnet/communitytoolkit/maui/) | src docs for UI controls & helpers |
<!-- see actual URL page for website as it was masked to WGU. no point in linking -->
| `DatePicker` | Date selection for terms, courses, assessments |
| `Picker` | Course status selection |
| `Plugin.LocalNotification` | Start/end date alerts |
| `Share` | Share notes via email/SMS |
| `SQLite-net` | Local database ORM |

## Repo Structure 
TODO want to create a diagram maybe using *mermaid.io* or is there a native solution in *GH*?

## Application User Experience

> [!NOTE]
> Intended features and functionality captured in folder: [/Documentation/Wireframe](Documentation/Wireframe)
> - See [Wireframe readme](Documentation/Wireframe/_Wireframe_-_README.md__.png) for context, see [Wireframe & Change Log](Documentation/Wireframe/README.md)

> [!TODO] 
> 1. Describe intended user *interaction* w/ repository.[^1]
> 2. Map Requirements to actionable items [^2]//link to be added to requirements 
> 3. Formatting/Styling[^3]

[^1]: Create respective *skeleton repo* as **requirements** are realized
1. Determine repo structure
2. Determine user access pattern

> [!TIP]
> **External references**
> - [GitHub Markdown syntax](https://docs.github.com/en/get-started/writing-on-github/getting-started-with-writing-and-formatting-on-github/basic-writing-and-formatting-syntax)
> - [Git setup guide](https://docs.github.com/en/get-started/git-basics/set-up-git)
> - [GitHub footnotes](https://docs.github.com/en/get-started/writing-on-github/getting-started-with-writing-and-formatting-on-github/basic-writing-and-formatting-syntax#footnotes)

> **Internal documentation**
> - [Documentation Index](Documentation/README.md)
> - [Full Requirements / Rubric](Documentation/Requirements.md)
> - [Wireframe & Change Log](Documentation/Wireframe/README.md)
