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
        match Seq.distinct line with
        | [|'X'|]-> Win 'X'
        | [|'O'|]-> Win 'O'
        | _ -> Ongoing

    let rows = [| board.[0]; board.[1]; board.[2] |]
    let cols = [| [|board.[0].[0]; board.[1].[0]; board.[2].[0]|];
                 [|board.[0].[1]; board.[1].[1]; board.[2].[1]|];
                 [|board.[0].[2]; board.[1].[2]; board.[2].[2]|] |]
    let diags = [| [|board.[0].[0]; board.[1].[1]; board.[2].[2]|];
                  [|board.[0].[2]; board.[1].[1]; board.[2].[0]|] |]

    let result =
        Seq.fold (fun acc line ->
            match acc with
            | Win _ -> acc
            | _ -> checkLine line
        ) Ongoing (rows @ cols @ diags)

    match result with
    | Win _ -> result
    | Ongoing when xCount + oCount = 9 -> Draw
    | _ -> result