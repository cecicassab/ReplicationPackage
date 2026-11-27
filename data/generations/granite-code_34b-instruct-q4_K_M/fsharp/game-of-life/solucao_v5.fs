module GameOfLife

let countAliveNeighbours (x:int) (y:int) (input:int[,]) =
    let height = input.GetLength 0
    let width = input.GetLength 1
    let mutable count = 0
    for i in max 0 (x-1) .. min (x+1) (width-1) do
        for j in max 0 (y-1) .. min (y+1) (height-1) do
            if i = x && j = y then
                ()
            else
                count <- count + input.[j, i]
    count

let tick (input: int[,]) =
    let height = input.GetLength 0
    let width = input.GetLength 1
    let output = Array2D.zeroCreate height width
    for i in 0 .. width-1 do
        for j in 0 .. height-1 do
            let alive = input.[j, i]
            let neighbours = countAliveNeighbours i j input
            if alive = 1 then
                if neighbours < 2 || neighbours > 3 then
                    output.[j, i] <- 0
                else
                    output.[j, i] <- 1
            else
                if neighbours = 3 then
                    output.[j, i] <- 1
                else
                    output.[j, i] <- 0
    output