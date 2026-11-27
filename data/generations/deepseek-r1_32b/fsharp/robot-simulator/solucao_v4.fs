module RobotSimulator

type Direction = North | East | South | West
type Position = int * int

let create direction position = (position, direction)

let directionToInt = function
    | North -> 0
    | East -> 1
    | South -> 2
    | West -> 3

let intToDirection i =
    match i % 4 with
    | 0 -> North
    | 1 -> East
    | 2 -> South
    | 3 -> West
    | _ -> failwith "Invalid direction index"

let getDelta = function
    | North -> (0, 1)
    | East -> (1, 0)
    | South -> (0, -1)
    | West -> (-1, 0)

let processInstruction c (pos, dir) =
    match c with
    | 'R' ->
        let currentInt = directionToInt dir
        let newInt = (currentInt + 1) % 4
        let newDir = intToDirection newInt
        (pos, newDir)
    | 'L' ->
        let currentInt = directionToInt dir
        let newInt = (currentInt - 1) % 4
        let newDir = intToDirection newInt
        (pos, newDir)
    | 'A' ->
        let dx, dy = getDelta dir
        let x, y = pos
        let newX = x + dx
        let newY = y + dy
        ((newX, newY), dir)
    | _ ->
        (pos, dir)

let move instructions robot =
    instructions
    |> Seq.fold (fun robot' c -> processInstruction c robot') robot