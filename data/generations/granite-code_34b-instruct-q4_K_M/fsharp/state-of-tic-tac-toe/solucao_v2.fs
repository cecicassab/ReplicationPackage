type EndGameState =
    | Draw
    | Win

type GameError =
    | InvalidBoard of message: string
    | InvalidTurnOrder
    | ContinuedPlayingAfterWin

let gameState (board: string [] []) =
    let rows = board.Length
    let columns = board.[0].Length

    let isInvalidBoard (board: string [] []) =
        // Check if the board is a 2D array of the correct size
        if board.Length <> 3 || board.[0].Length <> 3 then
            true
        else
            // Check if the board is full
            let mutable isFull = true
            for i in 0..rows - 1 do
                for j in 0..columns - 1 do
                    if String.IsNullOrWhiteSpace(board.[i].[j]) then
                        isFull <- false
                        break
                if not isFull then
                    break
            isFull

    if isInvalidBoard board then
        raise (InvalidBoard "The given board is invalid")

    // Check for ongoing game
    let mutable ongoingGame = true
    for i in 0..rows - 1 do
        for j in 0..columns - 1 do
            if String.IsNullOrWhiteSpace(board.[i].[j]) then
                ongoingGame <- false
                break
        if not ongoingGame then
            break

    if ongoingGame then
        return "Ongoing"

    // Check for draw
    let mutable draw = true
    for i in 0..rows - 1 do
        for j in 0..columns - 1 do
            if String.IsNullOrWhiteSpace(board.[i].[j]) then
                draw <- false
                break
        if not draw then
            break

    if draw then
        return "Draw"

    // Check for win
    // TODO: implement win check logic

    // If the game is not ongoing, a draw, or a win, it must be invalid
    raise InvalidTurnOrder