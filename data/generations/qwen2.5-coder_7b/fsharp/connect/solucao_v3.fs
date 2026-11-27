module Connect

let rec checkConnection board player row col visited =
    if row < 0 || row >= List.length board || col < 0 || col >= List.length (List.head board) then
        false
    elif board.[row].[col] <> player then
        false
    elif List.contains (row, col) visited then
        false
    else
        let newVisited = (row, col) :: visited
        let up = checkConnection board player (row - 1) col newVisited
        let down = checkConnection board player (row + 1) col newVisited
        let left = checkConnection board player row (col - 1) newVisited
        let right = checkConnection board player row (col + 1) newVisited
        let upRight = checkConnection board player (row - 1) (col + 1) newVisited
        let downLeft = checkConnection board player (row + 1) (col - 1) newVisited
        up || down || left || right || upRight || downLeft

let checkWinner board player =
    if player = 'O' then
        for col in 0 .. List.length (List.head board) - 1 do
            if checkConnection board player 0 col [] then
                Some player
    elif player = 'X' then
        for row in 0 .. List.length board - 1 do
            if checkConnection board player row 0 [] then
                Some player
    None

let determineWinner board =
    match checkWinner board 'O' with
    | Some 'O' -> Some 'O'
    | _ ->
        match checkWinner board 'X' with
        | Some 'X' -> Some 'X'
        | _ -> None