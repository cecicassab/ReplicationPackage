module GameOfLife

let tick (input: int[,]) =
    let rows = input.GetLength(0)
    let cols = input.GetLength(1)

    let countLiveNeighbors (x: int) (y: int) =
        [ for i in -1 .. 1 do
            for j in -1 .. 1 do
                if i <> 0 || j <> 0 then
                    let nx = (x + i + rows) % rows
                    let ny = (y + j + cols) % cols
                    input.[nx, ny] ]
        |> List.sum

    Array2D.init rows cols (fun x y ->
        let liveNeighbors = countLiveNeighbors x y
        match input.[x, y] with
        | 1 when liveNeighbors = 2 || liveNeighbors = 3 -> 1
        | 0 when liveNeighbors = 3 -> 1
        | _ -> 0)