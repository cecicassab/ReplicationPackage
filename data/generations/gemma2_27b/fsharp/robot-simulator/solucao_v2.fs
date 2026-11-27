module RobotSimulator

type Direction = North | East | South | West
type Position = int * int

let create direction position =
    { Direction = direction
      Position = position }

let move instructions robot =
    let rec loop acc direction position = function
        | "" -> { Direction = direction
                  Position = position }
        | "R" :: rest -> loop (acc + 1) (match direction with
                                          | North -> East
                                          | East -> South
                                          | South -> West
                                          | West -> North) position rest
        | "L" :: rest -> loop (acc + 1) (match direction with
                                          | North -> West
                                          | East -> North
                                          | South -> East
                                          | West -> South) position rest
        | "A" :: rest -> loop (acc + 1) direction (match direction with
                                                    | North -> (fst position, snd position + 1)
                                                    | East -> (fst position + 1, snd position)
                                                    | South -> (fst position, snd position - 1)
                                                    | West -> (fst position - 1, snd position)) rest
        | _ -> failwith "Invalid instruction"
    loop 0 robot.Direction robot.Position (List.ofSeq instructions)