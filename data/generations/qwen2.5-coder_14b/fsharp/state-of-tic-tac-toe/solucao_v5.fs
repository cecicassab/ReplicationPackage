module StateOfTicTacToe

type EndGameState =
    | Ongoing
    | Draw
    | Win

type GameError =
    | InvalidTurnOrder
    | PlayedAfterWin

let gameState board =
    let rows = [ board.[0]; board.[1]; board.[2] ]
    let columns = [ [ board.[0].[0]; board.[1].[0]; board.[2].[0] ]; [ board.[0].[1]; board.[1].[1]; board.[2].[1] ]; [ board.[0].[2]; board.[1].[2]; board.[2].[2] ] ]
    let diagonals = [ [ board.[0].[0]; board.[1].[1]; board.[2].[2] ]; [ board.[0].[2]; board.[1].[1]; board.[2].[0] ] ]
    let lines = rows @ columns @ diagonals

    let countMarks mark =
        board
        |> List.collect id
        |> List.filter ((=) mark)
        |> List.length

    let xCount = countMarks 'X'
    let oCount = countMarks 'O'

    if xCount < oCount || xCount > oCount + 1 then
        raise InvalidTurnOrder

    let isWinningLine line =
        line |> List.forall ((=) 'X') || line |> List.forall ((=) 'O')

    let winningLines = lines |> List.filter isWinningLine

    if winningLines.Length > 0 then
        if xCount = oCount + 1 then
            Win
        else
            raise PlayedAfterWin
    elif xCount + oCount = 9 then
        Draw
    else
        Ongoing