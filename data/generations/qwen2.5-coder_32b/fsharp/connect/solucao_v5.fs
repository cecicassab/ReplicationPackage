module Connect

let rec findPath board player startPoints visited =
    match startPoints with
    | [] -> false
    | (x, y)::xs ->
        if x < 0 || x >= Array.length board || y < 0 || y >= Array.length board.[0] || board.[x].[y] <> player || Set.contains (x, y) visited then
            findPath board player xs visited
        else if (player = 'O' && y = Array.length board.[0] - 1) || (player = 'X' && x = Array.length board - 1) then
            true
        else
            let newVisited = Set.add (x, y) visited
            let neighbors = [(x-1, y); (x, y-1); (x, y+1); (x+1, y); (x+1, y-1); (x-1, y+1)]
            findPath board player (List.filter (fun (nx, ny) -> not (Set.contains (nx, ny) newVisited)) neighbors) newVisited

let getStartPoints board player =
    [0 .. Array.length board - 1]
    |> List.collect (fun x ->
        [0 .. Array.length board.[0] - 1]
        |> List.filter (fun y -> board.[x].[y] = player && ((player = 'O' && x = 0) || (player = 'X' && y = 0)))
        |> List.map (fun y -> (x, y)))

let winner board =
    let oStartPoints = getStartPoints board 'O'
    let xStartPoints = getStartPoints board 'X'
    if findPath board 'O' oStartPoints Set.empty then
        Some 'O'
    elif findPath board 'X' xStartPoints Set.empty then
        Some 'X'
    else
        None