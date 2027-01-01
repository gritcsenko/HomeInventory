# Storage areas

This feature is to support recording what the user has at home and where.

Issue for reference: [#32](https://github.com/gritcsenko/HomeInventory/issues/32)

This page describes the planned behaviour and the decisions behind it.

## Overview

The user puts products into storage areas, such as a fridge or a pantry, and records what they consume. The application then shows what is there and how much.

### Terms

| Term | Meaning | Example |
| :--- | :--- | :--- |
| Storage area | A place where products are kept | Fridge |
| Product | What something is. It has only a name | Milk |
| Amount | How much of a product there is, with a unit | 2 gallons |
| Container | One physical package. It holds an amount of one product and has a bar code, a buy date and an expiration date | The jug in the fridge |
| Package type | What is the same for every container of one kind: the product, the size and the bar code. The size is the amount in a full container. The user enters only the buy date and the expiration date of each container | 1 gallon jug of milk with its bar code |

### Scenarios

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
```

### Decisions

**A product is a value object.** It has only a name, and nothing about it can change. Two products with the same name are the same product. The same product can be in several storage areas, such as milk in the fridge and in the pantry.

**The storage area is the aggregate root.** It knows the amount of each product in it. Putting in a product that is already there increases the amount. With containers, the amount of a product is the sum of what its containers hold.

**Bar code, buy date and expiration date belong to the container.** They can differ between two packages of the same product, so they are not part of the product.

**A mismatch means that data is missing.** When the user consumes more than recorded, the record is wrong and not the user. For example, a purchase was not recorded. The application asks what is really there, so that the record matches reality again.

**The model grows with the scenarios.** The scenarios above need only the storage area, the product and the amount. Containers ([#21](https://github.com/gritcsenko/HomeInventory/issues/21)) and package types ([#1893](https://github.com/gritcsenko/HomeInventory/issues/1893)) follow when a scenario needs them.
