module StateOfTicTacToe

type EndGameState =
    | Ongoing
    | Draw
    | Win of char

type GameError =
    | InvalidTurnOrder
    | ContinuedAfterWin

let private isValidBoard board =
    let countChar c = board |> List.concat |> List.filter ((=) c) |> List.length
    let xCount = countChar 'X'
    let oCount = countChar 'O'
    xCount = oCount || xCount = oCount + 1

let private hasWinner board =
    let lines =
        board @
        [ for i in 0 .. 2 -> [ board.[0].[i]; board.[1].[i]; board.[2].[i] ] ] @
        [ [ board.[0].[0]; board.[1].[1]; board.[2].[2] ];
          [ board.[0].[2]; board.[1].[1]; board.[2].[0] ] ]
    lines
    |> List.tryPick (fun line ->
        match line with
        | [ 'X'; 'X'; 'X' ] -> Some (Win 'X')
        | [ 'O'; 'O'; 'O' ] -> Some (Win 'O')
        | _ -> None)

let private isDraw board =
    board |> List.concat |> List.forall ((<>) ' ')

let gameState board =
    if not (isValidBoard board) then
        failwith "InvalidTurnOrder"
    elif let Some result = hasWinner board in result.IsSome then
        result.Value
    elif isDraw board then
        Draw
    else
        Ongoing