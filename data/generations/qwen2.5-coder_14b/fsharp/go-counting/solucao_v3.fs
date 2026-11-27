module GoCounting

type Player = Black | White | Empty

type Board = Player array array

let getNeighbors (x, y) (board: Board) =
    let height = Array.length board
    let width = Array.length board.[0]
    let directions = [ (0, 1); (1, 0); (0, -1); (-1, 0) ]
    directions
    |> List.filter (fun (dx, dy) ->
        let nx, ny = x + dx, y + dy
        nx >= 0 && nx < width && ny >= 0 && ny < height)
    |> List.map (fun (dx, dy) -> (x + dx, y + dy))

let rec explore (x, y) (board: Board) (visited: bool array array) (player: Player) =
    if visited.[y].[x] then
        []
    else
        visited.[y].[x] <- true
        if board.[y].[x] = player then
            let neighbors = getNeighbors (x, y) board
            neighbors @ List.collect (fun (nx, ny) -> explore (nx, ny) board visited player) neighbors
        else
            []

let getTerritory (x, y) (board: Board) =
    let height = Array.length board
    let width = Array.length board.[0]
    let visited = Array2D.create height width false
    explore (x, y) board visited board.[y].[x]

let countTerritory (board: Board) =
    let height = Array.length board
    let width = Array.length board.[0]
    let mutable territories = Map.empty
    for y in 0 .. height - 1 do
        for x in 0 .. width - 1 do
            if board.[y].[x] = Empty then
                let territory = getTerritory (x, y) board
                let player = board.[y].[x]
                territories <- territories.Add((player, territory), territory.Length)
    territories

// Example usage:
// let board = [|
//     [| Empty; Black; Empty; Black |];
//     [| Black; Empty; Empty; Black |];
//     [| Black; Empty; Black; Empty |];
//     [| Empty; Black; Empty; Empty |]
// |]
// countTerritory board