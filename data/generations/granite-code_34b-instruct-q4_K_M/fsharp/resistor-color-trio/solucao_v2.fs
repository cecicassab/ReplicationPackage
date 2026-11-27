module ResistorColorTrio

let label colors =
    let colorCode color =
        match color with
        | "black"   -> 0
        | "brown"   -> 1
        | "red"     -> 2
        | "orange"  -> 3
        | "yellow"  -> 4
        | "green"   -> 5
        | "blue"    -> 6
        | "violet"  -> 7
        | "grey"    -> 8
        | "white"   -> 9
        | _         -> failwith "Invalid color"

    let value = colors |> List.take 2 |> List.map colorCode |> List.fold (*) 1
    let zeros = colors |> List.skip 2 |> List.map colorCode |> List.sum
    let ohms = value * (10 ** zeros)

    let prefix =
        match ohms with
        | _ when ohms < 1000 -> ""
        | _ when ohms < 1000000 -> "kilo"
        | _ when ohms < 1000000000 -> "mega"
        | _ -> failwith "Resistor value too large"

    sprintf "%d %sohms" (ohms / (10 ** (prefix.Length * 3))) prefix