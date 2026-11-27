module GoCounting

type Player = Black | White | Empty

type Board = Player[,]

let getNeighbors (x, y) (board: Board) =
    let width = Array2D.length1 board
    let height = Array2D.length2 board
    [ for dx, dy in [(-1, 0); (1, 0); (0, -1); (0, 1)] do
        let nx, ny = x + dx, y + dy
        if nx >= 0 && nx < width && ny >= 0 && ny < height then
            yield (nx, ny) ]

let rec explore (visited: Set<(int * int)>) (player: Player) (x, y) (board: Board) =
    if Set.contains (x, y) visited then
        visited
    else
        let neighbors = getNeighbors (x, y) board
        let newVisited = Set.add (x, y) visited
        let validNeighbors = neighbors |> List.filter (fun (nx, ny) -> board.[nx, ny] = player || board.[nx, ny] = Empty)
        validNeighbors |> List.fold (fun acc (nx, ny) -> explore acc player (nx, ny) board) newVisited

let getTerritory (x, y) (board: Board) =
    if board.[x, y] <> Empty then
        Set.empty
    else
        explore Set.empty Empty (x, y) board

let countTerritory (board: Board) =
    let width = Array2D.length1 board
    let height = Array2D.length2 board
    let mutable visited = Set.empty
    let mutable territories = Map.empty

    for x in 0 .. width - 1 do
        for y in 0 .. height - 1 do
            if board.[x, y] = Empty && not (Set.contains (x, y) visited) then
                let territory = getTerritory (x, y) board
                visited <- Set.union visited territory
                let player = 
                    territory 
                    |> Seq.map (fun (tx, ty) -> board.[tx, ty]) 
                    |> Seq.filter (fun p -> p <> Empty) 
                    |> Seq.distinct 
                    |> Seq.tryHead 
                    |> Option.defaultValue Empty
                territories <- Map.add territory player territories

    territories

// Example usage:
// let board = array2D [['I'; 'O'; 'O'; 'I']; ['O'; ' '; ' '; 'O']; ['O'; ' '; 'O'; 'I']; ['I'; 'O'; 'I'; ' ']]
// let result = countTerritory board