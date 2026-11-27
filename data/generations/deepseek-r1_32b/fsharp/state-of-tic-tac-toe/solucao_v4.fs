module StateOfTicTacToe

type EndGameState =
    | Ongoing
    | Draw
    | Win

exception InvalidBoard of string

let hasWon (board: string[][]) (player: string) =
    // Check rows
    board |> Array.exists (fun row -> row.[0] = player && row.[1] = player && row.[2] = player) ||
    // Check columns
    [0; 1; 2] |> List.exists (fun col -> board.[0].[col] = player && board.[1].[col] = player && board.[2].[col] = player) ||
    // Check diagonals
    (board.[0].[0] = player && board.[1].[1] = player && board.[2].[2] = player) ||
    (board.[0].[2] = player && board.[1].[1] = player && board.[2].[0] = player)

let gameState (board: string[][]) =
    // Check board dimensions
    if board.Length <> 3 then
        raise (InvalidBoard "Invalid board dimensions")
    for row in board do
        if row.Length <> 3 then
            raise (InvalidBoard "Invalid row length")

    // Count X and O
    let countX = 
        board 
        |> Array.sumBy (fun row -> 
            row 
            |> Array.filter (fun c -> c = "X") 
            |> Array.length)
    let countO = 
        board 
        |> Array.sumBy (fun row -> 
            row 
            |> Array.filter (fun c -> c = "O") 
            |> Array.length)

    // Check count validity
    if countX < countO || countX - countO > 1 then
        raise (InvalidBoard "Invalid turn order")

    // Check for both wins
    let xWin = hasWon board "X"
    let oWin = hasWon board "O"

    if xWin && oWin then
        raise (InvalidBoard "Both players cannot win")

    // Check X win conditions
    if xWin then
        if countX != countO + 1 then
            raise (InvalidBoard "X win but count invalid")

    // Check O win conditions
    if oWin then
        if countX != countO then
            raise (InvalidBoard "O win but count invalid")

    // Determine game state
    if xWin || oWin then
        Win
    else if countX + countO = 9 then
        Draw
    else
        Ongoing