module Connect

type Player = O | X
type Field = Empty | Occupied of Player
type Board = Field [,]

let winner (board: Board): Player option =
    let height = board.GetLength 0
    let width = board.GetLength 1

    let rec checkConnection (player: Player) (x: int) (y: int) (dx: int) (dy: int): bool =
        if x < 0 || x >= width || y < 0 || y >= height || board.[y, x] <> Occupied player then
            false
        elif x = width - 1 && y = height - 1 then
            true
        else
            checkConnection player (x + dx) (y + dy) dx dy

    let rec checkWinner (player: Player) (x: int) (y: int): bool =
        if x < 0 || x >= width || y < 0 || y >= height || board.[y, x] <> Occupied player then
            false
        elif checkConnection player x y 1 0 || checkConnection player x y 0 1 then
            true
        else
            checkWinner player (x + 1) y || checkWinner player x (y + 1)

    if checkWinner O 0 0 then
        Some O
    elif checkWinner X 0 0 then
        Some X
    else
        None