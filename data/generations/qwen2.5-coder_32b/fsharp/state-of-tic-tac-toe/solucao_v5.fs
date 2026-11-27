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

let private isValidTurnOrder board =
    let xCount = countMarks board 'X'
    let oCount = countMarks board 'O'
    (xCount = oCount) || (xCount = oCount + 1)

let private hasWinner board mark =
    let lines =
        board @
        (List.map List.head board :: List.map List.tail board :: []) @
        [[board.[0].[0]; board.[1].[1]; board.[2].[2]];
         [board.[0].[2]; board.[1].[1]; board.[2].[0]]]
    lines |> List.exists (List.forall ((=) mark))

let private isBoardFull board =
    board |> List.concat |> List.forall ((<>) ' ')

let gameState board =
    if not (isValidTurnOrder board) then
        raise InvalidTurnOrder
    elif hasWinner board 'X' then
        Win 'X'
    elif hasWinner board 'O' then
        raise ContinuedAfterWin
    elif isBoardFull board then
        Draw
    else
        Ongoing