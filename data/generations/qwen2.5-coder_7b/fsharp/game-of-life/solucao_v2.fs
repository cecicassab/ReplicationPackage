module GameOfLife

let tick (input: int[,]) =
    let rows = input.GetLength(0)
    let cols = input.GetLength(1)

    let getNeighborCount (r, c) =
        seq {
            for dr in -1 .. 1 do
                for dc in -1 .. 1 do
                    if dr <> 0 || dc <> 0 then
                        let nr = r + dr
                        let nc = c + dc
                        if nr >= 0 && nr < rows && nc >= 0 && nc < cols then
                            yield input.[nr, nc]
        } |> Seq.sum

    let nextCell (r, c) =
        let liveNeighbors = getNeighborCount (r, c)
        if input.[r, c] = 1 then
            if liveNeighbors = 2 || liveNeighbors = 3 then 1 else 0
        else
            if liveNeighbors = 3 then 1 else 0

    let nextGeneration =
        Array2D.init rows cols (fun r c -> nextCell (r, c))

    nextGeneration