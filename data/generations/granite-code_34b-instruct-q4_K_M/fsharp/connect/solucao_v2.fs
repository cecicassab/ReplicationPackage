module Connect

type Player = O | X

type Board =
    {
        Sides: int * int
        Pieces: Player option [,]
    }

let winner (board: Board): Player option =
    let (sideO, sideX) = board.Sides
    let (width, height) = board.Pieces.Length

    let rec checkConnection (x: int) (y: int) (dx: int) (dy: int) (player: Player) (count: int): int =
        if x < 0 || x >= width || y < 0 || y >= height then count
        elif board.Pieces.[x, y] = Some player then checkConnection (x + dx) (y + dy) dx dy player (count + 1)
        else count

    let rec checkWinner (x: int) (y: int) (dx: int) (dy: int) (player: Player): Player option =
        let count = checkConnection x y dx dy player 0
        if count >= sideO then Some player
        else None

    let rec checkAllFields (x: int) (y: int) (dx: int) (dy: int) (player: Player): Player option =
        if x < 0 || x >= width || y < 0 || y >= height then None
        elif board.Pieces.[x, y] = Some player then
            match checkWinner x y dx dy player with
            | Some winner -> Some winner
            | None -> checkAllFields (x + dx) (y + dy) dx dy player
        else checkAllFields (x + dx) (y + dy) dx dy player

    match checkAllFields 0 0 1 0 O with
    | Some winner -> Some winner
    | None -> checkAllFields 0 0 0 1 X