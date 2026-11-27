module RobotSimulator

type Direction = North | East | South | West
type Position = int * int

let directions = [North; East; South; West]

let create direction position = 
    (direction, position)

let move instructions robot = 
    let processInstruction c (dir, pos) =
        match c with
        | 'R' ->
            let index = List.findIndex (fun d -> d = dir) directions
            let newIndex = (index + 1) % 4
            (directions[newIndex], pos)
        | 'L' ->
            let index = List.findIndex (fun d -> d = dir) directions
            let newIndex = (index - 1 + 4) % 4
            (directions[newIndex], pos)
        | 'A' ->
            let (x, y) = pos
            match dir with
            | North -> (dir, (x, y + 1))
            | East -> (dir, (x + 1, y))
            | South -> (dir, (x, y - 1))
            | West -> (dir, (x - 1, y))
        | _ -> (dir, pos)
    Seq.fold processInstruction robot instructions