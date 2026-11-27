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
        board |> List.transpose |> List.forall (fun column -> column |> List.forall (fun cell -> cell = player))

    let checkDiagonals board player =
        (board.[0].[0] = player && board.[1].[1] = player && board.[2].[2] = player) ||
        (board.[0].[2] = player && board.[1].[1] = player && board.[2].[0] = player)

    let checkWin board player =
        checkRows board player || checkColumns board player || checkDiagonals board player

    let countPlayerCells board player =
        board |> List.sumBy (fun row -> row |> List.filter (fun cell -> cell = player) |> List.length)

    let isBoardFull board =
        board |> List.forall (fun row -> row |> List.forall (fun cell -> cell <> ' '))

    let rec checkTurnOrder board player =
        match board with
        | [] -> true
        | row :: rest ->
            let xCount = row |> List.filter (fun cell -> cell = 'X') |> List.length
            let oCount = row |> List.filter (fun cell -> cell = 'O') |> List.length
            if (player = 'X' && xCount > oCount) || (player = 'O' && oCount > xCount) then
                false
            else
                checkTurnOrder rest (if player = 'X' then 'O' else 'X')

    let checkValidBoard board =
        if not (checkTurnOrder board 'X') then
            raise InvalidTurnOrder
        elif checkWin board 'X' && not (isBoardFull board) then
            raise ContinuedPlayingAfterWin
        elif checkWin board 'O' && not (isBoardFull board) then
            raise ContinuedPlayingAfterWin
        else
            true

    try
        checkValidBoard board
        if isBoardFull board then
            Draw
        elif checkWin board 'X' then
            Win 'X'
        elif checkWin board 'O' then
            Win 'O'
        else
            Ongoing
    with
    | :? GameError as e -> raise e