module StateOfTicTacToe

type EndGameState =
    | Ongoing
    | Draw
    | Win of char

type GameError =
    | InvalidTurnOrder
    | PlayedAfterWin

let gameState board =
    let rows = [ board.[0]; board.[1]; board.[2] ]
    let columns = [ [ board.[0].[0]; board.[1].[0]; board.[2].[0] ]; [ board.[0].[1]; board.[1].[1]; board.[2].[1] ]; [ board.[0].[2]; board.[1].[2]; board.[2].[2] ] ]
    let diagonals = [ [ board.[0].[0]; board.[1].[1]; board.[2].[2] ]; [ board.[0].[2]; board.[1].[1]; board.[2].[0] ] ]
    let lines = rows @ columns @ diagonals

    let countChar c = board |> List.collect id |> List.filter ((=) c) |> List.length

    let xCount = countChar 'X'
    let oCount = countChar 'O'

    if abs (xCount - oCount) > 1 then
        raise InvalidTurnOrder

    let winningLines = lines |> List.filter (fun line -> line.[0] = line.[1] && line.[1] = line.[2] && line.[0] <> ' ')

    if List.length winningLines > 0 then
        if xCount = oCount then
            raise PlayedAfterWin
        elif xCount = oCount + 1 then
            Win 'X'
        else
            Win 'O'
    elif xCount + oCount = 9 then
        Draw
    else
        Ongoing