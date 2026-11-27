let tick (input: int[,]) =
    let rows = input.GetLength(0)
    let cols = input.GetLength(1)
    let mutable output = Array2D.create rows cols 0

    for i in 0 .. rows - 1 do
        for j in 0 .. cols - 1 do
            let liveNeighbors =
                [| -1; 0; 1 |]
                |> Array.map (fun dx ->
                    [| -1; 0; 1 |]
                    |> Array.map (fun dy ->
                        let x = (i + dx + rows) % rows
                        let y = (j + dy + cols) % cols
                        input.[x, y]
                    )
                    |> Array.sum
                )
                |> Array.sum

            let isAlive = input.[i, j] = 1

            output.[i, j] <-
                if isAlive && (liveNeighbors = 2 || liveNeighbors = 3) then 1
                elif !isAlive && liveNeighbors = 3 then 1
                else 0

    output