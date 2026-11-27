module Connect

type Player = O | X

type Board = char list list

let isWin (board: Board) (player: Player) =
    let charPlayer = match player with O -> 'O' | X -> 'X'
    let n = List.length board
    let m = List.length (List.head board)

    let rec dfs (x, y) visited =
        if x < 0 || x >= n || y < 0 || y >= m || List.contains (x, y) visited || board.[x].[y] <> charPlayer then
            false
        else
            let directions = [(0, 1); (1, 0); (1, -1); (0, -1); (-1, 0); (-1, 1)]
            let visited' = (x, y) :: visited
            List.exists (fun (dx, dy) -> dfs (x + dx, y + dy) visited') directions

    match player with
    | O ->
        let topRow = [ for y in 0 .. m - 1 -> (0, y) ]
        let bottomRow = [ for y in 0 .. m - 1 -> (n - 1, y) ]
        List.exists (fun (x, y) -> dfs (x, y) []) topRow || List.exists (fun (x, y) -> dfs (x, y) []) bottomRow
    | X ->
        let leftCol = [ for x in 0 .. n - 1 -> (x, 0) ]
        let rightCol = [ for x in 0 .. n - 1 -> (x, m - 1) ]
        List.exists (fun (x, y) -> dfs (x, y) []) leftCol || List.exists (fun (x, y) -> dfs (x, y) []) rightCol

let winner (board: Board) =
    if isWin board O then Some O
    elif isWin board X then Some X
    else None