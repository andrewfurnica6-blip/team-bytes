# Team Bytes: OOP Workshop

Group project for the **Object-Oriented Programming** workshop (SDU Software Engineering, Sønderborg, 23-27 November 2026).
We are building a console application for **Sønderborg Library's digital media platform**: e-books, movies, songs, video games, apps, podcasts and images, used by Borrowers, Employees and Admins. The full brief is in [`doc/project_specification.md`](doc/project_specification.md).

## Team

| Member | GitHub | Role in Sprint 1 |
|---|---|---|
| Bogdan Furnica | [@andrewfurnica6-blip](https://github.com/andrewfurnica6-blip) | Created the repo, the C# project and the LaTeX editor |
| Fabio Telesca | [@FabioT551](https://github.com/FabioT551) | Pull and verify the build |
| *Teammate 3* | *@username* | Pull and verify the build |

## Build, test and run

Requires the [.NET SDK](https://dotnet.microsoft.com/download) 8.0 or newer.

```bash
git clone https://github.com/andrewfurnica6-blip/team-bytes.git
cd team-bytes
dotnet build
dotnet test TeamBytes.sln
dotnet run --project src
```

Warnings are treated as errors (the workshop asks for code that compiles without warnings). Every push is also built by GitHub Actions (**Build C#** workflow).

## Repository layout

Follows the structure proposed in the workshop handout:

```
team-bytes/
├── README.md
├── TeamBytes.sln
├── doc/project_specification.md   program specification from the handout
├── var/data.csv                   data file (used from Sprint 3 / Extension 3)
├── src/                           C# console project (Presentation / Domain / Persistence come in Sprint 3)
├── test/                          unit test project (Sprint 4)
├── latex/                         our report, written in LaTeX
│   ├── report.tex                 main document
│   ├── sections/sprintN.tex       one file per sprint
│   └── figures/                   images used in the report
└── site/                          the browser-based LaTeX editor (GitHub Pages)
```


## Sprints

- [x] **Sprint 1**: Project creation (repo, collaborators, C# project, README)
- [x] **Sprint 2**: Requirements, verb-noun analysis, CRC cards, UML class diagram (Mermaid)
- [x] **Sprint 3**: Implement the class diagram in C#
- [x] **Sprint 4**: Unit tests
- [ ] **Extensions**: E1 capabilities, E2 sorting, E3 persistence, E4 borrow/return, E5 authentication

Work for Sprint 2 onwards goes on a feature branch and is merged into `main` with a pull request.
