module Connect

type Player = O | X

type Board = char list list

let isWinningPath (board: Board) (player: Player) (start: (int * int)) (endCondition: (int * int) -> bool) =
    let rec dfs (visited: bool list list) (x: int) (y: int) =
        if x < 0 || x >= List.length board || y < 0 || y >= List.length board.[0] || visited.[x].[y] then
            false
        elif board.[x].[y] <> char player then
            false
        elif endCondition (x, y) then
            true
        else
            let directions = [(-1, 0); (1, 0); (0, -1); (0, 1); (-1, 1); (1, -1)]
            let visited' = List.mapi (fun i row -> if i = x then List.mapi (fun j _ -> j = y) row else row) visited
            List.exists (fun (dx, dy) -> dfs visited' (x + dx) (y + dy)) directions

    let startCondition (x, y) = board.[x].[y] = char player
    let visited = List.map (fun _ -> List.replicate (List.length board.[0]) false) board
    dfs visited start.[0] start.[1]

let findStartPoints (board: Board) (player: Player) (side: int) =
    match side with
    | 0 -> [ for y in 0 .. List.length board.[0] - 1 -> (0, y) ]
    | 1 -> [ for x in 0 .. List.length board - 1 -> (x, List.length board.[0] - 1) ]
    | 2 -> [ for y in 0 .. List.length board.[0] - 1 -> (List.length board - 1, y) ]
    | 3 -> [ for x in 0 .. List.length board - 1 -> (x, 0) ]
    | _ -> []

let findEndCondition (board: Board) (player: Player) (side: int) =
    match side with
    | 0 -> fun (x, y) -> x = List.length board - 1
    | 1 -> fun (x, y) -> y = 0
    | 2 -> fun (x, y) -> x = 0
    | 3 -> fun (x, y) -> y = List.length board.[0] - 1
    | _ -> fun _ -> false

let checkWin (board: Board) (player: Player) (startSide: int) (endSide: int) =
    let startPoints = findStartPoints board player startSide
    let endCondition = findEndCondition board player endSide
    List.exists (fun startPoint -> isWinningPath board player startPoint endCondition) startPoints

let winner (board: Board) =
    let playerO = 'O'
    let playerX = 'X'
    let sides = [(0, 2); (1, 3)]
    let oWins = List.exists (fun (start, end_) -> checkWin board playerO start end_) sides
    let xWins = List.exists (fun (start, end_) -> checkWin board playerX start end_) sides
    if oWins && xWins then
        None
    elif oWins then
        Some O
    elif xWins then
        Some X
    else
        None