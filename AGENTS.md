# Working on Miqat

Miqat is an offline Persian Windows application for prayer times and Adhan. The current phase covers the C# solution and test infrastructure. Feature implementation requires separate authorization.

## Permanent development rules

1. At the start of every session, read all project documentation. Start here, then read [PROJECT.md](PROJECT.md), [ARCHITECTURE.md](ARCHITECTURE.md), [ROADMAP.md](ROADMAP.md), [DECISIONS.md](DECISIONS.md), [TASKS.md](TASKS.md), [CHANGELOG.md](CHANGELOG.md) and [DESIGN.md](DESIGN.md).
2. Carry out approved development tasks autonomously.
3. Write modular, clean, testable and extensible code.
4. Keep the astronomical calculation engine independent of the graphical interface. It must run and be testable without launching the desktop application.
5. Obtain the product owner's approval before changing any confirmed product decision. Mark unconfirmed technical choices as proposed.
6. Reserve all user interface, visual design and visual identity decisions for the product owner. Record approved guidance in DESIGN.md.
7. After completing relevant work, update TASKS.md, DECISIONS.md and CHANGELOG.md with the tasks completed, decisions made and changes delivered. Keep affected documentation consistent.
8. Build the software and run its tests after significant code changes.
9. Use Git for version control and make meaningful commits.
10. Keep project files and modifications within `D:\Projects\Miqat`.
11. Request approval before destructive operations, system configuration changes or major architectural changes.
12. Verify the result before reporting a task as complete.
13. Use UTF-8 for all documentation and English for terminal reports.
14. Report errors, failed tests, blockers, assumptions and unresolved decisions clearly.
