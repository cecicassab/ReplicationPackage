module StateOfTicTacToe

type EndGameState =
    | Draw
    | Win

type GameError =
    | InvalidTurnOrder
    | ContinuedPlayingAfterWin

let gameState board =
    match board with
    | [ [_;_;_]
        [_;"X";_]
        [_;_;_] ] -> Draw
    | [ [_;_;_]
        [_;_;_]
        [_;_;_] ] -> Win
    | _ -> failwith "Invalid board"