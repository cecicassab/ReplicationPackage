module RobotSimulator

type Direction = North | East | South | West
type Position = int * int

let create direction position = (position, direction)

let move instructions robot =
    instructions 
    |> Seq.fold 
        (fun (pos, dir) c -> 
            match c with
            | 'R' -> 
                let index = 
                    match dir with
                    | North -> 0
                    | East -> 1
                    | South -> 2
                    | West -> 3
                let newIndex = (index + 1) % 4
                let newDir = 
                    match newIndex with
                    | 0 -> North
                    | 1 -> East
                    | 2 -> South
                    | 3 -> West
                (pos, newDir)
            | 'L' -> 
                let index = 
                    match dir with
                    | North -> 0
                    | East -> 1
                    | South -> 2
                    | West -> 3
                let newIndex = (index - 1 + 4) % 4
                let newDir = 
                    match newIndex with
                    | 0 -> North
                    | 1 -> East
                    | 2 -> South
                    | 3 -> West
                (pos, newDir)
            | 'A' -> 
                let (dx, dy) =
                    match dir with
                    | North -> (0, 1)
                    | East -> (1, 0)
                    | South -> (0, -1)
                    | West -> (-1, 0)
                let (x, y) = pos
                let newX = x + dx
                let newY = y + dy
                ((newX, newY), dir)
            | _ -> (pos, dir)
        ) 
        robot