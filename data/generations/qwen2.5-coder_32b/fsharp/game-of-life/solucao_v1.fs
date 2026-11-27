module GameOfLife

let tick (input: int[,]) =
    let rows = Array2D.length1 input
    let cols = Array2D.length2 input

    let countLiveNeighbors (x: int) (y: int) =
        [ (-1, -1); (-1, 0); (-1, 1); (0, -1); (0, 1); (1, -1); (1, 0); (1, 1) ]
        |> List.sumBy (fun (dx, dy) ->
            let nx, ny = x + dx, y + dy
            if nx >= 0 && nx < rows && ny >= 0 && ny < cols then input.[nx, ny] else 0)

    Array2D.mapi (fun x y cell ->
        let liveNeighbors = countLiveNeighbors x y
        match cell with
        | 1 when liveNeighbors = 2 || liveNeighbors = 3 -> 1
        | 0 when liveNeighbors = 3 -> 1
        | _ -> 0) input