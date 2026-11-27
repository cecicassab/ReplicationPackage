module GoCounting

open System.Collections.Generic

type Point = int * int

let isWithinBounds (boardSize: int) (point: Point) =
    let (x, y) = point
    x >= 0 && x < boardSize && y >= 0 && y < boardSize

let getNeighbors (point: Point) =
    [ (point |> fst, point |> snd - 1); (point |> fst, point |> snd + 1); (point |> fst - 1, point |> snd); (point |> fst + 1, point |> snd) ]

let rec isEnclosed (board: char[][]) (visited: HashSet<Point>) (player: char) (point: Point) =
    if not (isWithinBounds (Array.length board) point) then
        false
    elif visited.Contains point then
        true
    elif board.[point |> fst].[point |> snd] = 'I' then
        true
    elif board.[point |> fst].[point |> snd] <> player then
        false
    else
        visited.Add point |> ignore
        let neighbors = getNeighbors point
        let allEnclosed = List.forall (isEnclosed board visited player) neighbors
        visited.Remove point |> ignore
        allEnclosed

let countTerritory (board: char[][]) (player: char) =
    let boardSize = Array.length board
    let mutable territoryCount = 0
    let visited = HashSet<Point>()

    for x in 0 .. boardSize - 1 do
        for y in 0 .. boardSize - 1 do
            let point = (x, y)
            if not (visited.Contains point) && board.[x].[y] = 'I' then
                if isEnclosed board visited player point then
                    territoryCount <- territoryCount + 1

    territoryCount