module ResistorColorTrio

let label colors =
    let colorValues = 
        [|
            "black", 0
            "brown", 1
            "red", 2
            "orange", 3
            "yellow", 4
            "green", 5
            "blue", 6
            "violet", 7
            "grey", 8
            "white", 9
        |]

    let getValue color =
        colorValues |> Array.find (fun (c, _) -> c = color) |> snd

    let mainValue = 
        (getValue colors.[0]) * 10 + (getValue colors.[1])

    let multiplier = getValue colors.[2]

    let ohms = mainValue * (int (System.Math.Pow(10.0, float multiplier)))

    if ohms >= 1000 then
        sprintf "%d kiloohms" (ohms / 1000)
    else
        sprintf "%d ohms" ohms