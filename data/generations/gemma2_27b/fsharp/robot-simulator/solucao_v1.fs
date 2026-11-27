module RobotSimulator

type Direction = North | East | South | West
type Position = int * int

let create direction position =
    { Direction = direction
      Position = position }

let move instructions robot =
    let rec loop acc direction position instructions =
        match instructions with
        | "" -> { robot with Direction = direction; Position = position }
        | 'R'::rest -> loop (direction) direction (fst position, snd position) rest
        | 'L'::rest -> loop (direction) direction (fst position, snd position) rest
        | 'A'::rest ->
            let (x, y) = position
            match direction with
            | North -> loop (direction) direction (x, y + 1) rest
            | East -> loop (direction) direction (x + 1, y) rest
            | South -> loop (direction) direction (x, y - 1) rest
            | West -> loop (direction) direction (x - 1, y) rest
        | _ -> failwith "Invalid instruction"
    loop robot.Direction robot.Position instructions