module StateOfTicTacToe

type EndGameState =
    | Ongoing
    | Draw
    | Win of player: char

type GameError =
    | InvalidTurnOrder
    | ContinuedPlayingAfterWin

let gameState board =
    let checkRows board =
        board
        |> List.map (List.contains 'X')
        |> List.contains true
        || board
        |> List.map (List.contains 'O')
        |> List.contains true

    let checkColumns board =
        board
        |> List.transpose
        |> checkRows

    let checkDiagonals board =
        [ board.[0].[0], board.[1].[1], board.[2].[2]
          board.[0].[2], board.[1].[1], board.[2].[0] ]
        |> List.map (List.contains 'X')
        |> List.contains true
        || [ board.[0].[0], board.[1].[1], board.[2].[2]
             board.[0].[2], board.[1].[1], board.[2].[0] ]
        |> List.map (List.contains 'O')
        |> List.contains true

    let checkWin board =
        checkRows board
        || checkColumns board
        || checkDiagonals board

    let countXs board =
        board |> List.collect id |> List.filter ((=) 'X') |> List.length

    let countOs board =
        board |> List.collect id |> List.filter ((=) 'O') |> List.length

    let isInvalidTurnOrder board =
        countXs board > countOs

    let isContinuedPlayingAfterWin board =
        checkWin board && (countXs board <> countOs + 1 && countOs <> countXs + 1)

    if isInvalidTurnOrder board then
        raise InvalidTurnOrder
    elif isContinuedPlayingAfterWin board then
        raise ContinuedPlayingAfterWin
    elif checkWin board then
        if countXs board > countOs then
            Win 'X'
        else
            Win 'O'
    elif countXs board + countOs = 9 then
        Draw
    else
        Ongoing