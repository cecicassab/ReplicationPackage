module StateOfTicTacToe

type EndGameState =
    | Ongoing
    | Draw
    | Win of char

type GameError =
    | InvalidTurnOrder
    | ContinuedPlayingAfterWin

let private checkWin board =
    let lines = 
        [ board.[0]; board.[1]; board.[2];
          [ board.[0].[0]; board.[1].[0]; board.[2].[0] ];
          [ board.[0].[1]; board.[1].[1]; board.[2].[1] ];
          [ board.[0].[2]; board.[1].[2]; board.[2].[2] ];
          [ board.[0].[0]; board.[1].[1]; board.[2].[2] ];
          [ board.[0].[2]; board.[1].[1]; board.[2].[0] ] ]
    lines 
    |> List.tryFind (fun line -> line |> List.forall (fun x -> x = 'X') || line |> List.forall (fun x -> x = 'O'))

let private countMarks board =
    let count mark =
        board 
        |> List.collect id 
        |> List.filter ((=) mark) 
        |> List.length
    let xCount = count 'X'
    let oCount = count 'O'
    xCount, oCount

let private validateBoard board =
    let xCount, oCount = countMarks board
    if oCount > xCount || xCount - oCount > 1 then
        Error InvalidTurnOrder
    else
        Ok ()

let private checkGameState board =
    match checkWin board with
    | Some line when line |> List.forall (fun x -> x = 'X') -> Win 'X'
    | Some line when line |> List.forall (fun x -> x = 'O') -> Win 'O'
    | None ->
        let xCount, oCount = countMarks board
        if xCount + oCount = 9 then
            Draw
        else
            Ongoing

let gameState board =
    match validateBoard board with
    | Error e -> failwithf "%A" e
    | Ok () ->
        match checkGameState board with
        | Win player -> printfn "Game ended in a win for %c" player; Win player
        | Draw -> printfn "Game ended in a draw"; Draw
        | Ongoing -> printfn "Game is ongoing"; Ongoing