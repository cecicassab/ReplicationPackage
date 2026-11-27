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

let rec explore (x, y) (board: Board) visited =
    if Set.contains (x, y) visited then
        visited
    else
        let neighbors = getNeighbors (x, y) board
        let newVisited = Set.add (x, y) visited
        let rec exploreNeighbors = function
            | [] -> newVisited
            | (nx, ny) :: rest ->
                if board.[nx, ny] = board.[x, y] then
                    exploreNeighbors (rest @ (getNeighbors (nx, ny) board |> List.except visited))
                else
                    exploreNeighbors rest
        exploreNeighbors neighbors

let getTerritory (x, y) (board: Board) =
    if board.[x, y] <> Empty then
        Set.empty
    else
        explore (x, y) board Set.empty

let countTerritory (board: Board) =
    let width = Array2D.length1 board
    let height = Array2D.length2 board
    let mutable territories = Map.empty
    for x in 0 .. width - 1 do
        for y in 0 .. height - 1 do
            if board.[x, y] = Empty then
                let territory = getTerritory (x, y) board
                let player = 
                    territory 
                    |> Seq.map (fun (tx, ty) -> board.[tx, ty]) 
                    |> Seq.filter (fun p -> p <> Empty) 
                    |> Seq.distinct 
                    |> Seq.tryHead
                match player with
                | Some p -> territories <- territories.Add(p, territory)
                | None -> ()
    territories

// Example usage:
// let board = array2D [['O'; 'I'; 'O'; 'I']; ['O'; ' '; ' '; 'O']; ['O'; ' '; 'O'; 'I']; ['I'; 'O'; 'I'; ' ']]
// let result = countTerritory board
// printfn "%A" result