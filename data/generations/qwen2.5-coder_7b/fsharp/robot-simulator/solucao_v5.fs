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
    let rec processInstructions robot = function
        | [] -> robot
        | 'R' :: rest -> processInstructions (turnRight (fst robot), snd robot) rest
        | 'L' :: rest -> processInstructions (turnLeft (fst robot), snd robot) rest
        | 'A' :: rest -> processInstructions (fst robot, moveForward (snd robot) (fst robot)) rest
        | _ :: rest -> processInstructions robot rest
    processInstructions robot instructions