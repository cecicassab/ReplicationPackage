module GameOfLife

let tick (input: int[,]) =
    let rows = input.GetLength(0)
    let cols = input.GetLength(1)
    
    let countLiveNeighbors i j =
        let deltas = [ (-1, -1); (-1, 0); (-1, 1); (0, -1); (0, 1); (1, -1); (1, 0); (1, 1) ]
        deltas
        |> List.sumBy (fun (di, dj) ->
            let ni = i + di
            let nj = j + dj
            if ni >= 0 && ni < rows && nj >= 0 && nj < cols then
                input.[ni, nj]
            else
                0
        )
    
    let getNextState current count =
        if current = 1 then
            if count = 2 || count = 3 then 1 else 0
        else
            if count = 3 then 1 else 0
    
    let next = Array2D.create rows cols 0
    for i in 0..rows-1 do
        for j in 0..cols-1 do
            let current = input.[i,j]
            let count = countLiveNeighbors i j
            let nextValue = getNextState current count
            next.[i,j] <- nextValue
    next