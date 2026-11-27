module GameOfLife

let tick (input: int[,]) =
    let rows = Array2D.length1 input
    let cols = Array2D.length2 input

    let countLiveNeighbors (x: int) (y: int) =
        [ for i in -1 .. 1 do
            for j in -1 .. 1 do
                if i <> 0 || j <> 0 then
                    let nx = (x + i + rows) % rows
                    let ny = (y + j + cols) % cols
                    input.[nx, ny] ]
        |> List.sum

    Array2D.mapi (fun x y cell ->
        let liveNeighbors = countLiveNeighbors x y
        match cell, liveNeighbors with
        | 1, 2 | 1, 3 -> 1
        | 0, 3 -> 1
        | _ -> 0) input