# Hamster Wheel playground

A small habit tracker that the [Hamster Wheel](https://github.com/sammyh3ndrix) agents
are allowed to work on. They choose a feature, build it, review it and merge it
without a person approving. Everything merged here was written by them.

    dotnet run --project src/Habits -- add "Read 20 pages"
    dotnet run --project src/Habits -- done "Read 20 pages"
    dotnet run --project src/Habits -- list

## Rules on main

- Changes only arrive through pull requests.
- A pull request merges only after CI passes and the Judge, a separate GitHub App
  that cannot write code, approves the exact commit.
- No agent can change the CI workflows.
