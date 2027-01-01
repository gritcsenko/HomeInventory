# HomeInventory

Inventory management for home

## Statuses

[![License](https://img.shields.io/badge/license-MIT-blue.svg)](https://github.com/gritcsenko/HomeInventory/blob/main/LICENSE)

[![CI Build](https://github.com/gritcsenko/HomeInventory/actions/workflows/build.yml/badge.svg)](https://github.com/gritcsenko/HomeInventory/actions/workflows/build.yml?query=branch%3Amain)
[![Code coverage](https://gritcsenko.github.io/HomeInventory/reports/coverage/badge_combined.svg)](https://gritcsenko.github.io/HomeInventory/reports/coverage/)
[![Mutation testing](https://github.com/gritcsenko/HomeInventory/actions/workflows/mutation-testing.yml/badge.svg)](https://github.com/gritcsenko/HomeInventory/actions/workflows/mutation-testing.yml?query=branch%3Amain)
[![CodeQL](https://github.com/gritcsenko/HomeInventory/workflows/CodeQL/badge.svg)](https://github.com/gritcsenko/HomeInventory/actions?query=workflow%3ACodeQL)
[![OpenSSF Scorecard](https://api.scorecard.dev/projects/github.com/gritcsenko/HomeInventory/badge)](https://scorecard.dev/viewer/?uri=github.com/gritcsenko/HomeInventory)
[![Scorecard findings](https://img.shields.io/badge/Scorecard-open_findings-informational?logo=github)](https://github.com/gritcsenko/HomeInventory/security/code-scanning?query=is%3Aopen+branch%3Amain+tool%3AScorecard)

![.NET 11.0](https://img.shields.io/badge/Version-11.0-informational?logo=dotnet)
![Built With Docker](https://img.shields.io/badge/Built_With-Docker-informational?logo=docker)
[![Release strategy](https://img.shields.io/badge/Release%20strategy-GitHub_flow-informational.svg)](https://githubflow.github.io/)
[![GitHub Release Date](https://img.shields.io/github/release-date/gritcsenko/HomeInventory?label=released)](https://github.com/gritcsenko/HomeInventory/releases)
[![GitHub commits since latest release (by date)](https://img.shields.io/github/commits-since/gritcsenko/HomeInventory/latest?label=new+commits)](https://github.com/gritcsenko/HomeInventory/commits/main)
![Size](https://img.shields.io/github/repo-size/gritcsenko/HomeInventory)

[![GitHub repo stars](https://img.shields.io/github/stars/gritcsenko/HomeInventory)](https://github.com/gritcsenko/HomeInventory/stargazers)
[![GitHub contributors](https://img.shields.io/github/contributors/gritcsenko/HomeInventory)](https://github.com/gritcsenko/HomeInventory/graphs/contributors)
[![GitHub last commit](https://img.shields.io/github/last-commit/gritcsenko/HomeInventory)](https://github.com/gritcsenko/HomeInventory)
![Commits per week](https://img.shields.io/github/commit-activity/w/gritcsenko/HomeInventory)
![Commits per month](https://img.shields.io/github/commit-activity/m/gritcsenko/HomeInventory)
![Commits per year](https://img.shields.io/github/commit-activity/y/gritcsenko/HomeInventory)
[![GitHub open issues](https://img.shields.io/github/issues/gritcsenko/HomeInventory)](https://github.com/gritcsenko/HomeInventory/issues)
[![Latest release](https://img.shields.io/github/release/gritcsenko/HomeInventory.svg?label=latest%20release&color=007edf)](https://github.com/gritcsenko/HomeInventory/releases/latest)

![Repository activity](https://gritcsenko.github.io/HomeInventory/reports/activity.svg)

Used code coverage report generator from [@danielpalme](https://github.com/danielpalme) / [ReportGenerator](https://github.com/danielpalme/ReportGenerator)

## Give a Star! :star:
<a href="https://www.star-history.com/?type=date&repos=gritcsenko%2FHomeInventory">
 <picture>
   <source media="(prefers-color-scheme: dark)" srcset="https://api.star-history.com/chart?repos=gritcsenko/HomeInventory&type=date&theme=dark&legend=top-left" />
   <source media="(prefers-color-scheme: light)" srcset="https://api.star-history.com/chart?repos=gritcsenko/HomeInventory&type=date&legend=top-left" />
   <img alt="Star History Chart" src="https://api.star-history.com/chart?repos=gritcsenko/HomeInventory&type=date&legend=top-left" />
 </picture>
</a>

If you like or are using this project please give it a star. Thanks!

## Continuous Integration

| Name            | Operating System      | Branch      | Status | History |
| :---            | :---                  | :---   | :---   | :---    |
| GitHub Actions  | Ubuntu                | [main](https://github.com/gritcsenko/HomeInventory/commits/main) | [![GitHub Actions Status](https://github.com/gritcsenko/HomeInventory/actions/workflows/build.yml/badge.svg?branch=main)](https://github.com/gritcsenko/HomeInventory/actions/workflows/build.yml?query=branch%3Amain) | [![GitHub Actions Build History](https://gritcsenko.github.io/HomeInventory/reports/build-history.svg)](https://github.com/gritcsenko/HomeInventory/actions/workflows/build.yml?query=branch%3Amain) |

## Reports

Reports from the latest build of `main`:

- [Acceptance tests](https://gritcsenko.github.io/HomeInventory/reports/acceptance/)
- [Code coverage](https://gritcsenko.github.io/HomeInventory/reports/coverage/)

Code coverage of the latest builds of `main`:

[![Code coverage history](https://gritcsenko.github.io/HomeInventory/reports/coverage-history.svg)](https://gritcsenko.github.io/HomeInventory/reports/coverage/)

# How do I build this?

Install Visual Studio 2026 18.13+, Visual Studio Code, or JetBrains Rider. You will also need to have .NET 11.0 SDK installed. Check [global.json](src/HomeInventory/global.json) for the current minimum required version.

# How do I run this?

The API signs access tokens with a secret key and does not start without one. Create your own key of at least 32 bytes and keep it out of the repository. For development, store it in the user secrets. Run in `src/HomeInventory`:

```bash
dotnet user-secrets set "JwtOptions:Secret" "$(openssl rand -base64 32)" --project HomeInventory.Api
```

```bash
dotnet run --project HomeInventory.Api
```

In other environments, set the `JwtOptions__Secret` environment variable.

# How do I run mutation tests?

[Stryker.NET](https://stryker-mutator.io/docs/stryker-net/introduction/) makes small changes (mutants) in `HomeInventory.Core` and runs the unit tests against each one. A mutant that survives shows code that no test checks. To run it:

```bash
cd src/HomeInventory/HomeInventory.Tests
dotnet tool restore
dotnet stryker
```

The [mutation testing workflow](.github/workflows/mutation-testing.yml) does the same every day when `main` has new commits. You can also start it by hand for any branch. The summary of the run shows the score of each file, and the `MutationReport` artifact shows each mutant. A low score does not fail the run.

Stryker.NET tests many mutants in one process, so a mutant can be reported as killed because of an earlier one. The score can be slightly too high.

# How do I find flaky tests?

A flaky test fails and then passes on the same code. When tests fail in the [build](.github/workflows/build.yml), it runs them again and names those that passed the second time. The check still fails.

The [flaky tests workflow](.github/workflows/flaky-tests.yml) runs all tests 5 times every day. You can also start it by hand for any branch. Each run has its own seed, which changes the order of the tests. The summary shows which tests failed with which seed, and the `FlakyTests` artifact has the reports of all runs. To run the tests in the same order again, pass the seed. The generated test data is new in every run:

```bash
cd src/HomeInventory
dotnet test -c Release --seed 11
```

# How do I change the charts and the coverage comment?

C# scripts in [.github/scripts](.github/scripts) draw the activity, build history and code coverage charts of this page, write the comment with the coverage changes of a pull request, and convert the [architecture page](docs/architecture/README.adoc) for the website. The [build](.github/workflows/build.yml) runs them. It fails the unit test check of a pull request if the total line, branch or method coverage is lower than in `main`. It also fails the unit test check of every build if the total line coverage is below 60%. Each script starts with a comment that describes its arguments. The logic is in `Reports` and its tests are in `Tests`.

To edit and test them in an IDE, open the solution and use the `HomeInventory.Scripts` project. To run the tests without an IDE:

```bash
dotnet run --file .github/scripts/tests.cs
```

The `.editorconfig` of the scripts is a symbolic link. On Windows, allow symbolic links (for example with Developer Mode) and turn on `core.symlinks` when you clone:

```bash
git clone -c core.symlinks=true https://github.com/gritcsenko/HomeInventory.git
```

## Contributions and Thanks

For more information please view the [Contribution Guidelines](.github/CONTRIBUTING.md).

The [accessibility statement](ACCESSIBILITY.md) describes known barriers and how to report one.
