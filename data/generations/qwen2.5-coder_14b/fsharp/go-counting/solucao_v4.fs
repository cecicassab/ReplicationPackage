module GoCounting

type Board = char[,]

let rec findTerritory board (x, y) player visited =
    if x < 0 || x >= Array2D.length1 board || y < 0 || y >= Array2D.length2 board || (x, y) |> Set.contains visited then
        Set.empty
    elif board.[x, y] = '.' then
        let neighbors = [(x - 1, y); (x + 1, y); (x, y - 1); (x, y + 1)]
        let visited' = Set.add (x, y) visited
        neighbors
        |> List.fold (fun acc (nx, ny) ->
            if board.[nx, ny] = player then
                acc
            else
                acc |> Set.union (findTerritory board (nx, ny) player visited')
        ) visited'
    else
        Set.empty

let countTerritory board =
    let mutable visited = Set.empty
    let mutable territories = Map.empty

    for x in 0 .. Array2D.length1 board - 1 do
        for y in 0 .. Array2D.length2 board - 1 do
            if board.[x, y] <> '.' && not (Set.contains (x, y) visited) then
                let territory = findTerritory board (x, y) board.[x, y] visited
                visited <- Set.union visited territory
                territories <- territories |> Map.add board.[x, y] (territory |> Set.count)

    territories

// Example usage:
// let board = [|"IOOI"; "O  O"; "O OI"; "IOI "|]
// let result = countTerritory board
// printfn "%A" result