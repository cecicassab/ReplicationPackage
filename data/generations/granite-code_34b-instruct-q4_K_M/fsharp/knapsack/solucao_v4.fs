module Knapsack

type Item = { weight: int; value: int }

let rec maximumValue items maximumWeight =
    match items with
    | [] -> 0
    | item :: tail ->
        let withoutItem = maximumValue tail maximumWeight
        let withItem =
            if item.weight > maximumWeight then
                withoutItem
            else
                item.value + maximumValue tail (maximumWeight - item.weight)
        max withItem withoutItem