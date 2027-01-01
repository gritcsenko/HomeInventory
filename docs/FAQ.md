# Frequently asked questions

This page is for developers. It explains how to build, run and test the application, and how to change the charts and the coverage comment.

## How do I build this?

Install Visual Studio 2026 18.13+, Visual Studio Code, or JetBrains Rider. You will also need to have .NET 11.0 SDK installed. Check [global.json](../src/HomeInventory/global.json) for the current minimum required version.

## How do I run this?

The API signs access tokens with a secret key and does not start without one. Create your own key of at least 32 bytes and keep it out of the repository. For development, store it in the user secrets. Run in `src/HomeInventory`:

```bash
dotnet user-secrets set "JwtOptions:Secret" "$(openssl rand -base64 32)" --project HomeInventory.Api
```

```bash
dotnet run --project HomeInventory.Api
```

In other environments, set the `JwtOptions__Secret` environment variable.

## How do I run mutation tests?

[Stryker.NET](https://stryker-mutator.io/docs/stryker-net/introduction/) makes small changes (mutants) in `HomeInventory.Core` and runs the unit tests against each one. A mutant that survives shows code that no test checks. To run it:

```bash
cd src/HomeInventory/HomeInventory.Tests
dotnet tool restore
dotnet stryker
```

The [mutation testing workflow](../.github/workflows/mutation-testing.yml) does the same every day when `main` has new commits. You can also start it by hand for any branch. The summary of the run shows the score of each file, and the `MutationReport` artifact shows each mutant. A low score does not fail the run.

Stryker.NET tests many mutants in one process, so a mutant can be reported as killed because of an earlier one. The score can be slightly too high.

## How do I find flaky tests?

A flaky test fails and then passes on the same code. When tests fail in the [build](../.github/workflows/build.yml), it runs them again and names those that passed the second time. The check still fails.

The [flaky tests workflow](../.github/workflows/flaky-tests.yml) runs all tests 5 times every day. You can also start it by hand for any branch. Each run has its own seed, which changes the order of the tests. The summary shows which tests failed with which seed, and the `FlakyTests` artifact has the reports of all runs. To run the tests in the same order again, pass the seed. The generated test data is new in every run:

```bash
cd src/HomeInventory
dotnet test -c Release --seed 11
```

## How do I change the charts and the coverage comment?

C# scripts in [.github/scripts](../.github/scripts) draw the activity, build history and code coverage charts of the [main README](../README.md), write the comment with the coverage changes of a pull request, and convert the [architecture page](architecture/README.adoc) for the website. The [build](../.github/workflows/build.yml) runs them. It fails the unit test check of a pull request if the total line, branch or method coverage is lower than in `main`. It also fails the unit test check of every build if the total line coverage is below 60%. Each script starts with a comment that describes its arguments. The logic is in `Reports` and its tests are in `Tests`.

To edit and test them in an IDE, open the solution and use the `HomeInventory.Scripts` project. To run the tests without an IDE:

```bash
dotnet run --file .github/scripts/tests.cs
```

The `.editorconfig` of the scripts is a symbolic link. On Windows, allow symbolic links (for example with Developer Mode) and turn on `core.symlinks` when you clone:

```bash
git clone -c core.symlinks=true https://github.com/gritcsenko/HomeInventory.git
```
