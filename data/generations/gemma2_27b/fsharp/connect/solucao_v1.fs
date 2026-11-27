module Connect

let rec findPath board start endPos =
    let rec neighbors pos =
        match pos with
        | (x, y) when x < 0 || y < 0 || x >= List.length board || y >= List.length board.[0] -> []
        | _ ->
            let validNeighbor (dx, dy) =
                let nx, ny = pos |> (fun (x, y) -> (x + dx, y + dy))
                board.[nx].[ny] <> '.' && board.[nx].[ny] = board.[fst start].[snd start]
            [
                if validNeighbor (1, 0) then (fst start + 1, snd start)
                if validNeighbor (-1, 0) then (fst start - 1, snd start)
                if validNeighbor (0, 1) then (fst start, snd start + 1)
                if validNeighbor (0, -1) then (fst start, snd start - 1)
            ]
    
    match start with
    | endPos -> true
    | _ ->
        let nextPositions = neighbors start
        List.exists (fun p -> findPath board p endPos) nextPositions

let getWinner board =
    let width = List.length board
    let height = List.length board.[0]
    
    let playerOStart = (0, 0)
    let playerOEnd = (width - 1, height - 1)
    
    let playerXStart = (0, height - 1)
    let playerXEnd = (width - 1, 0)

    if findPath board playerOStart playerOEnd then Some 'O'
    elif findPath board playerXStart playerXEnd then Some 'X'
    else None