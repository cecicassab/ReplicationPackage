module RobotSimulator

type Direction = North | East | South | West
type Position = int * int
type Robot = { direction: Direction; position: Position }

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

let advance = function
    | North, (x, y) -> (x, y + 1)
    | East, (x, y) -> (x + 1, y)
    | South, (x, y) -> (x, y - 1)
    | West, (x, y) -> (x - 1, y)

let create direction position = { direction = direction; position = position }

let move instructions robot =
    let rec moveHelper instructions robot =
        match instructions with
        | [] -> robot
        | 'R'::xs -> moveHelper xs { robot with direction = turnRight robot.direction }
        | 'L'::xs -> moveHelper xs { robot with direction = turnLeft robot.direction }
        | 'A'::xs -> moveHelper xs { robot with position = advance (robot.direction, robot.position) }
        | _::xs -> moveHelper xs robot
    moveHelper instructions robot