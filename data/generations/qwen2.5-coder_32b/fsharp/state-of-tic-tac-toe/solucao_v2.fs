module StateOfTicTacToe

type EndGameState =
    | Ongoing
    | Draw
    | Win of char

type GameError =
    | InvalidTurnOrder
    | ContinuedAfterWin

let private countMarks board mark =
    board |> List.concat |> List.filter ((=) mark) |> List.length

let private checkWin board mark =
    let lines =
        board @
        [ for i in 0 .. 2 -> [ board.[0].[i]; board.[1].[i]; board.[2].[i] ] ] @
        [ [ board.[0].[0]; board.[1].[1]; board.[2].[2] ];
          [ board.[0].[2]; board.[1].[1]; board.[2].[0] ] ]
    lines |> List.exists (List.forall ((=) mark))

let private isValidTurnOrder board =
    let xCount = countMarks board 'X'
    let oCount = countMarks board 'O'
    xCount = oCount || xCount = oCount + 1

let private hasWinner board =
    match checkWin board 'X', checkWin board 'O' with
    | true, false -> Some (Win 'X')
    | false, true -> Some (Win 'O')
    | _ -> None

let gameState board =
    if not (isValidTurnOrder board) then
        raise InvalidTurnOrder
    elif board |> List.concat |> List.forall (fun c -> c <> ' ') then
        match hasWinner board with
        | Some _ -> raise ContinuedAfterWin
        | None -> Draw
    else
        match hasWinner board with
        | Some result -> result
        | None -> Ongoing