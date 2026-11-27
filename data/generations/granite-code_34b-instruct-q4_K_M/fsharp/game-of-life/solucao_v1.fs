module GameOfLife

let countAliveNeighbours (x: int) (y: int) (input: int[,]) =
    let height = input.GetLength 0
    let width = input.GetLength 1
    let mutable count = 0
    for i in -1 .. 1 do
        for j in -1 .. 1 do
            if i = 0 && j = 0 then ()
            else
                let newX = x + i
                let newY = y + j
                if newX >= 0 && newX < height && newY >= 0 && newY < width then
                    if input.[newX, newY] = 1 then count <- count + 1
    count

let tick (input: int[,]) =
    let height = input.GetLength 0
    let width = input.GetLength 1
    let output = Array2D.zeroCreate height width
    for x in 0 .. height - 1 do
        for y in 0 .. width - 1 do
            let aliveNeighbours = countAliveNeighbours x y input
            if input.[x, y] = 1 then
                if aliveNeighbours < 2 || aliveNeighbours > 3 then output.[x, y] <- 0
                else output.[x, y] <- 1
            else
                if aliveNeighbours = 3 then output.[x, y] <- 1
                else output.[x, y] <- 0
    output