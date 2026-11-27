module Knapsack

type Item = { weight: int; value: int }

let rec maximumValue items maximumWeight =
    match items with
    | [] -> 0
    | head::tail ->
        let without = maximumValue tail maximumWeight
        let withCurrent =
            if head.weight > maximumWeight then without
            else
                let remainingWeight = maximumWeight - head.weight
                let remainingItems =
                    tail
                    |> List.filter (fun x -> x.weight <= remainingWeight)
                let withCurrent = head.value + maximumValue remainingItems remainingWeight
                max withCurrent without
        max withCurrent (maximumValue tail maximumWeight)