module GoCounting = 

    type Board = int[,]

    let rec isTerritory (board: Board) (x: int) (y: int) (player: int) =
        if x < 0 || y < 0 || x >= board.GetLength(0) || y >= board.GetLength(1) then
            false
        elif board.[x, y] <> 0 then
            board.[x, y] = player
            true
        else
            let up = isTerritory board (x - 1) y player
            let down = isTerritory board (x + 1) y player
            let left = isTerritory board x (y - 1) player
            let right = isTerritory board x (y + 1) player
            up || down || left || right

    let countTerritory (board: Board) (player: int) =
        let mutable count = 0
        for x in 0 .. board.GetLength(0) - 1 do
            for y in 0 .. board.GetLength(1) - 1 do
                if board.[x, y] = 0 && isTerritory board x y player then
                    count <- count + 1
        count

    let territoryAt (board: Board) (x: int) (y: int) =
        if board.[x, y] <> 0 then
            board.[x, y]
        else
            let up = if x > 0 then board.[x - 1, y] else 0
            let down = if x < board.GetLength(0) - 1 then board.[x + 1, y] else 0
            let left = if y > 0 then board.[x, y - 1] else 0
            let right = if y < board.GetLength(1) - 1 then board.[x, y + 1] else 0
            if up = down && up = left && up = right && up <> 0 then
                up
            else
                0