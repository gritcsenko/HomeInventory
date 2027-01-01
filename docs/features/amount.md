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

The user can answer with the missing part, such as the weight of 1 meter, or with what is really there. What is really there becomes the new last known amount.

Because every change is kept, the total can also be calculated later. When the weight of 1 meter of cable becomes known after the cable was consumed, the application can still work out how much is left.

## Units of the same kind

Each unit measures one kind of thing: pieces, length, area, volume or weight. Units of the same kind can always be converted, and the conversion is the same for every product.

A temperature is never an amount. Temperatures cannot be added up or consumed.

## Units of different kinds

To convert between kinds, such as grams to meters, the application needs to know something about the product: its mass per volume, area, length or piece. This page calls it density.

- **Mass links all kinds.** With one density for each kind, every kind can be converted to every other.
- **A density belongs to one product.** 1 meter of cable and 1 meter of rope have different weights.
- **A density can be unknown.** Then the application asks when it needs it.
- **A density is a constant.** This is not exact for products such as apples or flour. Small errors add up until the user says what is really there.

Products with clearly different densities need different names, such as two types of cable.

## Why amounts are not stored as mass

- An amount with an unknown density could not be stored.
- Users who put in 1 gallon expect to see 1 gallon, not a converted and rounded value.
- When a density is corrected, amounts that were already converted would stay wrong.

## Related pages

- [Storage areas](storage-areas.md): where users put in and consume products
- [Product](product.md): what makes two products the same
- [Package](package.md): how to record single jugs, cartons or bottles
