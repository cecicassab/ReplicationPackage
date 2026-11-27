module StateOfTicTacToe

type EndGameState = 
    | Ongoing
    | Draw
    | Win

exception InvalidBoard of string

let isWin (board: char list list) (player: char) : bool =
    // Check rows
    board |> List.exists (fun row -> row |> List.forall (fun c -> c = player)) ||
    // Check columns
    [0;1;2] |> List.exists (fun col ->
        board |> List.forall (fun row -> row.[col] = player)
    ) ||
    // Check diagonals
    (board.[0].[0] = player && board.[1].[1] = player && board.[2].[2] = player) ||
    (board.[0].[2] = player && board.[1].[1] = player && board.[2].[0] = player)

let gameState (board: char list list) : EndGameState =
    // Check board dimensions
    if board.Length <> 3 then
        raise (InvalidBoard "Board must have 3 rows")
    for row in board do
        if row.Length <> 3 then
            raise (InvalidBoard "Each row must have exactly 3 elements")

    // Check for invalid characters
    let allCells = board |> List.collect (fun row -> row)
    if allCells |> List.exists (fun c -> c <> 'X' && c <> 'O' && c <> ' ') then
        raise (InvalidBoard "Invalid cell characters")

    // Count X and O
    let countX = allCells |> List.filter (fun c -> c = 'X') |> List.length
    let countO = allCells |> List.filter (fun c -> c = 'O') |> List.length

    // Check count validity
    if not (countX = countO || countX = countO + 1) then
        raise (InvalidBoard "Invalid turn order")

    // Check for wins
    let xWins = isWin board 'X'
    let oWins = isWin board 'O'

    // Check if both have winning lines
    if xWins && oWins then
        raise (InvalidBoard "Both players have winning lines")

    // Check if X has a win but counts are wrong
    if xWins && countX != countO + 1 then
        raise (InvalidBoard "X has a winning line but counts are invalid")

    // Check if O has a win but counts are wrong
    if oWins && countX != countO then
        raise (InvalidBoard "O has a winning line but counts are invalid")

    // Determine the game state
    if xWins then
        Win
    elif oWins then
        Win
    else
        // Check if the board is full
        let isFull = board |> List.forall (fun row -> row |> List.forall (fun c -> c <> ' '))
        if isFull then
            Draw
        else
            Ongoing