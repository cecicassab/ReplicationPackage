module Knapsack

type Item = { weight: int; value: int }

let rec maximumValue items maximumWeight =
    let rec helper items remainingWeight maxValue =
        match items with
        | [] -> maxValue
        | x::xs ->
            let includeItem = 
                if x.weight <= remainingWeight then
                    max maxValue (helper xs (remainingWeight - x.weight) (maxValue + x.value))
                else
                    maxValue
            let excludeItem = helper xs remainingWeight maxValue
            max includeItem excludeItem
    helper items maximumWeight 0