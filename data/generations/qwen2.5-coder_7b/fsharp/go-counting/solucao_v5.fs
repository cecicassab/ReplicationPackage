module GoCounting

open System.Collections.Generic

type Point = int * int

let rec isEnclosed board player point visited =
    if Set.contains point visited then
        false
    elif board.[point] = 'E' then
        true
    elif board.[point] <> player then
        false
    else
        let directions = [(0, 1); (1, 0); (0, -1); (-1, 0)]
        let mutable enclosed = true
        for (dx, dy) in directions do
            let nextPoint = (fst point + dx, snd point + dy)
            if not (isEnclosed board player nextPoint visited) then
                enclosed <- false
                break
        enclosed

let countTerritory board player =
    let mutable territory = 0
    let visited = Set.empty<Point>
    for y in 0 .. board.Length - 1 do
        for x in 0 .. board.[y].Length - 1 do
            let point = (x, y)
            if board.[y].[x] = 'E' && not (Set.contains point visited) then
                if isEnclosed board player point visited then
                    territory <- territory + 1
                visited <- Set.add point visited
    territory