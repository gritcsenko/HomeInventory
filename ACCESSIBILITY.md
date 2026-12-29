# Accessibility

Everyone should be able to use HomeInventory and contribute to it, including people with disabilities and people who use assistive technology.

This document describes what we aim for, the barriers we know about, and how to report one.

## Goal

We work toward [WCAG 2.2 Level AA](https://www.w3.org/TR/WCAG22/) for everything in this repository that people read or click. This is a goal, not a claim that the project meets it.

## What this covers

HomeInventory is a web API and has no user interface of its own. People use these parts:

| Part | Where a barrier can be fixed |
| :--- | :--- |
| Documents, charts and the [project website](https://gritcsenko.github.io/HomeInventory/) | In this repository |
| [Code coverage report](https://gritcsenko.github.io/HomeInventory/reports/coverage/) | In [ReportGenerator](https://github.com/danielpalme/ReportGenerator) |
| [Acceptance test report](https://gritcsenko.github.io/HomeInventory/reports/acceptance/) | In Expressium LivingDoc, which generates it |
| API reference page of a running API | In [Scalar](https://github.com/scalar/scalar) |
| Health check page of a running API | In [AspNetCore.Diagnostics.HealthChecks](https://github.com/Xabaril/AspNetCore.Diagnostics.HealthChecks) |

Report a barrier in any of these parts here. Some barriers can only be fixed in the other project.

## Known limitations

We checked the documents, the charts, and the HTML of the website and the two reports. We have not tested anything with a screen reader or other assistive technology, and we have not checked the API reference page and the health check page.

- **Charts have only a short description.** A screen reader does not read the numbers in the [activity chart](https://gritcsenko.github.io/HomeInventory/reports/activity.svg). The [issues](https://github.com/gritcsenko/HomeInventory/issues?q=is%3Aissue) and [pull requests](https://github.com/gritcsenko/HomeInventory/pulls?q=is%3Apr) behind it are listed as text on GitHub.
- **Some charts use only color to tell things apart.** Examples are passed and failed builds in the build history, and opened and closed issues in the activity chart. The [list of builds](https://github.com/gritcsenko/HomeInventory/actions/workflows/build.yml?query=branch%3Amain) shows each result as text.
- **Some chart text has low contrast.** This affects small labels, in both the light and the dark theme of GitHub.
- **Three badges in the README have the same description, "Activity".** They show the number of commits per week, month and year.
- **The acceptance test report needs a mouse.** Its rows cannot be opened with a keyboard. The same scenarios are available as text in the [feature files](https://github.com/gritcsenko/HomeInventory/tree/main/src/HomeInventory/HomeInventory.Tests.Acceptance/Features).
- **The code coverage report does not state its language.** A screen reader may read it with the wrong pronunciation.

## Contributing

When you change a document, a chart or the website:

- Do not skip heading levels.
- Write link text that makes sense on its own.
- Describe what an image shows in its alternative text.
- Do not use color as the only way to show a difference.
- Check that text has a contrast of at least 4.5:1 with its background.

## Reporting a barrier

[Open a bug report](https://github.com/gritcsenko/HomeInventory/issues/new?template=BUG_REPORT.yml) and describe:

- what you were trying to do and what stopped you
- the address of the page or the name of the document
- your browser, operating system and assistive technology, if they matter

You do not need to tell us about a disability. One person maintains this project, so we cannot promise when a barrier will be fixed.
