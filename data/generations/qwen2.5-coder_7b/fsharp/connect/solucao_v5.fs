module Connect

open System.Collections.Generic

type Player = O | X
type Cell = Empty | Occupied of Player
type Board = Cell array array

let isWinner board player =
    let rows = Array.length board
    let cols = Array.length board.[0]

    let rec checkDirection x y dx dy =
        if x < 0 || x >= cols || y < 0 || y >= rows then
            false
        elif board.[y].[x] <> Occupied player then
            false
        else
            let mutable found = true
            for i in 0 .. 4 do
                let nx = x + dx * i
                let ny = y + dy * i
                if nx < 0 || nx >= cols || ny < 0 || ny >= rows then
                    found <- false
                    break
                elif board.[ny].[nx] <> Occupied player then
                    found <- false
                    break
            found

    let checkRow x =
        checkDirection x 0 1 0 || checkDirection x 0 1 1 || checkDirection x 0 1 -1

    let checkCol y =
        checkDirection 0 y 0 1 || checkDirection 0 y 1 1 || checkDirection 0 y -1 1

    for x in 0 .. cols - 1 do
        if checkRow x then
            true

    for y in 0 .. rows - 1 do
        if checkCol y then
            true

    false

let determineWinner board =
    if isWinner board O then
        Some O
    elif isWinner board X then
        Some X
    else
        None