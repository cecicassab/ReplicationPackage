module GameOfLife

let tick (input: int[,]) =
    let rows = input.GetLength(0)
    let cols = input.GetLength(1)

    let getNeighbors (r, c) =
        seq {
            for dr in -1 .. 1 do
                for dc in -1 .. 1 do
                    if (dr, dc) <> (0, 0) && r + dr >= 0 && r + dr < rows && c + dc >= 0 && c + dc < cols then
                        yield (r + dr, c + dc)

    let countLiveNeighbors (r, c) =
        getNeighbors (r, c) |> Seq.filter (fun (nr, nc) -> input.[nr, nc] = 1) |> Seq.length

    let nextCell (r, c) =
        let liveNeighbors = countLiveNeighbors (r, c)
        if input.[r, c] = 1 then
            if liveNeighbors = 2 || liveNeighbors = 3 then 1 else 0
        else
            if liveNeighbors = 3 then 1 else 0

    let nextGeneration =
        Array2D.init rows cols (fun r c -> nextCell (r, c))

    nextGeneration