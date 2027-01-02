# Amount

An amount says how much of a [product](product.md) there is, such as 2 gallons of milk. It is a number with a unit.

This page is for everyone who plans, builds or tests features with amounts. Amounts are planned in [#32](https://github.com/gritcsenko/HomeInventory/issues/32). Conversions that depend on the product are planned in [#1909](https://github.com/gritcsenko/HomeInventory/issues/1909).

## Preserve what is known, calculate the rest

The application stores what users measured, exactly as they measured it:

- the last known amount
- every change since then

It calculates the total from these when it can. When something is missing, it shows what is known and asks for the missing part. It never guesses.

| Last known amount | Change | What the application shows |
| :--- | :--- | :--- |
| 2 gallons of milk | 0.5 gallons consumed | 1.5 gallons |
| 60 meters of cable | 20 feet consumed | About 53.9 meters, because feet and meters both measure length |
| 60 meters of cable | 400 grams consumed | 50 meters, if it is known that 1 meter weighs 40 grams |
| 60 meters of cable | 3 liters consumed | 60 meters and the change. It asks, because liters of cable cannot be converted to meters |
| Unknown, such as a glass of water | 200 grams consumed | The change. It asks how much is left |

The user can answer with the missing part, such as the weight of 1 meter, or with what is really there. What is really there becomes the new last known amount. The same happens when the user takes [inventory](storage-areas.md#users-take-inventory-from-time-to-time), without being asked.

Because every change is kept, the total can also be calculated later. When the weight of 1 meter of cable becomes known after the cable was consumed, the application can still work out how much is left.

## Units of the same kind

Each unit measures one kind of thing: pieces, length, area, volume or weight. Units of the same kind can always be converted, and the conversion is the same for every product.

A temperature cannot be stored. Temperatures cannot be added up or consumed, so a storage area refuses "1 kelvin of milk".

## Units of different kinds

To convert between kinds, such as grams to meters, the application needs to know something about the product: its mass per volume, area, length or piece. This page calls it density.

- **Mass links all kinds.** With one density for each kind, every kind can be converted to every other.
- **A density belongs to one product.** 1 meter of cable and 1 meter of rope have different weights.
- **A density can be unknown.** Then the application asks when it needs it.
- **A density can be measured.** A user who measures and weighs the same piece of cable, such as 10 meters and 400 grams, knows that 1 meter weighs 40 grams.
- **A density is a constant.** This is not exact for products such as apples or flour. Small errors add up until the user says what is really there.

Products with clearly different densities need different names, such as two types of cable.

## Why amounts are not stored as mass

- An amount with an unknown density could not be stored.
- Users who put in 1 gallon expect to see 1 gallon, not a converted and rounded value.
- When a density is corrected, amounts that were already converted would stay wrong.

## Rules that did not work

Simpler rules were considered. Each of them failed for an ordinary example:

| Rule | Example that it gets wrong |
| :--- | :--- |
| Allow every unit except temperatures, without any other check | 2 miles of milk would be accepted |
| Allow only pieces, volume and weight | 60 meters of cable would be refused |
| Allow only units of the same kind as the last known amount | Consuming 200 grams from a glass of water would be refused |
| Make the total unknown when it cannot be calculated | 60 meters of cable minus 400 grams would be lost, although the total can be calculated when the weight of 1 meter becomes known |

The application cannot tell that 2 miles of milk is wrong when nothing is known about milk. The name of a product does not say how it is measured.

## Open questions

These cases are not decided as of January 1, 2027. They are listed in [#32](https://github.com/gritcsenko/HomeInventory/issues/32).

- **Corrections:** a user typed 10 gallons instead of 1. Is the correction a new change, or does the wrong change disappear?
- **Moving:** a user moves milk from the pantry to the fridge. Is this one change or two?
- **Time:** a user records today what they consumed yesterday. In between, another user said what is really there. Does the change still count?

## Related pages

- [Storage areas](storage-areas.md): where users put in and consume products
- [Product](product.md): what makes two products the same
- [Package](package.md): how to record single jugs, cartons or bottles
