# CampusLending

Use this folder as the shared parent for the guided projects:

```text
CampusLending/
  CampusLending/           # console app, Chapters 3–8
  CampusLending.Tests/     # Chapter 8
  CampusLendingWeb/        # Chapters 9–10
  CampusLendingWeb.Tests/  # Chapters 9–10
  .config/dotnet-tools.json # Chapter 10
```

The Chapter 3 equipment starter is included in the inner `CampusLending/` folder. Open that folder in VS Code and run:

```bash
dotnet run
```

It contains `CampusLending.csproj`, `Program.cs`, and `Equipment.cs`. The project builds, but `Borrow()` and `Return()` return `false` until you implement their TODOs during the first part of Chapter 3. Add rental prices, names, validated accessors, and constructor overloads in the following parts of that chapter. Continue the same app across chapters. Run commands that refer to the shared parent from this outer folder; create the other projects when introduced in the course.

Commit and push your work using the [repository instructions](../README.md#commit-and-push).
