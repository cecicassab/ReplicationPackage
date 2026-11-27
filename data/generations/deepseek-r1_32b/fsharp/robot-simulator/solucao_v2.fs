module RobotSimulator

type Direction = North | East | South | West
type Position = int * int

let directions = [North; East; South; West]

let changeDirection currentDir delta = 
    let currentIndex = List.indexOf currentDir directions
    let newIndex = (currentIndex + delta + 4) % 4
    directions[newIndex]

let getDelta direction = 
    match direction with
    | North -> (0, 1)
    | East -> (1, 0)
    | South -> (0, -1)
    | West -> (-1, 0)

let create direction position = (position, direction)

let move instructions robot = 
    instructions 
    |> Seq.fold (fun state inst -> 
        let (pos, dir) = state
        match inst with
        | 'R' -> (pos, changeDirection dir 1)
        | 'L' -> (pos, changeDirection dir -1)
        | 'A' -> 
            let (dx, dy) = getDelta dir
            ( (pos |> fst + dx, pos |> snd + dy), dir )
        | _ -> state
    ) robot