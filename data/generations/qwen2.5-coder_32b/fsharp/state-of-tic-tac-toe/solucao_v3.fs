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
        [ board.[0]; board.[1]; board.[2]; // rows
          [board.[0].[0]; board.[1].[0]; board.[2].[0]]; // column 1
          [board.[0].[1]; board.[1].[1]; board.[2].[1]]; // column 2
          [board.[0].[2]; board.[1].[2]; board.[2].[2]]; // column 3
          [board.[0].[0]; board.[1].[1]; board.[2].[2]]; // diagonal 1
          [board.[0].[2]; board.[1].[1]; board.[2].[0]] ] // diagonal 2
    lines |> List.exists (List.forall ((=) mark))

let private isValidBoard board =
    let xCount = countMarks board 'X'
    let oCount = countMarks board 'O'
    xCount = oCount || xCount = oCount + 1

let private checkGameEnd board =
    match checkWin board 'X', checkWin board 'O' with
    | true, _ -> Some (Win 'X')
    | _, true -> Some (Win 'O')
    | false, false when List.concat board |> List.forall ((<>) ' ') -> Some Draw
    | _ -> None

let gameState board =
    if not (isValidBoard board) then
        raise InvalidTurnOrder
    match checkGameEnd board with
    | Some (Win mark) when checkWin board (if mark = 'X' then 'O' else 'X') -> raise ContinuedAfterWin
    | Some result -> result
    | None -> Ongoing