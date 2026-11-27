module Knapsack

type Item = { weight: int; value: int }

let rec maximumValue items maximumWeight =
    let rec knapsack items weight =
        match items with
        | [] -> 0
        | x::xs ->
            if x.weight > weight then
                knapsack xs weight
            else
                let take = x.value + knapsack xs (weight - x.weight)
                let notTake = knapsack xs weight
                max take notTake
    knapsack items maximumWeight