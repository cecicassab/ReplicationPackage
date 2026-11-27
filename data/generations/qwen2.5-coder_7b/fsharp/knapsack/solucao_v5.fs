module Knapsack

type Item = { weight: int; value: int }

let rec maximumValue items maximumWeight =
    let rec maxValueHelper items remainingWeight =
        match items with
        | [] -> 0
        | { weight = w; value = v } :: rest ->
            let takeItem = v + maxValueHelper rest (remainingWeight - w)
            let skipItem = maxValueHelper rest remainingWeight
            max takeItem skipItem
    maxValueHelper items maximumWeight