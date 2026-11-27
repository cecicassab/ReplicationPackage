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

let advance direction (x, y) =
    match direction with
    | North -> (x, y + 1)
    | East -> (x + 1, y)
    | South -> (x, y - 1)
    | West -> (x - 1, y)

let create direction position = (direction, position)

let move instructions robot =
    let rec moveInstructions (direction, position) instructions =
        match instructions with
        | [] -> (direction, position)
        | 'R' :: rest -> moveInstructions (turnRight direction, position) rest
        | 'L' :: rest -> moveInstructions (turnLeft direction, position) rest
        | 'A' :: rest -> moveInstructions (direction, advance direction position) rest
        | _ :: rest -> moveInstructions (direction, position) rest
    moveInstructions robot instructions