module GameOfLife

let tick (input: int[,]) =
    let rows = input.GetLength(0)
    let cols = input.GetLength(1)
    let mutable output = Array2D.create rows cols 0

    for i in 0 .. rows - 1 do
        for j in 0 .. cols - 1 do
            let neighbors =
                [|
                    if i > 0 && j > 0 then input.[i - 1, j - 1] else 0
                    if i > 0 then input.[i - 1, j] else 0
                    if i > 0 && j < cols - 1 then input.[i - 1, j + 1] else 0
                    if j > 0 then input.[i, j - 1] else 0
                    if j < cols - 1 then input.[i, j + 1] else 0
                    if i < rows - 1 && j > 0 then input.[i + 1, j - 1] else 0
                    if i < rows - 1 then input.[i + 1, j] else 0
                    if i < rows - 1 && j < cols - 1 then input.[i + 1, j + 1] else 0
                |]
                |> Array.sum

            if input.[i, j] = 1 && (neighbors = 2 || neighbors = 3) then
                output.[i, j] <- 1
            elif input.[i, j] = 0 && neighbors = 3 then
                output.[i, j] <- 1

    output