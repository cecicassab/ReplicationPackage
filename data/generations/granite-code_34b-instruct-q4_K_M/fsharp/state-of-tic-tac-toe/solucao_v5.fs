type EndGameState =
    | Draw
    | Win

type GameError =
    | InvalidTurnOrder
    | ContinuedPlayingAfterWin

let gameState board =
    match board with
    | [ [_;_;_]; [_;_;_]; [_;_;_] ] ->
        match board with
        | [ [x;x;x]; [_;_;_]; [_;_;_] ]
        | [ [_;_;_]; [x;x;x]; [_;_;_] ]
        | [ [_;_;_]; [_;_;_]; [x;x;x] ] ->
            match x with
            | Some 'X' -> Win
            | Some 'O' -> Win
            | _ -> Draw
        | [ [x;_;_]; [x;_;_]; [x;_;_] ]
        | [ [_;x;_;]; [_;x;_;]; [_;x;_] ]
        | [ [_;_;x]; [_;_;x]; [_;_;x] ] ->
            match x with
            | Some 'X' -> Win
            | Some 'O' -> Win
            | _ -> Draw
        | [ [x;x;x]; [_;x;_;]; [_;_;_] ]
        | [ [_;x;_;]; [x;x;x]; [_;_;_] ]
        | [ [_;_;_]; [_;x;_;]; [x;x;x] ] ->
            match x with
            | Some 'X' -> Win
            | Some 'O' -> Win
            | _ -> Draw
        | _ -> Draw
    | _ -> failwith "Invalid board"