module StateOfTicTacToe

type EndGameState =
    | Draw
    | Win

type GameError =
    | InvalidBoard of message: string
    | InvalidTurnOrder
    | ContinuedPlayingAfterWin

let gameState board =
    match board with
    | [ [_;_;_]; [_;_;_]; [_;_;_] ] ->
        match board with
        | [ [x;x;x]; [_;_;_]; [_;_;_] ] when x <> " " ->
            match x with
            | "X" -> Win
            | "O" -> Win
            | _ -> failwith "Invalid board"
        | [ [_;_;_]; [o;o;o]; [_;_;_] ] when o <> " " ->
            match o with
            | "X" -> Win
            | "O" -> Win
            | _ -> failwith "Invalid board"
        | [ [_;_;_]; [_;_;_]; [x;x;x] ] when x <> " " ->
            match x with
            | "X" -> Win
            | "O" -> Win
            | _ -> failwith "Invalid board"
        | [ [x;_;_]; [x;_;_]; [x;_;_] ] when x <> " " ->
            match x with
            | "X" -> Win
            | "O" -> Win
            | _ -> failwith "Invalid board"
        | [ [_;x;_;]; [_;x;_;]; [_;x;_;] ] when x <> " " ->
            match x with
            | "X" -> Win
            | "O" -> Win
            | _ -> failwith "Invalid board"
        | [ [_;_;x]; [_;_;x]; [_;_;x] ] when x <> " " ->
            match x with
            | "X" -> Win
            | "O" -> Win
            | _ -> failwith "Invalid board"
        | [ [x;_;_]; [_;x;_;]; [_;_;x] ] when x <> " " ->
            match x with
            | "X" -> Win
            | "O" -> Win
            | _ -> failwith "Invalid board"
        | [ [_;x;_;]; [x;_;_]; [_;_;x] ] when x <> " " ->
            match x with
            | "X" -> Win
            | "O" -> Win
            | _ -> failwith "Invalid board"
        | _ -> Draw
    | _ -> failwith "Invalid board"