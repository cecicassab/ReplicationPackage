module RobotSimulator

type Direction = North | East | South | West
type Position = int * int

let create direction position =
    { Direction = direction
      Position = position }

let move instructions robot =
    let mutable currentRobot = robot
    for instruction in instructions do
        match instruction with
        | 'R' -> currentRobot <- { currentRobot with Direction = 
                                        match currentRobot.Direction with
                                        | North -> East
                                        | East -> South
                                        | South -> West
                                        | West -> North }
        | 'L' -> currentRobot <- { currentRobot with Direction = 
                                        match currentRobot.Direction with
                                        | North -> West
                                        | East -> North
                                        | South -> East
                                        | West -> South }
        | 'A' -> 
            match currentRobot.Direction with
            | North -> currentRobot <- { currentRobot with Position = (fst currentRobot.Position, snd currentRobot.Position + 1) }
            | East -> currentRobot <- { currentRobot with Position = (fst currentRobot.Position + 1, snd currentRobot.Position) }
            | South -> currentRobot <- { currentRobot with Position = (fst currentRobot.Position, snd currentRobot.Position - 1) }
            | West -> currentRobot <- { currentRobot with Position = (fst currentRobot.Position - 1, snd currentRobot.Position) }
        | _ -> ()
    currentRobot