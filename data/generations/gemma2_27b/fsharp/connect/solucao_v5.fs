module Connect =

    let rec findPath board start endPoint visited =
        if start = endPoint then Some []
        elif List.contains start visited then None
        else
            let neighbors =
                match start with
                | (x, y) when x > 0 && board.[x - 1, y] = board.[start] -> [(x - 1, y)]
                | (x, y) when x < board.GetLength(0) - 1 && board.[x + 1, y] = board.[start] -> [(x + 1, y)]
                | (x, y) when y > 0 && board.[x, y - 1] = board.[start] -> [(x, y - 1)]
                | (x, y) when y < board.GetLength(1) - 1 && board.[x, y + 1] = board.[start] -> [(x, y + 1)]
                | _ -> []
            let rec explore path =
                match path with
                | None -> None
                | Some p ->
                    let newVisited = start :: visited
                    List.fold (fun acc neighbor ->
                        match findPath board neighbor endPoint newVisited with
                        | Some p' -> Some (neighbor :: p')
                        | None -> acc) None neighbors
            explore (Some [start])

    let getWinner board =
        let height = board.GetLength(0)
        let width = board.GetLength(1)
        let playerOStart = (0, width / 2)
        let playerOEnd = (height - 1, width / 2)
        let playerXStart = (height / 2, 0)
        let playerXEnd = (height / 2, width - 1)

        match findPath board playerOStart playerOEnd [] with
        | Some _ -> "O"
        | None ->
            match findPath board playerXStart playerXEnd [] with
            | Some _ -> "X"
            | None -> "None"