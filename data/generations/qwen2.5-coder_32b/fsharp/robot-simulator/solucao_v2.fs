module RobotSimulator

type Direction = North | East | South | West
type Position = int * int
type Robot = { Direction: Direction; Position: Position }

let create direction position = { Direction = direction; Position = position }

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

let advance position direction =
    match direction with
    | North -> (fst position, snd position + 1)
    | East -> (fst position + 1, snd position)
    | South -> (fst position, snd position - 1)
    | West -> (fst position - 1, snd position)

let move instructions robot =
    let rec processInstructions robot instructions =
        match instructions with
        | [] -> robot
        | 'R'::xs -> processInstructions { robot with Direction = turnRight robot.Direction } xs
        | 'L'::xs -> processInstructions { robot with Direction = turnLeft robot.Direction } xs
        | 'A'::xs -> processInstructions { robot with Position = advance robot.Position robot.Direction } xs
        | _::xs -> processInstructions robot xs
    processInstructions robot (List.ofSeq instructions)