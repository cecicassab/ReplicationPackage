module RobotSimulator

type Direction = North | East | South | West
type Position = int * int

let create direction position =
    { Direction = direction
      Position = position }

let move instructions robot =
    let rec loop acc direction position = function
        | "" -> { robot with Direction = direction; Position = position }
        | "R" :: rest -> loop (direction) direction (fst position, snd position) rest
        | "L" :: rest -> loop (direction) direction (fst position, snd position) rest
        | "A" :: rest ->
            match direction with
            | North -> loop (direction) direction (fst position, snd position + 1) rest
            | East -> loop (direction) direction (fst position + 1, snd position) rest
            | South -> loop (direction) direction (fst position, snd position - 1) rest
            | West -> loop (direction) direction (fst position - 1, snd position) rest
        | _ -> failwith "Invalid instruction"

    loop robot.Direction robot.Position instructions