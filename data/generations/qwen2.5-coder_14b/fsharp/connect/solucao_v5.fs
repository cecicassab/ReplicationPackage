module Connect

open System

type Player = O | X

type Board = char[][]

let isWinningPath (board: Board) (player: Player) =
    let charForPlayer = match player with O -> 'O' | X -> 'X'
    let height = Array.length board
    let width = Array.length board.[0]

    let mutable visited = Array2D.create height width false

    let rec dfs x y =
        if x < 0 || x >= width || y < 0 || y >= height || visited.[y, x] || board.[y].[x] <> charForPlayer then
            false
        else
            visited.[y, x] <- true
            if (player = O && x = width - 1) || (player = X && y = height - 1) then
                true
            else
                [ (x - 1, y); (x + 1, y); (x, y - 1); (x, y + 1); (x - 1, y + 1); (x + 1, y - 1) ]
                |> List.exists (fun (nx, ny) -> dfs nx ny)

    let startPoints =
        if player = O then [ for x in 0 .. width - 1 -> (x, 0) ]
        else [ for y in 0 .. height - 1 -> (0, y) ]

    startPoints |> List.exists (fun (x, y) -> dfs x y)

let getWinner (board: Board) =
    if isWinningPath board O then Some O
    elif isWinningPath board X then Some X
    else None