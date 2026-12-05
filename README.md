# zoo-legacy-app

Part of the demo for **[Feeding the Zoo: Keeping AI Instructions and Shared Standards Fresh Across GitHub Repos](https://dot-star.blogspot.com/)** on dot-star.
<!-- TODO: point the link at the post itself once it's published -->

> **Deliberately non-compliant.** This repo plays a mature codebase that
> predates the Zoo team's standards. Its first commits show the "before"; the
> onboarding PR shows what onboarding migrates, what it flags, and what it
> can't catch. Don't copy its habits.

Tracks the zoo's food inventory: how many days of each feed are left.

```bash
dotnet run --project src/Zoo.Inventory
dotnet test
```

## What's deliberately wrong

| Violation | Category | What onboarding should do |
| --- | --- | --- |
| Its own `.editorconfig` | Concatenation | Migrate it below the END marker |
| Its own `Directory.Build.props` (nullable off) | Native layering | Keep it; add the `zoo.props` import first |
| `.github/copilot-instructions.md` contradicting team rules | AI layering | Flag the contradictions |
| A homegrown `ci.yml` | Referenced | Keep it; offer the shared workflow |
| `pull_request_template.md` at the repo root | Copy once | Edge case: onboarding seeds a second template |
| MSTest instead of xUnit | Not file-shaped | Nothing: onboarding can't see it (the audit gap) |
