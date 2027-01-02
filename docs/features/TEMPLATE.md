# [Title]

[Say in one or two sentences what the user can do and how it helps them.]

This page is for [readers]. The feature is planned in [link to the issue].

## What users can do

[Describe the scenarios, with an example for each. To name users, see [Actors in scenarios](README.md#actors-in-scenarios).]

## Rules

[List what must always be true, such as "The password has at least 8 characters". Leave this section out if there are no rules.]

## API

[Leave this section out if the feature has no API.]

- Endpoint: `[METHOD] /api/[path]`
- Body:

    ```json
    {
        "[property]": "[example value]"
    }
    ```

| Response | When |
| :--- | :--- |
| `200 OK` | [What was done] |
| `400 Bad Request` | [What is wrong with the request] |

[Show an example of a successful response.]

## Decisions

### [The decision as a short statement]

[Explain the decision and its reason. Describe the behaviour and not the code.]

## Related pages

- [Link to the page]: [what the reader finds there]
