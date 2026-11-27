module StateOfTicTacToe

type EndGameState =
    | Ongoing
    | Draw
    | Win of char

type GameError =
    | InvalidTurnOrder
    | GameAlreadyEnded

let gameState board =
    let mutable xCount = 0
    let mutable oCount = 0
    let mutable lastPlayer = 'X'

    for row in board do
        for cell in row do
            match cell with
            | 'X' ->
                xCount <- xCount + 1
                lastPlayer <- 'O'
            | 'O' ->
                oCount <- oCount + 1
                lastPlayer <- 'X'
            | _ -> ()

    if abs (xCount - oCount) <> 1 then
        raise (GameError InvalidTurnOrder)

    let checkLine line =
        match List.distinct line with
        | ['X'] | ['O'] -> true
        | _ -> false

    let checkDiagonal board =
        let diag1 = [board.[0].[0]; board.[1].[1]; board.[2].[2]]
        let diag2 = [board.[0].[2]; board.[1].[1]; board.[2].[0]]
        checkLine diag1 || checkLine diag2

    let checkRows board =
        List.any checkLine board

    let checkCols board =
        List.any checkLine (List.transpose board)

    if checkRows board || checkCols board || checkDiagonal board then
        Win lastPlayer
    elif xCount + oCount = 9 then
        Draw
    else
        Ongoing