module Connect

let rec findPath board player visited (x, y) (targetX, targetY) =
    if x = targetX && y = targetY then
        true
    else if x < 0 || y < 0 || x >= Array.length board || y >= Array.length board.[0] || board.[x].[y] <> player || Set.contains (x, y) visited then
        false
    else
        let newVisited = Set.add (x, y) visited
        [ (x + 1, y); (x - 1, y + 1); (x, y + 1); (x - 1, y); (x, y - 1); (x + 1, y - 1) ]
        |> List.exists (findPath board player newVisited)

let hasWon board player startX startY targetX targetY =
    [ startX .. targetX ]
    |> List.exists (fun x -> findPath board player Set.empty (x, startY) (targetX, targetY))

let computeResult board =
    let height = Array.length board
    let width = if height > 0 then Array.length board.[0] else 0
    if height = 0 || width = 0 then
        None
    else
        let oWon = hasWon board 'O' 0 0 (height - 1) 0
        let xWon = hasWon board 'X' 0 0 0 (width - 1)
        match oWon, xWon with
        | true, _ -> Some 'O'
        | _, true -> Some 'X'
        | _ -> None