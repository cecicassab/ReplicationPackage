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
    let mainValue = (colorMap |> List.find (fun (k, _) -> k = first) |> snd) * 10 + (colorMap |> List.find (fun (k, _) -> k = second) |> snd)
    let zeros = colorMap |> List.find (fun (k, _) -> k = third) |> snd
    let result = mainValue * (pown 10 zeros)
    if result >= 1000 then
        $"{result / 1000} kiloohms"
    else
        $"{result} ohms"