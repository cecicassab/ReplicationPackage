module GoCounting

open System.Collections.Generic

type Point = int * int

type Board = Map<Point, char>

let directions = [(0, 1); (1, 0); (0, -1); (-1, 0)]

let rec floodFill board visited point player =
    if Map.containsKey point visited || Map.tryFind point board |> Option.map (fun c -> c <> player && c <> ' ') = Some true then
        visited
    else
        let newVisited = Map.add point player visited
        let newPoints = directions |> List.map (fun (dx, dy) -> (fst point + dx, snd point + dy))
        newPoints |> List.fold floodFill newVisited point player

let countTerritory board =
    let mutable visited = Map.empty
    let mutable territory = Map.empty

    for point in board |> Map.keys do
        if not (Map.containsKey point visited) then
            let player = board.[point]
            let filled = floodFill board visited point player
            territory <- Map.add player (Map.filter (fun k _ -> Map.containsKey k filled) territory |> Map.count) territory
            visited <- Map.union visited filled

    territory