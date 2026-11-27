module ResistorColorTrio

let label colors =
    let colorMap = 
        [ "black", 0
          "brown", 1
          "red", 2
          "orange", 3
          "yellow", 4
          "green", 5
          "blue", 6
          "violet", 7
          "grey", 8
          "white", 9 ]
    let (first, second, third) = (colors.[0], colors.[1], colors.[2])
    let value = (colorMap |> List.find (fun (k, _) -> k = first) |> snd) * 10 + (colorMap |> List.find (fun (k, _) -> k = second) |> snd)
    let zeros = colorMap |> List.find (fun (k, _) -> k = third) |> snd
    if zeros = 0 then $"{value} ohms"
    elif zeros = 3 then $"{value / 1000.0} kiloohms"
    elif zeros = 6 then $"{value / 1000000.0} megaohms"
    elif zeros = 9 then $"{value / 1000000000.0} gigaohms"
    else $"{value} ohms"