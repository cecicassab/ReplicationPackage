module GoCounting

type Player = Black | White | Empty

let rec findTerritory board (x, y) visited =
    if x < 0 || x >= Array.length board || y < 0 || y >= Array.length board.[0] || Set.contains (x, y) visited then
        Set.empty
    else
        match board.[x].[y] with
        | Empty ->
            let neighbors = [(x - 1, y); (x + 1, y); (x, y - 1); (x, y + 1)]
            let newVisited = Set.add (x, y) visited
            let neighborTerritories = List.map (findTerritory board) neighbors
            List.fold Set.union newVisited neighborTerritories
        | _ -> Set.empty

let countTerritory board =
    let mutable visited = Set.empty
    let mutable territories = Map.empty

    for x in 0 .. Array.length board - 1 do
        for y in 0 .. Array.length board.[0] - 1 do
            if board.[x].[y] = Empty && not (Set.contains (x, y) visited) then
                let territory = findTerritory board (x, y) visited
                visited <- Set.union visited territory
                let player = 
                    territory
                    |> Seq.map (fun (x, y) -> board.[x].[y])
                    |> Seq.distinct
                    |> Seq.tryFind (fun p -> p <> Empty)
                    |> Option.defaultValue Empty
                territories <- Map.add territory player territories

    territories

// Example usage:
// let board = [|
//     [| Empty; Black; Empty; Black |];
//     [| Black; Empty; Empty; Black |];
//     [| Black; Empty; Black; Empty |];
//     [| Empty; Black; Empty; Empty |]
// |]
// countTerritory board