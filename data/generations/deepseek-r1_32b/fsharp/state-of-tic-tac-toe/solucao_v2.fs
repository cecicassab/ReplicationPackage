module StateOfTicTacToe

type EndGameState = | Ongoing | Draw | Win

type GameError = | InvalidBoard of string

let gameState (board: string list) : EndGameState =
    // Validate board structure
    if board.Length <> 3 then
        raise (InvalidBoard "Invalid board size")
    for row in board do
        if row.Length <> 3 then
            raise (InvalidBoard "Invalid row length")
        for cell in row do
            if cell <> 'X' && cell <> 'O' && cell <> ' ' then
                raise (InvalidBoard "Invalid cell character")
    
    // Count X and O
    let countX, countO =
        board
        |> List.fold (fun (x, o) row ->
            row
            |> Seq.fold (fun (x, o) cell ->
                match cell with
                | 'X' -> (x + 1, o)
                | 'O' -> (x, o + 1)
                | _ -> (x, o)
            ) (x, o)
        ) (0, 0)
    
    // Check counts
    if countX < countO || countX > countO + 1 then
        raise (InvalidBoard "Invalid turn order")
    
    // Check for wins
    let isWin (player: char) =
        // Check rows
        board |> List.exists (fun row ->
            row.[0] = player && row.[1] = player && row.[2] = player
        )
        || 
        // Check columns
        [0; 1; 2] |> List.exists (fun col ->
            board.[0].[col] = player && board.[1].[col] = player && board.[2].[col] = player
        )
        || 
        // Check diagonals
        (board.[0].[0] = player && board.[1].[1] = player && board.[2].[2] = player)
        || 
        (board.[0].[2] = player && board.[1].[1] = player && board.[2].[0] = player)
    
    let xWin = isWin 'X'
    let oWin = isWin 'O'
    
    if xWin && oWin then
        raise (InvalidBoard "Both players have winning lines")
    
    if xWin then
        if countX <> countO + 1 then
            raise (InvalidBoard "X has a winning line but incorrect count")
    
    if oWin then
        if countX <> countO then
            raise (InvalidBoard "O has a winning line but incorrect count")
    
    // Determine the game state
    if xWin || oWin then
        Win
    elif countX + countO = 9 then
        Draw
    else
        Ongoing