module GameOfLife

let tick (input: int[,]) =
    let rows = input.GetLength(0)
    let cols = input.GetLength(1)
    let neighbors (row: int) (col: int) =
        let rec countNeighbors r c acc =
            if r < 0 || r >= rows || c < 0 || c >= cols then acc
            else
                let neighborValue = input.[r, c]
                countNeighbors (r + 1) c (acc + neighborValue)
        countNeighbors (row - 1) (col - 1) 0
        |> (+) (countNeighbors (row - 1) col 0)
        |> (+) (countNeighbors (row - 1) (col + 1) 0)
        |> (+) (countNeighbors row (col - 1) 0)
        |> (+) (countNeighbors row (col + 1) 0)
        |> (+) (countNeighbors (row + 1) (col - 1) 0)
        |> (+) (countNeighbors (row + 1) col 0)
        |> (+) (countNeighbors (row + 1) (col + 1) 0)
    let output = Array2D.create rows cols 0
    for row in 0 .. rows - 1 do
        for col in 0 .. cols - 1 do
            let liveNeighbors = neighbors row col
            if input.[row, col] = 1 then
                if liveNeighbors = 2 || liveNeighbors = 3 then
                    output.[row, col] <- 1
            else
                if liveNeighbors = 3 then
                    output.[row, col] <- 1
    output