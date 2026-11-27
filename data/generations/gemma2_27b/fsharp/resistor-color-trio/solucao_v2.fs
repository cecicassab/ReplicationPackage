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
    let value =
        colors
        |> Seq.map (fun c -> colorValues |> Seq.find (fun (color, _) -> color = c) |> snd)
        |> Seq.take 2
        |> Seq.fold (fun acc x -> acc * 10 + x) 0
    let multiplier = colors |> Seq.last |> Seq.map (fun c -> colorValues |> Seq.find (fun (color, _) -> color = c) |> snd) |> Seq.head
    let ohms = value * (10 ** multiplier)
    if ohms >= 1000 then
        sprintf "%d kiloohms" (ohms / 1000)
    else
        sprintf "%d ohms" ohms