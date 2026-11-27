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
                let (x, y) = pos
                let newPos =
                    match dir with
                    | North -> (x, y + 1)
                    | East -> (x + 1, y)
                    | South -> (x, y - 1)
                    | West -> (x - 1, y)
                move' (dir, newPos) tl
    move' robot instructions