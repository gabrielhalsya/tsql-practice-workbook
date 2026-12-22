# Contributing to C# Fieldcraft

1. Keep examples focused on one learning objective.
2. Prefer the shared vehicle domain only when it makes the concept clearer; do not force every topic into the same model.
3. Add or update tests when behavior changes.
4. Keep money values as `decimal` and validate inputs at public boundaries.
5. Avoid unexplained abbreviations and misleading names.
6. Do not add a dependency for a problem the BCL already solves cleanly.
7. Update the topic map or exercise brief when adding a learning topic.
8. Be explicit when a sample is intentionally simplified or not production-ready.

Before submitting, run:

```bash
dotnet restore
dotnet build
dotnet test
```
