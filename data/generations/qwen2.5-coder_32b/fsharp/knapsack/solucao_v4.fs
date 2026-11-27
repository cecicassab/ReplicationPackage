module Knapsack

type Item = { weight: int; value: int }

let rec maximumValue items maximumWeight =
    let rec knapsack remainingItems remainingWeight =
        match remainingItems with
        | [] -> 0
        | item :: rest ->
            if item.weight > remainingWeight then
                knapsack rest remainingWeight
            else
                let withItem = item.value + knapsack rest (remainingWeight - item.weight)
                let withoutItem = knapsack rest remainingWeight
                max withItem withoutItem
    knapsack items maximumWeight