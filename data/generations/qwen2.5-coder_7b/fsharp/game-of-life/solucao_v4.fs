module GameOfLife

let tick (input: int[,]) =
    let rows = input.GetLength(0)
    let cols = input.GetLength(1)

    let countLiveNeighbors (r: int) (c: int) =
        seq {
            for dr in -1 .. 1 do
                for dc in -1 .. 1 do
                    if dr <> 0 || dc <> 0 then
                        let nr = r + dr
                        let nc = c + dc
                        if nr >= 0 && nr < rows && nc >= 0 && nc < cols then
                            yield input.[nr, nc]
        } |> Seq.filter ((=) 1) |> Seq.length

    let nextCell (r: int) (c: int) =
        let liveNeighbors = countLiveNeighbors r c
        if input.[r, c] = 1 then
            if liveNeighbors = 2 || liveNeighbors = 3 then 1 else 0
        else
            if liveNeighbors = 3 then 1 else 0

    Array2D.init rows cols (fun r c -> nextCell r c)