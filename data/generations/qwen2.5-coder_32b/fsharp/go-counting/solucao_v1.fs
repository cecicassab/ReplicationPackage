module GoCounting

type Player = Black | White | None

type Point = int * int

type Board = Player option [,]

let getOwner (board: Board) (point: Point) : Player option =
    let (x, y) = point
    if x < 0 || y < 0 || x >= Array2D.length1 board || y >= Array2D.length2 board then
        None
    else
        board.[x, y]

let rec findTerritory (board: Board) (point: Point) (visited: Set<Point>) (owner: Player option) : Set<Point> =
    if Set.contains point visited then
        Set.empty
    else
        match getOwner board point with
        | Some p when p <> owner -> Set.empty
        | Some _ -> Set.empty
        | None ->
            let newVisited = Set.add point visited
            let (x, y) = point
            let neighbors = [(x - 1, y); (x + 1, y); (x, y - 1); (x, y + 1)]
            let territories = List.map (findTerritory board newVisited owner) neighbors
            Set.unionMany (point :: territories) |> Set.ofList

let territory (board: Board) (point: Point) : Player option * Set<Point> =
    match getOwner board point with
    | Some _ -> (None, Set.empty)
    | None ->
        let blackTerritory = findTerritory board point Set.empty (Some Black)
        let whiteTerritory = findTerritory board point Set.empty (Some White)
        if Set.count blackTerritory > 0 then (Some Black, blackTerritory)
        elif Set.count whiteTerritory > 0 then (Some White, whiteTerritory)
        else (None, Set.empty)