module Knapsack

type Item = { weight: int; value: int }

let maximumValue items maximumWeight =
    let n = List.length items
    let dp = Array2D.create (n+1) (maximumWeight + 1) 0
    for i in 1..n do
        let item = items.[i-1]
        for w in 0..maximumWeight do
            if item.weight > w then
                dp.[i, w] <- dp.[i-1, w]
            else
                dp.[i, w] <- max(dp.[i-1, w], dp.[i-1, w - item.weight] + item.value)
    dp.[n, maximumWeight]