module Knapsack

type Item = { weight: int; value: int }

let rec maximumValue items maximumWeight =
    match items with
    | [] -> 0
    | item::tail ->
        let withoutItem = maximumValue tail maximumWeight
        let withItem =
            match maximumWeight - item.weight with
            | remainingWeight when remainingWeight >= 0 -> item.value + maximumValue tail remainingWeight
            | _ -> 0
        max withoutItem withItem