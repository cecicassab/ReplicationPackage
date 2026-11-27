module RobotSimulator

type Direction = North | East | South | West
type Position = int * int

let create direction position = (direction, position)

let move instructions robot =
    let rec move' (dir, (x, y)) = function
        | [] -> (dir, (x, y))
        | hd::tl ->
            match hd with
            | 'L' -> move' (turnLeft dir) (x, y) tl
            | 'R' -> move' (turnRight dir) (x, y) tl
            | 'A' -> move' dir (moveForward dir x y) tl
    move' robot instructions

let turnRight = function
    | North -> East
    | East -> South
    | South -> West
    | West -> North

let turnLeft = function
    | North -> West
    | West -> South
    | South -> East
    | East -> North

let moveForward = function
    | North -> (fun x y -> (x, y + 1))
    | East -> (fun x y -> (x + 1, y))
    | South -> (fun x y -> (x, y - 1))
    | West -> (fun x y -> (x - 1, y))