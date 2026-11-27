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
    let value = 
        colors 
        |> List.take 2 
        |> List.map (fun color -> colorMap |> List.find (fun (c, _) -> c = color) |> snd) 
        |> List.reduce (fun a b -> a * 10 + b)
    let zeros = colorMap |> List.find (fun (c, _) -> c = colors.[2]) |> snd
    let ohms = value * pown 10 zeros
    if ohms >= 1000 then
        $"{ohms / 1000} kiloohms"
    else
        $"{ohms} ohms"