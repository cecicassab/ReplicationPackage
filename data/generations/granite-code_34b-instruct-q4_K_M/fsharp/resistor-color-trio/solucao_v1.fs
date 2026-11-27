module ResistorColorTrio

let label colors =
    let colorCode color =
        match color with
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

    let value = colors |> List.take 2 |> List.map colorCode |> List.sum
    let zeros = colors |> List.skip 2 |> List.map colorCode |> List.sum
    let ohms = value * (10 ** zeros)

    match ohms with
    | _ when ohms < 1000 -> sprintf "%d ohms" ohms
    | _ when ohms < 1000000 -> sprintf "%.2f kiloohms" (float ohms / 1000.0)
    | _ -> sprintf "%.2f megohms" (float ohms / 1000000.0)