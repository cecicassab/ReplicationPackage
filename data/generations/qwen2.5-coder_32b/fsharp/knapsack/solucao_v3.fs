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
                let valueWithItem = item.value + knapsack rest (remainingWeight - item.weight)
                let valueWithoutItem = knapsack rest remainingWeight
                max valueWithItem valueWithoutItem
    knapsack items maximumWeight