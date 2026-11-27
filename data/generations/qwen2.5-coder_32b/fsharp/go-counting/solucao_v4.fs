module GoCounting

type Player = Black | White | None

type Point = int * int

type Board = Player option [,]

let getOwner (board: Board) (point: Point) : Player option =
    let x, y = point
    board.[x, y]

let isValidPoint (board: Board) (point: Point) : bool =
    let x, y = point
    x >= 0 && x < Array2D.length1 board && y >= 0 && y < Array2D.length2 board

let getNeighbors (point: Point) : Point list =
    let x, y = point
    [(x - 1, y); (x + 1, y); (x, y - 1); (x, y + 1)]

let rec exploreTerritory (board: Board) (visited: Set<Point>) (point: Point) (owner: Player option) : Set<Point> =
    if Set.contains point visited || not (isValidPoint board point) then
        visited
    else
        match getOwner board point with
        | Some p when p <> owner -> visited
        | _ ->
            let newVisited = Set.add point visited
            let neighbors = getNeighbors point
            List.fold (fun acc neighbor -> exploreTerritory board acc neighbor owner) newVisited neighbors

let territory (board: Board) (point: Point) : (Player option * Set<Point>) =
    if not (isValidPoint board point) then
        (None, Set.empty)
    else
        match getOwner board point with
        | Some _ -> (None, Set.empty)
        | None ->
            let owner = getNeighbors point |> List.choose (getOwner board) |> List.distinct
            match owner with
            | [singleOwner] ->
                let territoryPoints = exploreTerritory board Set.empty point (Some singleOwner)
                (Some singleOwner, territoryPoints)
            | _ -> (None, Set.empty)