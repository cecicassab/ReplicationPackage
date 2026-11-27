module Connect

let rec findPath board start endPoint visited =
    match start with
    | (x, y) when x < 0 || y < 0 || x >= List.length board || y >= List.length board.[0] -> None
    | (x, y) when board.[x].[y] = '.' || visited.[x].[y] -> None
    | (x, y) when (x, y) = endPoint -> Some [endPoint]
    | _ ->
        visited.[start.Item1].[start.Item2] <- true
        let neighbors = [(start.Item1 + 1, start.Item2); (start.Item1 - 1, start.Item2); (start.Item1, start.Item2 + 1); (start.Item1, start.Item2 - 1)]
        let rec explore neighbors =
            match neighbors with
            | [] -> None
            | neighbor :: rest ->
                match findPath board neighbor endPoint visited with
                | Some path -> Some (start :: path)
                | None -> explore rest
        explore neighbors

let findWinner board =
    let height = List.length board
    let width = List.length board.[0]
    let visited = Array.init height (fun _ -> Array.init width (fun _ -> false))
    let playerOStart = (0, width / 2)
    let playerOEnd = (height - 1, width / 2)
    let playerXStart = (height / 2, 0)
    let playerXEnd = (height / 2, width - 1)

    match findPath board playerOStart playerOEnd visited with
    | Some _ -> "O"
    | None ->
        match findPath board playerXStart playerXEnd visited with
        | Some _ -> "X"
        | None -> "None"