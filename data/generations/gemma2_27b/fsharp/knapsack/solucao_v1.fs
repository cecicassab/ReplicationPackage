let rec maximumValue items maximumWeight =
    match items with
    | [] -> 0
    | head :: tail ->
        let valueWithHead =
            if head.weight <= maximumWeight then
                head.value + maximumValue tail (maximumWeight - head.weight)
            else
                0
        max valueWithHead (maximumValue tail maximumWeight)