module GameOfLife

let tick (input: int[,]) =
    let rows = input.GetLength(0)
    let cols = input.GetLength(1)
    let next = Array2D.create rows cols 0
    for i in 0 .. rows - 1 do
        for j in 0 .. cols - 1 do
            let mutable liveNeighbors = 0
            for di in [-1; 0; 1] do
                for dj in [-1; 0; 1] do
                    if di = 0 && dj = 0 then
                        continue
                    let ni = i + di
                    let nj = j + dj
                    if ni >= 0 && ni < rows && nj >= 0 && nj < cols then
                        if input.[ni, nj] = 1 then
                            liveNeighbors <- liveNeighbors + 1
            let current = input.[i,j]
            let nextCell =
                if current = 1 then
                    if liveNeighbors = 2 || liveNeighbors = 3 then 1 else 0
                else
                    if liveNeighbors = 3 then 1 else 0
            next.[i,j] <- nextCell
    next