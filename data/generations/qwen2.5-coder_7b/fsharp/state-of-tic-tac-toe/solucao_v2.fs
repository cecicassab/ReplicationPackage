module StateOfTicTacToe

type EndGameState =
    | Ongoing
    | Draw
    | Win of player: char

type GameError =
    | InvalidTurnOrder
    | ContinuedPlayingAfterWin

let gameState board =
    let checkRows board player =
        board |> List.forall (fun row -> row |> List.forall (fun cell -> cell = player))

    let checkColumns board player =
        board |> List.transpose |> checkRows player

    let checkDiagonals board player =
        [ board.[0].[0], board.[1].[1], board.[2].[2]
          board.[0].[2], board.[1].[1], board.[2].[0] ]
        |> checkRows player

    let checkWin board player =
        checkRows board player || checkColumns board player || checkDiagonals board player

    let countMarks board mark =
        board |> List.sumBy (List.filter ((=) mark) >> List.length)

    let isBoardValid board =
        let xCount = countMarks board 'X'
        let oCount = countMarks board 'O'
        xCount = oCount || xCount = oCount + 1

    if not (isBoardValid board) then
        failwithf "Invalid board: %A" board

    let xWins = checkWin board 'X'
    let oWins = checkWin board 'O'

    if xWins && oWins then
        failwith "Invalid board: Both players cannot win simultaneously"

    if xWins then
        Win 'X'
    elif oWins then
        Win 'O'
    elif countMarks board 'X' + countMarks board 'O' = 9 then
        Draw
    else
        Ongoing