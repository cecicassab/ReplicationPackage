module GameOfLife

let tick (input: int[,]) =
    let rows = input.GetLength(0)
    let cols = input.GetLength(1)

    let countLiveNeighbors (x, y) =
        let mutable count = 0
        for i in -1 .. 1 do
            for j in -1 .. 1 do
                if i <> 0 || j <> 0 then
                    let nx, ny = x + i, y + j
                    if nx >= 0 && nx < rows && ny >= 0 && ny < cols then
                        count <- count + input.[nx, ny]
        count

    let nextCell (x, y) =
        let liveNeighbors = countLiveNeighbors (x, y)
        match input.[x, y], liveNeighbors with
        | 1, (2 | 3) -> 1
        | 0, 3 -> 1
        | _ -> 0

    let result = Array2D.create rows cols 0
    for i in 0 .. rows - 1 do
        for j in 0 .. cols - 1 do
            result.[i, j] <- nextCell (i, j)
    result