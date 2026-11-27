module StateOfTicTacToe

type EndGameState =
    | Ongoing
    | Draw
    | Win of char

type GameError =
    | InvalidTurnOrder
    | ContinuedPlayingAfterWin

let gameState board =
    let rows = [board.[0]; board.[1]; board.[2]]
    let columns = [for i in 0..2 -> [board.[0].[i]; board.[1].[i]; board.[2].[i]]]
    let diagonals = [[board.[0].[0]; board.[1].[1]; board.[2].[2]]; [board.[0].[2]; board.[1].[1]; board.[2].[0]]]
    let lines = rows @ columns @ diagonals

    let countChar c = Seq.filter ((=) c) >> Seq.length
    let xCount = countChar 'X' board
    let oCount = countChar 'O' board

    if xCount < oCount || xCount > oCount + 1 then
        raise InvalidTurnOrder

    let winningLines = lines |> List.filter (fun line -> line |> Seq.distinct |> Seq.length = 1 && line.[0] <> ' ')
    if winningLines.Length > 0 then
        if xCount = oCount then
            raise ContinuedPlayingAfterWin
        else
            Win winningLines.[0].[0]
    elif xCount + oCount = 9 then
        Draw
    else
        Ongoing