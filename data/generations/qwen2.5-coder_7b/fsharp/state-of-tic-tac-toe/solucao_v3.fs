module StateOfTicTacToe

type EndGameState =
    | Ongoing
    | Draw
    | Win of player: char

type GameError =
    | InvalidTurnOrder
    | ContinuedPlayingAfterWin

let gameState board =
    let isValidBoard board =
        let countX = board |> Seq.filter ((=) 'X') |> Seq.length
        let countO = board |> Seq.filter ((=) 'O') |> Seq.length
        countX = countO || countX = countO + 1

    let isWinningBoard board player =
        let lines = 
            [ board.[0..2]
              board.[3..5]
              board.[6..8]
              board.[0] :: board.[3] :: board.[6] :: []
              board.[1] :: board.[4] :: board.[7] :: []
              board.[2] :: board.[5] :: board.[8] :: []
              board.[0] :: board.[4] :: board.[8] :: []
              board.[2] :: board.[4] :: board.[6] :: [] ]
        lines |> List.exists (fun line -> line |> Seq.forall ((=) player))

    let isDraw board =
        board |> Seq.forall (fun cell -> cell = 'X' || cell = 'O')

    if not (isValidBoard board) then
        raise InvalidTurnOrder
    elif isWinningBoard board 'X' then
        if isWinningBoard board 'O' then
            raise ContinuedPlayingAfterWin
        else
            Win 'X'
    elif isWinningBoard board 'O' then
        Win 'O'
    elif isDraw board then
        Draw
    else
        Ongoing