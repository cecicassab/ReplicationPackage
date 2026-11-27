module GameOfLife

let countAliveNeighbours (input: int[,]) row col =
    let height = input.GetLength(0)
    let width = input.GetLength(1)
    let mutable count = 0
    for r = row-1 to row+1 do
        for c = col-1 to col+1 do
            if r >= 0 && r < height && c >= 0 && c < width && (r,c) <> (row,col) then
                count <- count + input.[r,c]
    count

let tick (input: int[,]) =
    let height = input.GetLength(0)
    let width = input.GetLength(1)
    let output = Array2D.zeroCreate height width
    for r = 0 to height-1 do
        for c = 0 to width-1 do
            let alive = input.[r,c]
            let neighbours = countAliveNeighbours input r c
            if alive = 1 && (neighbours = 2 || neighbours = 3) then
                output.[r,c] <- 1
            elif alive = 0 && neighbours = 3 then
                output.[r,c] <- 1
            else
                output.[r,c] <- 0
    output