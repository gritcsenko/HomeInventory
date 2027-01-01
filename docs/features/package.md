# Package

A package is one jug, carton, bottle or other container with a [product](product.md) in it. Users record packages when they need to know more than the total amount, such as which jug of milk expires first.

This page is for everyone who plans, builds or tests this feature. Packages are planned in [#21](https://github.com/gritcsenko/HomeInventory/issues/21), which calls them containers. Package types are planned in [#1893](https://github.com/gritcsenko/HomeInventory/issues/1893).

## What a package has

| Information | Example |
| :--- | :--- |
| Product | Milk |
| Amount that is left | 0.5 gallons |
| [Bar code](bar-code.md) | The number on the jug |
| Buy date | January 1, 2027 |
| Expiration date | January 10, 2027 |

The amount of a product in a [storage area](storage-areas.md) is the sum of the amounts in its packages. A fridge with a full 1 gallon jug of milk and a jug with 0.5 gallons left contains 1.5 gallons of milk.

When several packages contain the same product, users say which one they consume from.

## A package type saves typing

A package type is a template for packages of one kind. It remembers the product, the bar code and the size, which is the amount in a full package. When users add a package, the package type fills in this data.

The bar code belongs to the package. The package type only remembers it, because packages of the same kind normally have the same one.

For example, a user buys the same 1 gallon jug of milk every week. The package type fills in the product, the size and the bar code. The user enters only the buy date and the expiration date.
