# Working on Miqat

Miqat is an offline Persian Windows application for prayer times and Adhan. The owner has authorized the C# infrastructure, the six-event calculation engine and offline city/date selection in the developer console. See DECISIONS.md for scope. Additional feature implementation requires separate authorization.

## Permanent development rules

1. At the start of every session, read this file and all project documentation listed in [README.md](README.md).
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

## Permanent, confirmed portability policy

Miqat must be transferable at every stage to another OpenAI account, AI provider, model, coding agent or human developer.

1. Preserve all essential project knowledge in the local repository so a successor can work without AI chat history.
2. Record architectural decisions, requirements, research, assumptions and significant changes in the local files identified in [README.md](README.md).
3. Avoid unnecessary dependencies on proprietary AI services, accounts and APIs.
4. Keep building, running, testing and maintenance possible with standard development tools and without AI.
5. Document every significant product-owner decision. Place approved UI, graphic and visual identity guidance in [DESIGN.md](DESIGN.md) and link it from the decision record.
6. After each significant development phase, update [STATUS.md](STATUS.md) with the verified state and [HANDOFF.md](HANDOFF.md) with instructions for continuing.
7. Write documentation that both human developers and other AI agents can understand without account-specific context.
8. Keep passwords, API keys, access tokens and account login details out of source code, documentation and Git history.
