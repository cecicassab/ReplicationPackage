module GoCounting

type Board = char array array

let rec isTerritory board player (x, y) visited =
    if x < 0 || x >= Array.length board || y < 0 || y >= Array.length board.[0] then
        false
    elif board.[x].[y] = 'I' then
        true
    elif board.[x].[y] <> player && board.[x].[y] <> ' ' then
        false
    elif visited.[x].[y] then
        false
    else
        visited.[x].[y] <- true
        let directions = [(-1, 0); (1, 0); (0, -1); (0, 1)]
        directions |> List.forall (fun (dx, dy) -> isTerritory board player (x + dx, y + dy) visited)

let countTerritory board player =
    let visited = Array2.create (Array.length board) (Array.length board.[0]) false
    let mutable territoryCount = 0
    for x in 0 .. Array.length board - 1 do
        for y in 0 .. Array.length board.[0] - 1 do
            if board.[x].[y] = ' ' && not visited.[x].[y] && isTerritory board player (x, y) visited then
                territoryCount <- territoryCount + 1
    territoryCount