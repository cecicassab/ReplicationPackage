module Connect

type Player = O | X

type Board = Player option array array

let isWinner (board: Board) (player: Player) : bool =
    let rows = Array.length board
    let cols = Array.length board.[0]

    let rec checkRow row col =
        if row < 0 || row >= rows || col < 0 || col >= cols then
            false
        elif board.[row].[col] <> Some player then
            false
        elif row = 0 && player = O || row = rows - 1 && player = O then
            true
        else
            board.[row].[col] <- None
            checkRow (row - 1) col || checkRow (row + 1) col || checkRow row (col - 1) || checkRow row (col + 1)

    let rec checkCol row col =
        if row < 0 || row >= rows || col < 0 || col >= cols then
            false
        elif board.[row].[col] <> Some player then
            false
        elif col = 0 && player = X || col = cols - 1 && player = X then
            true
        else
            board.[row].[col] <- None
            checkCol row (col - 1) || checkCol row (col + 1) || checkCol (row - 1) col || checkCol (row + 1) col

    for i in 0 .. rows - 1 do
        if checkRow i 0 then
            return true

    for i in 0 .. cols - 1 do
        if checkCol 0 i then
            return true

    false