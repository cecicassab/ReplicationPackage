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

let rec findTerritory (board: Board) (visited: Set<Point>) (points: Set<Point>) : Set<Point> =
    if Set.isEmpty points then
        visited
    else
        let (x, y) = Set.minElement points
        let neighbors = [(x - 1, y); (x + 1, y); (x, y - 1); (x, y + 1)]
        let newPoints =
            neighbors
            |> List.filter (fun p -> not (Set.contains p visited) && getOwner board p = Some None)
            |> Set.ofList
        findTerritory board (Set.add (x, y) visited) (Set.union (Set.remove (x, y) points) newPoints)

let territoryOwner (board: Board) (point: Point) : Player option =
    let territory = findTerritory board Set.empty (Set.singleton point)
    let neighbors = territory |> Set.map (fun (x, y) -> [(x - 1, y); (x + 1, y); (x, y - 1); (x, y + 1)]) |> Set.unionMany
    let owners = neighbors |> Set.choose (getOwner board)
    if Set.isEmpty owners then
        None
    elif Set.forall ((=) (Set.minElement owners)) owners then
        Set.minElement owners
    else
        None