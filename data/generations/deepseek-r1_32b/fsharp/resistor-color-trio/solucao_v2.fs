let label colors =
    let colorToValue = function
        | "black" -> 0
        | "brown" -> 1
        | "red" -> 2
        | "orange" -> 3
        | "yellow" -> 4
        | "green" -> 5
        | "blue" -> 6
        | "violet" -> 7
        | "grey" -> 8
        | "white" -> 9
        | _ -> failwith "Invalid color"

    let first = colors.[0]
    let second = colors.[1]
    let third = colors.[2]

    let firstVal = colorToValue first
    let secondVal = colorToValue second
    let thirdVal = colorToValue third

    let mainValue = firstVal * 10 + secondVal
    let multiplier = 10 ** thirdVal
    let totalOhms = mainValue * multiplier

    let thresholds = [
        (1e9, "gigaohms");
        (1e6, "megaohms");
        (1e3, "kiloohms");
        (1, "ohms")
    ]

    let (t, s) = thresholds |> List.find (fun (t, _) -> totalOhms >= t)

    let value = totalOhms / t

    let formattedValue =
        if value % 1.0 = 0.0 then
            sprintf "%d" (int value)
        else
            sprintf "%G" value

    sprintf "%s %s" formattedValue s