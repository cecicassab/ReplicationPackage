module StateOfTicTacToe

type EndGameState =
    | Ongoing
    | Draw
    | Win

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
            | 'X' -> xCount <- xCount + 1
            | 'O' -> oCount <- oCount + 1
            | _ -> ()

    if abs (xCount - oCount) <> 1 then
        raise (GameError InvalidTurnOrder)

    let checkLine line =
        line |> Seq.distinct |> Seq.length = 1 && line |> Seq.head <> ' '

    let checkWin =
        let rows = board |> Seq.map (fun row -> row)
        let cols = [0..2] |> Seq.map (fun col -> board |> Seq.map (fun row -> row.[col]))
        let diag1 = [0..2] |> Seq.map (fun i -> board.[i].[i])
        let diag2 = [0..2] |> Seq.map (fun i -> board.[i].[2 - i])
        Seq.any checkLine (rows @ cols @ [diag1] @ [diag2])

    if checkWin then
        Win
    elif xCount + oCount = 9 then
        Draw
    else
        Ongoing