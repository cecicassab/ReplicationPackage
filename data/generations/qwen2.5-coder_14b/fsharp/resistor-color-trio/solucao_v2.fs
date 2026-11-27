module ResistorColorTrio

let label colors =
    let colorValues = ["black"; "brown"; "red"; "orange"; "yellow"; "green"; "blue"; "violet"; "grey"; "white"]
    let value1 = colorValues.IndexOf(colors.[0])
    let value2 = colorValues.IndexOf(colors.[1])
    let zeros = colorValues.IndexOf(colors.[2])
    let ohms = (value1 * 10 + value2) * pown 10 zeros
    match ohms with
    | x when x >= 1000 -> sprintf "%d kiloohms" (ohms / 1000)
    | _ -> sprintf "%d ohms" ohms