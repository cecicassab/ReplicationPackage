module Knapsack

type Item = { weight: int; value: int }

let rec maximumValue items maximumWeight =
    let rec helper items remainingWeight maxValue =
        match items with
        | [] -> maxValue
        | item::rest ->
            let includeItem = 
                if item.weight <= remainingWeight then
                    max maxValue (helper rest (remainingWeight - item.weight) (maxValue + item.value))
                else
                    maxValue
            let excludeItem = helper rest remainingWeight maxValue
            max includeItem excludeItem
    helper items maximumWeight 0