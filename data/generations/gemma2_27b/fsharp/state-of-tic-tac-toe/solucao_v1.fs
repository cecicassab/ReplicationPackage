module StateOfTicTacToe

type EndGameState =
    | Ongoing
    | Draw
    | Win of char

type GameError =
    | InvalidTurnOrder
    | GameAlreadyEnded

let gameState board =
    let mutable xCount = 0
    let mutable oCount = 0
    let mutable lastPlayer = 'X'

    for row in board do
        for cell in row do
            match cell with
            | 'X' -> xCount <- xCount + 1
            | 'O' -> oCount <- oCount + 1
            | _ -> ()

    if abs (xCount - oCount) <> 0 || abs (xCount - oCount) <> 1 then
        raise (GameError InvalidTurnOrder)

    let checkLine line =
        match List.distinct line with
        | ['X'] -> Some 'X'
        | ['O'] -> Some 'O'
        | _ -> None

    let checkRows = board |> List.map checkLine |> List.tryFind (fun x -> x.IsSome)
    let checkCols =
        List.init 3 (fun i -> board |> List.map (fun row -> row.[i]))
        |> List.map checkLine
        |> List.tryFind (fun x -> x.IsSome)

    let checkDiagonals =
        [
            [board.[0].[0]; board.[1].[1]; board.[2].[2]];
            [board.[0].[2]; board.[1].[1]; board.[2].[0]]
        ]
        |> List.map checkLine
        |> List.tryFind (fun x -> x.IsSome)

    match (checkRows, checkCols, checkDiagonals) with
    | (Some 'X', _, _), (_, _, _) -> Win 'X'
    | (_, Some 'X', _), (_, _, _) -> Win 'X'
    | (_, _, Some 'X'), (_, _, _) -> Win 'X'
    | (Some 'O', _, _), (_, _, _) -> Win 'O'
    | (_, Some 'O', _), (_, _, _) -> Win 'O'
    | (_, _, Some 'O'), (_, _, _) -> Win 'O'
    | _ when xCount + oCount = 9 -> Draw
    | _ -> Ongoing