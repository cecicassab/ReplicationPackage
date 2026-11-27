module GoCounting

let rec exploreTerritory board x y player =
    if x < 0 || y < 0 || x >= List.length board || y >= List.length board.[0] then
        []
    elif board.[x].[y] <> ' '
        then
            if board.[x].[y] = player then
                [ (x, y) ]
            else
                []
    else
        let mutable territory = [ (x, y) ]
        board.[x].[y] <- player // Mark as visited
        territory <- territory @ exploreTerritory board (x + 1) y player
        territory <- territory @ exploreTerritory board (x - 1) y player
        territory <- territory @ exploreTerritory board x (y + 1) player
        territory <- territory @ exploreTerritory board x (y - 1) player
        territory

let countTerritory board player =
    let mutable territory = []
    for x in 0 .. List.length board - 1 do
        for y in 0 .. List.length board.[0] - 1 do
            if board.[x].[y] = player then
                territory <- territory @ exploreTerritory board x y player
    territory |> List.distinct

let territoryAt board x y =
    if x < 0 || y < 0 || x >= List.length board || y >= List.length board.[0] then
        None
    elif board.[x].[y] <> ' ' then
        Some board.[x].[y]
    else
        let mutable territory = exploreTerritory board x y 'B'
        if List.isEmpty territory then
            territory <- exploreTerritory board x y 'W'
        if List.isEmpty territory then
            None
        else
            Some (List.head territory |> fst |> string)