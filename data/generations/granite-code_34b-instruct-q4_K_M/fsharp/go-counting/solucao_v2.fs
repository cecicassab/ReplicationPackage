module GoCounting

let count (board: char [,]) (x: int) (y: int): int =
    let rows = board.GetLength 0
    let cols = board.GetLength 1
    let mutable count = 0
    let mutable visited = Array2D.create rows cols false
    let rec dfs (x: int) (y: int) (color: char) =
        if x < 0 || x >= rows || y < 0 || y >= cols || visited.[x, y] || board.[x, y] <> color then
            ()
        else
            visited.[x, y] <- true
            count <- count + 1
            dfs (x - 1) y color
            dfs (x + 1) y color
            dfs x (y - 1) color
            dfs x (y + 1) color
    dfs x y board.[x, y]
    count