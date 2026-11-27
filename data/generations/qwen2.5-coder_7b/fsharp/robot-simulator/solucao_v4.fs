module RobotSimulator

type Direction = North | East | South | West
type Position = int * int

let create direction position = (direction, position)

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

let move instructions robot =
    let rec moveInstructions (direction, position) instructions =
        match instructions with
        | [] -> (direction, position)
        | 'R' :: rest -> moveInstructions (turnRight direction, position) rest
        | 'L' :: rest -> moveInstructions (turnLeft direction, position) rest
        | 'A' :: rest -> 
            let (dx, dy) =
                match direction with
                | North -> (0, 1)
                | East -> (1, 0)
                | South -> (0, -1)
                | West -> (-1, 0)
            moveInstructions (direction, (fst position + dx, snd position + dy)) rest
    moveInstructions robot instructions