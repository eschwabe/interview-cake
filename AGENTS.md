# AGENTS.md

Guidance for coding agents working in this repository.

## Overview

C# console app with one class per Interview Cake problem. It is an old-style .NET Framework 4.5.2 project, so it builds with MSBuild on Windows, not with a plain `dotnet build` on Linux or macOS.

## Commands

```bat
msbuild InterviewConsole\InterviewConsole.sln /p:TargetFrameworkVersion=v4.8
```

```sh
dotnet test InterviewConsole/tests    # unit tests; any OS with the .NET 10 SDK
```

CI runs both on Windows.

## Conventions

- A new problem is a class that implements `IProblem` (`Name` and `Run()`), in its own file in `InterviewConsole/InterviewConsole/`.
- Add the file as a `<Compile Include="..." />` entry in `InterviewConsole.csproj`; files are not picked up automatically.
- Add an instance to the list in `Program.cs` to run it. Most entries there are commented out on purpose.

- Add tests in `InterviewConsole/tests/`. That project compiles the problem files itself, except `Program.cs`, so make the method under test `internal` rather than `private`, and have it return its result instead of printing it.
- The test project isn't in the solution, because the `TargetFrameworkVersion` override would break it.

## Pitfalls

- The app ends with `Console.ReadLine()`, so it waits for input when run from a script.

Changes to `main` go through a pull request.
