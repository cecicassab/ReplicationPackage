module Connect

let rec findPath board player visited (x, y) (targetX, targetY) =
    if x = targetX && y = targetY then
        true
    else
        let directions = [(-1, 0); (-1, 1); (0, -1); (0, 1); (1, -1); (1, 0)]
        let isValid (nx, ny) =
            nx >= 0 && nx < Array.length board &&
            ny >= 0 && ny < Array.length board.[nx] &&
            board.[nx].[ny] = player &&
            not (Set.contains (nx, ny) visited)
        let newVisited = Set.add (x, y) visited
        List.exists (fun (dx, dy) -> findPath board player newVisited (x + dx, y + dy) (targetX, targetY)) directions

let hasWon board player startX startY targetX targetY =
    [startX .. targetX]
    |> List.exists (fun x -> findPath board player Set.empty (x, startY) (targetX, targetY))

let winner board =
    let height = Array.length board
    let width = if height > 0 then Array.length board.[0] else 0
    if height = 0 || width = 0 then None
    else
        let oWon = hasWon board 'O' 0 0 (height - 1) 0
        let xWon = hasWon board 'X' 0 0 0 (width - 1)
        if oWon then Some 'O'
        elif xWon then Some 'X'
        else None