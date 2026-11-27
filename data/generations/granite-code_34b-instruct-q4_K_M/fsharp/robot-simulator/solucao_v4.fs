module RobotSimulator

type Direction = North | East | South | West
type Position = int * int

let create direction position = (direction, position)

let move instructions robot =
    let rec move' (dir, pos) = function
        | [] -> (dir, pos)
        | hd::tl ->
            match hd with
            | 'L' ->
                let newDir =
                    match dir with
                    | North -> West
                    | West -> South
                    | South -> East
                    | East -> North
                move' (newDir, pos) tl
            | 'R' ->
                let newDir =
                    match dir with
                    | North -> East
                    | East -> South
                    | South -> West
                    | West -> North
                move' (newDir, pos) tl
            | 'A' ->
                let newPos =
                    match dir with
                    | North -> (fst pos, snd pos + 1)
                    | East -> (fst pos + 1, snd pos)
                    | South -> (fst pos, snd pos - 1)
                    | West -> (fst pos - 1, snd pos)
                move' (dir, newPos) tl
    move' robot instructions