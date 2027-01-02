# How to write a scenario

This page is for everyone who writes or reviews scenarios, in the acceptance tests or on a [feature page](features/README.md).

In short:

1. `Given` is the state before, `When` is the one action that is tested, and `Then` is the result.
2. Read the scenario as a state machine: each step changes one thing, in an order that is possible in reality.
3. A step does only what its text says.
4. Each step that acts says who acts.

## Example

```gherkin
Scenario: See a product that another user put into an area
    Given User "Causal.User@someorg.email" logged in as "Alice"
    And User "Another.User@someorg.email" logged in as "Bob"
    And User "Bob" has put 1 gallon of "Milk" into "Fridge"
    When User "Alice" looks into "Fridge"
    Then User "Alice" should see 1 gallon of "Milk"
```

## Give each step one purpose

| Keyword | Purpose | Example |
| :--- | :--- | :--- |
| `Given` | The state before the scenario starts | Bob has put milk into the fridge |
| `When` | The one action that is tested | Alice looks into the fridge |
| `Then` | The result | Alice should see the milk |

`And` continues the keyword above it.

The same event can have a different purpose in another scenario. Logging in is the tested action in the login scenario, so there it is `When User … logs in as …`. Everywhere else it is a precondition: `Given User … logged in as …`. These are two steps with two texts. One step that serves as both `Given` and `When` hides which purpose it has.

## Read the scenario as a state machine

Write down the state after each step. This is the example from above:

| Step | Logged in | Fridge | What Alice sees |
| :--- | :--- | :--- | :--- |
| Before the scenario | Nobody | Empty | – |
| Alice logged in | Alice | Empty | – |
| Bob logged in | Alice, Bob | Empty | – |
| Bob has put milk | Alice, Bob | 1 gallon of milk | – |
| Alice looks | Alice, Bob | 1 gallon of milk | 1 gallon of milk |
| Alice should see milk | Alice, Bob | 1 gallon of milk | Checked, nothing changes |

The table shows three kinds of mistakes:

- **A step needs something that no step before it produced.** Bob cannot put milk into the fridge before Bob logs in. Add the missing step.
- **A step changes more than one thing.** Split it.
- **A `Then` step changes something.** The action belongs in `When`.

## Do not hide actions

A step does only what its text says. If "User "Bob" has put milk" also logs Bob in, the reader does not know that a login is needed, and nobody notices when it is missing.

## Say who acts

Several users can be logged in at the same time. "User looks into the fridge" does not say which one. "The user who logged in last" is a hidden rule, so each step names its user.

The login step connects an email with a name. The steps after it use only the name.

| Name | Role | Example |
| :--- | :--- | :--- |
| Alice | Main actor: the scenario is about what Alice does or sees | Alice looks into the fridge |
| Bob | Secondary actor: what Bob does affects Alice | Bob has put milk into the fridge |
| Charlie | Third or background actor: also uses the application, but the scenario is not about Charlie | Charlie puts rice into the pantry at the same time |

Start with Alice. Add Bob when the scenario needs a second user, and Charlie when it needs a third one. A scenario with only one user who does not log in, such as registration, needs no name.

## Before you add something

Imagine that the same addition is made in a hundred scenarios, and ask:

1. Which pattern does it break?
2. Which chores does it add?
3. Does the work stay sustainable?

If an answer is bad, leave the addition out. These ideas were rejected:

| Idea | Why it was rejected |
| :--- | :--- |
| A "Name" column in the table of registered users | The table contains what users register with, and a name is not part of that. Every feature file would have one more column to maintain. |
| Emails that match the names, such as `Alice@someorg.email` | The role of a user can differ between scenarios, but the registered users are shared by all scenarios of a feature. A new role would change them. |
| Numbers instead of names, such as "first user" | A number depends on the order of the rows in a table. |

## Open questions

These questions are open as of January 2, 2027:

- The step "Following environment" describes shops, prices and expiration dates, but no step uses them. What should it do?
- The step "List of areas should contain" does not say whose list it checks. This matters as soon as two users look at areas in the same scenario.

## Related pages

- [Features](features/README.md): the feature pages, which contain scenarios
- [Contribution guidelines](../.github/CONTRIBUTING.md)
