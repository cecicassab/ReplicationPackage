let tick (input: int[,]) =
    let rows = input.GetLength(0)
    let cols = input.GetLength(1)
    let neighbors (row: int) (col: int) =
        let mutable count = 0
        for i in row - 1 to row + 1 do
            for j in col - 1 to col + 1 do
                if (i <> row || j <> col) && i >= 0 && i < rows && j >= 0 && j < cols then
                    count <- count + input.[i, j]
        count
    let result = Array2D.create rows cols 0
    for row in 0 .. rows - 1 do
        for col in 0 .. cols - 1 do
            let liveNeighbors = neighbors row col
            if input.[row, col] = 1 then
                if liveNeighbors = 2 || liveNeighbors = 3 then
                    result.[row, col] <- 1
            else
                if liveNeighbors = 3 then
                    result.[row, col] <- 1
    result