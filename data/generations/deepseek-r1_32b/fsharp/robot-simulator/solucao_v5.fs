module RobotSimulator

type Direction = North | East | South | West
type Position = int * int

let create direction position = 
    let dirInt = 
        match direction with
        | North -> 0
        | East -> 1
        | South -> 2
        | West -> 3
    (position, dirInt)

let move instructions robot = 
    let (pos, dir) = robot
    let newRobot = 
        instructions 
        |> Seq.fold (fun (pos, dir) c -> 
            match c with
            | 'R' -> 
                let newDir = (dir + 1) %4
                (pos, newDir)
            | 'L' -> 
                let newDir = (dir - 1 + 4) %4
                (pos, newDir)
            | 'A' -> 
                let (x,y) = pos
                let newx, newy = 
                    match dir with
                    | 0 -> (x, y+1)
                    | 1 -> (x+1, y)
                    | 2 -> (x, y-1)
                    | 3 -> (x-1, y)
                ((newx, newy), dir)
            | _ -> 
                (pos, dir)
        ) (pos, dir)
    newRobot