module GameOfLife

let countLiveNeighbors (x:int) (y:int) (input:int[,]) =
    let height = input.GetLength(0)
    let width = input.GetLength(1)
    let mutable count = 0
    for i in -1..1 do
        for j in -1..1 do
            if i = 0 && j = 0 then
                ()
            else
                let newX = (x + i + width) % width
                let newY = (y + j + height) % height
                if input.[newY, newX] = 1 then
                    count <- count + 1
    count

let tick (input:int[,]) =
    let height = input.GetLength(0)
    let width = input.GetLength(1)
    let output = Array2D.create height width 0
    for x in 0..width-1 do
        for y in 0..height-1 do
            let neighbors = countLiveNeighbors x y input
            if input.[y, x] = 1 && (neighbors = 2 || neighbors = 3) then
                output.[y, x] <- 1
            elif input.[y, x] = 0 && neighbors = 3 then
                output.[y, x] <- 1
    output