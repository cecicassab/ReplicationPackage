module RobotSimulator

type Direction = North | East | South | West
type Position = int * int

let turnRight direction =
    match direction with
    | North -> East
    | East -> South
    | South -> West
    | West -> North

let turnLeft direction =
    match direction with
    | North -> West
    | West -> South
    | South -> East
    | East -> North

let moveForward (x, y) direction =
    match direction with
    | North -> (x, y + 1)
    | East -> (x + 1, y)
    | South -> (x, y - 1)
    | West -> (x - 1, y)

let create direction position = (direction, position)

let move instructions robot =
    let rec processInstructions (direction, position) = function
        | [] -> (direction, position)
        | 'R' :: rest -> processInstructions (turnRight direction) rest
        | 'L' :: rest -> processInstructions (turnLeft direction) rest
        | 'A' :: rest -> processInstructions (direction, moveForward position direction) rest
        | _ :: rest -> processInstructions (direction, position) rest
    processInstructions robot instructions