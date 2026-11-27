module GameOfLife

let tick (input: int[,]) =
    let rows = input.GetLength(0)
    let cols = input.GetLength(1)
    let nextGrid = Array2D.create rows cols 0

    let countLiveNeighbors i j =
        let mutable count = 0
        for di in [-1; 0; 1] do
            for dj in [-1; 0; 1] do
                if di = 0 && dj = 0 then
                    continue
                let ni = i + di
                let nj = j + dj
                if ni >= 0 && ni < rows && nj >= 0 && nj < cols then
                    count += input.[ni, nj]
        count

    let determineNextState current count =
        if current = 1 then
            if count = 2 || count = 3 then 1 else 0
        else
            if count = 3 then 1 else 0

    for i in 0 .. rows - 1 do
        for j in 0 .. cols - 1 do
            let count = countLiveNeighbors i j
            let current = input.[i, j]
            let next = determineNextState current count
            nextGrid.[i, j] <- next

    nextGrid