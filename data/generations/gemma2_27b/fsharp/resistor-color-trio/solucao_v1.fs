module ResistorColorTrio

let label colors =
    let colorValues = [| "black", 0; "brown", 1; "red", 2; "orange", 3; "yellow", 4; "green", 5; "blue", 6; "violet", 7; "grey", 8; "white", 9 |]
    let mainValue =
        let firstColorValue = colorValues |> Array.find (fun (color, _) -> color = colors.[0]) |> snd
        let secondColorValue = colorValues |> Array.find (fun (color, _) -> color = colors.[1]) |> snd
        firstColorValue * 10 + secondColorValue
    let multiplier = colorValues |> Array.find (fun (color, _) -> color = colors.[2]) |> snd
    let ohms = mainValue * (10 ** multiplier)
    if ohms >= 1000 then
        sprintf "%d kiloohms" (ohms / 1000)
    else
        sprintf "%d ohms" ohms