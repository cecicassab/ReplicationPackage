module Connect

let rec findPath board player startPoints visited =
    match startPoints with
    | [] -> false
    | (x, y)::xs ->
        if x < 0 || y < 0 || x >= Array.length board || y >= Array.length board.[0] || board.[x].[y] <> player || Set.contains (x, y) visited then
            findPath board player xs visited
        else if (player = 'O' && y = Array.length board.[0] - 1) || (player = 'X' && x = Array.length board - 1) then
            true
        else
            let newVisited = Set.add (x, y) visited
            let neighbors = [(x-1, y); (x-1, y+1); (x, y-1); (x, y+1); (x+1, y-1); (x+1, y)]
            findPath board player (List.filter (fun (nx, ny) -> not (Set.contains (nx, ny) visited)) neighbors) newVisited

let hasWon board player =
    let startPoints =
        if player = 'O' then
            [for y in 0 .. Array.length board.[0] - 1 do if board.[0].[y] = player then yield (0, y)]
        else
            [for x in 0 .. Array.length board - 1 do if board.[x].[0] = player then yield (x, 0)]
    findPath board player startPoints Set.empty

let computeResult board =
    if hasWon board 'O' then
        Some 'O'
    elif hasWon board 'X' then
        Some 'X'
    else
        None