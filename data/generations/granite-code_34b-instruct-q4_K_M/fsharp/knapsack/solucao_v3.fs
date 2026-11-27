module Knapsack

type Item = { weight: int; value: int }

let maximumValue items maximumWeight =
    let knapsack = Array.zeroCreate (maximumWeight + 1)
    for item in items do
        for currentWeight in maximumWeight .. -1 .. item.weight do
            let withoutItem = knapsack.[currentWeight]
            let withItem = knapsack.[currentWeight - item.weight] + item.value
            knapsack.[currentWeight] <- max withoutItem withItem
    knapsack.[maximumWeight]