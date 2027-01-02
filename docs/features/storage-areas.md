# Storage areas

A storage area is a place where users keep products, such as a fridge, a freezer or a pantry. Users record what they put in and what they consume. The application shows what is there and how much.

This page is for everyone who plans, builds or tests this feature. The feature is planned in [#32](https://github.com/gritcsenko/HomeInventory/issues/32).

## What users can do

Each [product](product.md) in a storage area has an [amount](amount.md): a number with a unit, such as 2 gallons.

```gherkin
Scenario: Put a product into an area
    Given Area "Fridge" is empty
    When User puts 1 gallon of "Milk" into "Fridge"
    Then "Fridge" should contain 1 gallon of "Milk"

Scenario: Put more of the same product into an area
    Given "Fridge" contains 1 gallon of "Milk"
    When User puts 1 gallon of "Milk" into "Fridge"
    Then "Fridge" should contain 2 gallons of "Milk"

Scenario: Consume some of a product
    Given "Fridge" contains 2 gallons of "Milk"
    When User consumes 0.5 gallons of "Milk" from "Fridge"
    Then "Fridge" should contain 1.5 gallons of "Milk"

Scenario: Consume more of a product than recorded
    Given "Fridge" contains 0.5 gallons of "Milk"
    When User consumes 1 gallon of "Milk" from "Fridge"
    Then User should be asked how much "Milk" is really in "Fridge"

Scenario: Take inventory
    Given "Fridge" contains 2 gallons of "Milk"
    When User takes inventory of "Fridge" and finds 1.5 gallons of "Milk"
    Then "Fridge" should contain 1.5 gallons of "Milk"
```

## Decisions

### Each storage area has its own amounts

The same product can be in several storage areas. Milk in the fridge and milk in the pantry are the same product with two amounts.

### The user is right when the record does not match

When the user consumes more than recorded, data is missing. For example, a purchase was not recorded. The application asks how much is really there and corrects the record.

### Users take inventory from time to time

Small differences between the record and reality add up. For example, someone forgets to record a glass of milk, or a density is not exact. The application cannot notice most of them, so users check a storage area from time to time and record what is really there.

An inventory corrects the record in the same way as an answer to a question of the application. The difference is who starts it: the user starts an inventory, and the application asks only when it notices that something is missing.

| What the user finds | Example |
| :--- | :--- |
| Another amount than recorded | 1.5 gallons of milk instead of 2 |
| A product that is not recorded | A jar of honey that nobody recorded |
| A recorded product that is gone | The rice is used up |

These questions are open as of January 1, 2027:

- What happens to recorded products that the user did not check? They could stay unchanged, or count as gone.
- Does the application show the difference between the record and the inventory?

### What is known is preserved

The application keeps every change as the user measured it, and calculates the total when it can. An amount can be unknown, and changes to it are recorded anyway. When the total cannot be calculated, the application shows what is known and asks for the missing part. [Amount](amount.md) explains this with examples.

## Related pages

- [Amount](amount.md): what is stored, and what can be calculated
- [Product](product.md): what makes two products the same
- [Package](package.md): how to record single jugs, cartons or bottles
- [Bar code](bar-code.md): how to recognise a kind of package
