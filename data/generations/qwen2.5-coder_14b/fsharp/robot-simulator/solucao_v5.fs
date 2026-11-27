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
    | East -> North
    | South -> East
    | West -> South

let advance = function
    | North -> fun (x, y) -> (x, y + 1)
    | East -> fun (x, y) -> (x + 1, y)
    | South -> fun (x, y) -> (x, y - 1)
    | West -> fun (x, y) -> (x - 1, y)

let create direction position = { direction = direction; position = position }

let move instructions robot =
    let rec moveHelper instructions robot =
        match instructions with
        | [] -> robot
        | 'R'::xs -> moveHelper xs { robot with direction = turnRight robot.direction }
        | 'L'::xs -> moveHelper xs { robot with direction = turnLeft robot.direction }
        | 'A'::xs -> moveHelper xs { robot with position = advance robot.direction robot.position }
        | _ -> failwith "Invalid instruction"
    moveHelper instructions robot

// Example usage:
// let robot = create North (7, 3)
// let finalRobot = move "RAALAL" robot
// printfn "Final position: %A, Facing: %A" finalRobot.position finalRobot.direction