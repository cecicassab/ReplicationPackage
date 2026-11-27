module Connect

type Player = O | X

type Board = char list list

let isWinningPath (board: Board) (player: Player) =
    let charForPlayer = match player with O -> 'O' | X -> 'X'
    let n = List.length board
    let m = List.length (List.head board)

    let rec dfs (x, y) visited =
        if x < 0 || x >= n || y < 0 || y >= m || List.contains (x, y) visited || board.[x].[y] <> charForPlayer then
            false
        else
            let directions = [(0, 1); (1, 0); (1, -1); (0, -1); (-1, 0); (-1, 1)]
            let newVisited = (x, y) :: visited
            List.exists (fun (dx, dy) -> dfs (x + dx, y + dy) newVisited) directions

    match player with
    | O -> List.exists (fun y -> dfs (0, y) []) [0..m-1]
    | X -> List.exists (fun x -> dfs (x, 0) []) [0..n-1]

let computeWinner (board: Board) =
    if isWinningPath board O then Some O
    elif isWinningPath board X then Some X
    else None