# Interview Cake practice

C# solutions to practice problems from [Interview Cake](https://www.interviewcake.com/), such as rotated arrays, linked lists, stacks and queues, dynamic programming and graph coloring. Kept for reference.

## Layout

Each problem is one class in `InterviewConsole/InterviewConsole/` that implements `IProblem`: a `Name` and a `Run()` that prints its examples. `Program.cs` runs the problems in its list.

## Run

Requires Windows with Visual Studio or the MSBuild tools. The project targets .NET Framework 4.5.2.

1. Open `InterviewConsole/InterviewConsole.sln`.
2. In `Program.cs`, uncomment the problems to run. Only `GraphColoring` is on by default.
3. Start the project. It waits for Enter before closing.

From a developer command prompt, on a machine with only a newer .NET Framework:

```bat
msbuild InterviewConsole\InterviewConsole.sln /p:TargetFrameworkVersion=v4.8
```

## Test

The unit tests compile the solution classes directly, so they run on Windows, macOS and Linux with the [.NET 10 SDK](https://dotnet.microsoft.com/download):

```sh
dotnet test InterviewConsole/tests
```

CI builds the solution and runs the tests.

## License

[MIT](LICENSE) for the solutions.
