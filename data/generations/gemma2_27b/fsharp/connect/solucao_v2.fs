module Connect

let rec findPath board start endPos =
    match start with
    | (x, y) when x = endPos.Item1 -> Some [start]
    | (x, y) ->
        let neighbors =
            [(x + 1, y); (x - 1, y); (x, y + 1); (x, y - 1)]
            |> List.filter (fun (nx, ny) -> nx >= 0 && nx < List.length board && ny >= 0 && ny < List.length board.[0] && board.[nx].[ny] <> '.')
        
        let rec explore path =
            match path with
            | [] -> None
            | last :: _ ->
                if last = endPos then Some path
                else
                    neighbors
                    |> List.map (fun n -> explore (n :: path))
                    |> List.choose id
                    
        explore [start]

let findWinner board =
    let width = List.length board
    let height = List.length board.[0]
    
    let playerOStartPositions = [(0, i) for i in 0 .. height - 1]
    let playerXStartPositions = [(i, 0) for i in 0 .. width - 1]

    let playerOWin =
        playerOStartPositions
        |> List.tryFind (fun start -> findPath board start (width - 1, height - 1) <> None)
    
    let playerXWin =
        playerXStartPositions
        |> List.tryFind (fun start -> findPath board start (width - 1, height - 1) <> None)

    match playerOWin, playerXWin with
    | Some _, None -> "O"
    | None, Some _ -> "X"
    | _ -> "None"