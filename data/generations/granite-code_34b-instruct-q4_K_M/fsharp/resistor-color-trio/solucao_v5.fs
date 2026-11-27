module ResistorColorTrio

let label colors =
    let ohms = colors |> List.take 2 |> List.map colorCode |> List.sumBy (fun x -> x)
    let zeros = colors |> List.skip 2 |> List.map colorCode |> List.sumBy (fun x -> x)
    let ohmsWithZeros = ohms * (10 ** zeros)
    match ohmsWithZeros with
    | o when o < 1000 -> sprintf "%i ohms" ohmsWithZeros
    | o when o < 1000000 -> sprintf "%i kiloohms" (ohmsWithZeros / 1000)
    | o when o < 1000000000 -> sprintf "%i megohms" (ohmsWithZeros / 1000000)
    | _ -> sprintf "%i gigohms" (ohmsWithZeros / 1000000000)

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