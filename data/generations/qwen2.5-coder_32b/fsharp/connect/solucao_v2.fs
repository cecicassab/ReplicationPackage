module Connect

let rec findPath board player visited (x, y) (targetX, targetY) =
    if x < 0 || y < 0 || x >= Array.length board || y >= Array.length board.[x] || visited.[x].[y] || board.[x].[y] <> player then
        false
    elif (x, y) = (targetX, targetY) then
        true
    else
        visited.[x].[y] <- true
        [ (x - 1, y); (x + 1, y); (x, y - 1); (x, y + 1); (x - 1, y + 1); (x + 1, y - 1) ]
        |> List.exists (findPath board player visited)

let hasWon board player =
    let height = Array.length board
    let width = if height > 0 then Array.length board.[0] else 0
    let visited = Array2D.create height width false

    let rec checkStart y =
        if y >= height then
            false
        elif board.[y].[0] = player && findPath board player visited (0, y) (width - 1, y) then
            true
        else
            checkStart (y + 1)

    if player = 'O' then
        checkStart 0
    elif player = 'X' then
        let rec checkStart x =
            if x >= width then
                false
            elif board.[0].[x] = player && findPath board player visited (x, 0) (x, height - 1) then
                true
            else
                checkStart (x + 1)
        checkStart 0
    else
        false

let computeResult board =
    if hasWon board 'O' then
        Some 'O'
    elif hasWon board 'X' then
        Some 'X'
    else
        None