module StateOfTicTacToe

type EndGameState =
    | Ongoing
    | Draw
    | Win of char

type GameError =
    | InvalidTurnOrder
    | ContinuedAfterWin

let private isValidBoard board =
    let xs = board |> List.concat |> List.filter ((=)'X') |> List.length
    let os = board |> List.concat |> List.filter ((=)'O') |> List.length
    xs - os = 0 || xs - os = 1

let private hasWinner board =
    let lines =
        board @
        (List.mapi (fun i _ -> [board.[0].[i]; board.[1].[i]; board.[2].[i]]) [0..2]) @
        [[board.[0].[0]; board.[1].[1]; board.[2].[2]]; [board.[0].[2]; board.[1].[1]; board.[2].[0]]]
    lines
    |> List.tryFind (fun line -> line.[0] <> ' ' && line.[0] = line.[1] && line.[1] = line.[2])

let gameState board =
    if not (isValidBoard board) then
        raise InvalidTurnOrder
    match hasWinner board with
    | Some [winner; _; _] ->
        if board |> List.concat |> List.exists ((=)' ') then
            raise ContinuedAfterWin
        Win winner
    | None ->
        if board |> List.concat |> List.exists ((=)' ') then
            Ongoing
        else
            Draw