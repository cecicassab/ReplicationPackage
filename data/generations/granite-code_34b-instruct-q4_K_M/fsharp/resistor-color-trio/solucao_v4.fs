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

    let value =
        colors
        |> List.take 2
        |> List.map colorCode
        |> List.fold (fun acc x -> acc * 10 + x) 0

    let zeros =
        colors
        |> List.skip 2
        |> List.length

    let ohms = value * (10 ** zeros)

    let prefix =
        match zeros with
        | 0 -> ""
        | 1 -> "kilo"
        | 2 -> "mega"
        | _ -> failwith "Invalid number of zeros"

    sprintf "%d %sohms" ohms prefix