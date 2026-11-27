module RobotSimulator

type Direction = North | East | South | West
type Position = int * int
type Robot = { direction: Direction; position: Position }

let create direction position = { direction = direction; position = position }

let turnRight robot =
    match robot.direction with
    | North -> { robot with direction = East }
    | East -> { robot with direction = South }
    | South -> { robot with direction = West }
    | West -> { robot with direction = North }

let turnLeft robot =
    match robot.direction with
    | North -> { robot with direction = West }
    | East -> { robot with direction = North }
    | South -> { robot with direction = East }
    | West -> { robot with direction = South }

let advance robot =
    match robot.direction with
    | North -> { robot with position = (fst robot.position, snd robot.position + 1) }
    | East -> { robot with position = (fst robot.position + 1, snd robot.position) }
    | South -> { robot with position = (fst robot.position, snd robot.position - 1) }
    | West -> { robot with position = (fst robot.position - 1, snd robot.position) }

let move instructions robot =
    let rec moveHelper instructions robot =
        match instructions with
        | [] -> robot
        | 'R'::xs -> moveHelper xs (turnRight robot)
        | 'L'::xs -> moveHelper xs (turnLeft robot)
        | 'A'::xs -> moveHelper xs (advance robot)
        | _ -> failwith "Invalid instruction"
    moveHelper instructions robot