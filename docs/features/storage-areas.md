# Storage areas

With storage areas, users record what they have at home and where it is.

This page is for developers who work on this feature. It describes the planned behaviour and the decisions behind it. The work is tracked in [#32](https://github.com/gritcsenko/HomeInventory/issues/32).

## Overview

The user puts products into storage areas, such as a fridge or a pantry, and records what they consume. The application then shows what is there and how much.

### Terms

| Term | Meaning | Example |
| :--- | :--- | :--- |
| Storage area | A place where products are kept | Fridge |
| Product | What something is. It has only a name | Milk |
| Amount | How much of a product there is, with a unit | 2 gallons |
| Container | One physical package. It holds an amount of one product and has a bar code, a buy date and an expiration date | The jug in the fridge |
| Package type | What is the same for every container of one kind: the product, the size and the bar code | 1 gallon jug of milk with its bar code |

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

#### A product is only a name

Two products with the same name are the same product. The same product can be in several storage areas, such as milk in the fridge and in the pantry.

In the code, a product is a value object: it has no ID and never changes.

#### The storage area knows the amounts

A storage area knows how much of each product is in it. Putting in more of a product that is already there increases the amount. With containers, the amount of a product is the sum of what its containers hold.

In the code, the storage area is the aggregate root: every change to its contents goes through it.

#### Bar code and dates belong to the container

The bar code, the buy date and the expiration date can differ between two packages of the same product, so they are not part of the product.

#### A package type saves typing

A user who buys the same jug of milk again enters only its buy date and expiration date. The package type supplies the product, the bar code and the size, which is the amount in a full container.

#### The user is right when the record does not match

When the user consumes more than recorded, data is missing. For example, a purchase was not recorded. The application asks how much is really there and corrects the record.

#### The model grows with the scenarios

The scenarios above need only the storage area, the product and the amount. Containers ([#21](https://github.com/gritcsenko/HomeInventory/issues/21)) and package types ([#1893](https://github.com/gritcsenko/HomeInventory/issues/1893)) follow when a scenario needs them.
