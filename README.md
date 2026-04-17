# StudentINT — C971 (Mobile Application Development)

> The origin project for [**StudentINT**](https://github.com/orionramey/studentint) — a standalone .NET MAUI + SQLite mobile app that was later evolved into the hybrid-stack capstone with an ASP.NET Core API and PostgreSQL.

> **Looking for the full system?** → [**orionramey/studentint**](https://github.com/orionramey/studentint) (MAUI + API + Postgres, deployed to Railway, 24 xUnit tests, video walkthroughs).
> This repo preserves the mobile-only predecessor — useful if you want to see how the project grew from a local-storage MVP into a production hybrid stack.

[![License](https://img.shields.io/badge/license-MIT-blue?style=flat-square)](LICENSE)

---

## What this project is

A single-developer .NET MAUI mobile app for tracking academic progress. Every feature below runs on-device with no backend:

- Add, edit, delete **academic terms**
- Manage up to **six courses per term** with instructor details, status tracking, and notes
- Track **two assessments per course** (one objective, one performance)
- **Local notifications** for course and assessment start/end dates
- **Share** course notes via email or SMS
- **SQLite** local database for persistent storage

## Constraints that shaped the code

C971 had two rules that directly shaped the architecture — both are worth calling out because they explain some of the "non-obvious" choices a reader will find:

1. **No MVVM.** The CommunityToolkit.Mvvm package was explicitly disallowed. All page code runs in code-behind with direct data binding. The [capstone](https://github.com/orionramey/studentint) lifts this constraint and moves to MVVM.
2. **Only the .NET MAUI Community Toolkit controls were permitted** — no third-party plugins except `Plugin.LocalNotification` (for alerts), `SQLite-net` (storage), and `Share` (note sharing).

## Dependencies

| Plugin | Purpose |
|--------|---------|
| [.NET MAUI Community Toolkit](https://learn.microsoft.com/en-us/dotnet/communitytoolkit/maui/) | UI controls and helpers |
| `DatePicker` / `Picker` (built-in) | Date selection; course status selection |
| `Plugin.LocalNotification` v11.1.0 | Course and assessment start/end alerts |
| `Share` (MAUI built-in) | Share notes via email / SMS |
| `SQLite-net` | Local database ORM |

## Requirements coverage

| Requirement | Description | Status |
|:-----------:|-------------|:------:|
| **A.1** | GitLab repository setup | DONE |
| **A.2** | Commit history (across course) | DONE |
| **B.1–B.3** | Wireframes — terms, courses, assessments | DONE |
| **C.1** | Term interface (title, dates) | DONE |
| **C.2** | Term detail view (6 courses) | DONE |
| **C.3** | Course detail editing | DONE |
| **C.4** | Course features (assessments, notes, notifications, sharing) | DONE |
| **C.5** | Assessment interface | DONE |
| **C.6** | Seed / evaluation data | DONE |
| **D** | Wireframe change review | DONE |
| **E** | Source file submission | DONE |
| **F** | Professional communication | DONE |

## Build & run

```bash
# Windows target
dotnet build StudentINT/StudentINT/StudentINT.csproj -f net8.0-windows10.0.19041.0
dotnet run --project StudentINT/StudentINT/StudentINT.csproj -f net8.0-windows10.0.19041.0

# Android target (requires Android workload)
dotnet build StudentINT/StudentINT/StudentINT.csproj -f net8.0-android
```

## Wireframes and process

- Full wireframe set and change log: [`Documentation/Wireframe/`](Documentation/Wireframe/)
- The academic source-of-truth for this project (issues, MRs, commit history) lives on WGU's private GitLab; this mirror contains the code and documentation artifacts.

## How this relates to the Capstone

The Capstone ([studentint](https://github.com/orionramey/studentint)) took the mobile app seen here and:

- Added an **ASP.NET Core 8 Web API** with JWT auth and BCrypt password hashing
- Swapped local-only SQLite for an **online PostgreSQL 16** backing store (SQLite remains as the offline cache)
- Introduced the `AcademicRecord` abstract base class with cascade-delete relationships
- Added **24 xUnit tests** across controllers, models, services, and validation
- Containerized the API with a multi-stage **Docker** build and **docker-compose** dev stack
- Deployed to **Railway** with managed Postgres — live URL: https://studentint-deploy-production.up.railway.app
- Adopted **MVVM** via CommunityToolkit.Mvvm (lifting the C971 constraint)
- Ran the whole build as 4 Agile/Scrum sprints with 18 issues and 11 graded commits

If you came here first, that's the next logical stop.

## License

MIT — see [`LICENSE`](LICENSE).
