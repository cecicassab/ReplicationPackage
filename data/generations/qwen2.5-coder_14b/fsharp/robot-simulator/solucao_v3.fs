module RobotSimulator

type Direction = North | East | South | West
type Position = int * int
type Robot = { direction: Direction; position: Position }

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

let advance (x, y) direction =
    match direction with
    | North -> (x, y + 1)
    | East -> (x + 1, y)
    | South -> (x, y - 1)
    | West -> (x - 1, y)

let create direction position =
    { direction = direction; position = position }

let move instructions robot =
    let rec moveHelper instructions robot =
        match instructions with
        | [] -> robot
        | 'R'::xs -> moveHelper xs { robot with direction = turnRight robot.direction }
        | 'L'::xs -> moveHelper xs { robot with direction = turnLeft robot.direction }
        | 'A'::xs -> moveHelper xs { robot with position = advance robot.position robot.direction }
        | _::xs -> moveHelper xs robot
    moveHelper instructions robot