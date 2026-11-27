module GoCounting

type Player = Black | White | None

type Point = int * int

type Board = Player option [,]

let getOwner (board: Board) (point: Point) : Player option =
    let rec traverse visited points =
        match points with
        | [] -> None
        | (x, y) :: xs ->
            if x < 0 || y < 0 || x >= Array2D.length1 board || y >= Array2D.length2 board then
                traverse visited xs
            elif Set.contains (x, y) visited then
                traverse visited xs
            else
                match board.[x, y] with
                | Some player -> Some player
                | None ->
                    let newVisited = Set.add (x, y) visited
                    let neighbors = [(x + 1, y); (x - 1, y); (x, y + 1); (x, y - 1)]
                    match traverse newVisited neighbors with
                    | Some _ as result -> result
                    | None -> traverse newVisited xs
    traverse Set.empty [point]

let territory (board: Board) (point: Point) : Player option =
    if board.[fst point, snd point] = None then
        getOwner board point
    else
        None