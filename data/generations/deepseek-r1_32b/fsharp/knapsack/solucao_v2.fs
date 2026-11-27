module Knapsack

type Item = { weight: int; value: int }

let maximumValue items maximumWeight =
    if maximumWeight = 0 then 0
    else
        let dp = Array.create (maximumWeight + 1) 0
        for item in items do
            for w in maximumWeight downto item.weight do
                if w - item.weight >= 0 then
                    dp[w] <- max(dp[w], dp[w - item.weight] + item.value)
        dp |> Array.max