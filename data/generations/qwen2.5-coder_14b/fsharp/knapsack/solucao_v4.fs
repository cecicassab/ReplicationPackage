module Knapsack

type Item = { weight: int; value: int }

let rec maximumValue items maximumWeight =
    let rec knapsack items weight =
        match items with
        | [] -> 0
        | item :: rest ->
            if item.weight > weight then
                knapsack rest weight
            else
                let take = item.value + knapsack rest (weight - item.weight)
                let notTake = knapsack rest weight
                max take notTake
    knapsack items maximumWeight