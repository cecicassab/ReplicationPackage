module ResistorColorTrio

let label colors =
    let bandToNumber = function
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

    let value = colors.[0] |> bandToNumber * 10 + colors.[1] |> bandToNumber
    let suffix = colors.[2] |> bandToNumber |> string
    let ohms = value.ToString() + suffix + " ohms"

    match colors.[2] with
    | "black"
    | "brown"
    | "red"
    | "orange" -> ohms
    | "yellow" -> ohms + " (kiloohms)"
    | "green" -> ohms + " ( megaohms)"
    | "blue"
    | "violet"
    | "grey"
    | "white" -> ohms + " (gigaohms)"
    | _ -> failwith "Invalid color"