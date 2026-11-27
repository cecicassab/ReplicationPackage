module Connect

let rec findPath board start endPoint visited =
    if start = endPoint then true
    elif List.contains start visited then false
    else
        let neighbors =
            match start with
            | (x, y) when x > 0 && board.[x - 1, y] = board.[start] -> [(x - 1, y)]
            | (x, y) when x < board.GetLength(0) - 1 && board.[x + 1, y] = board.[start] -> [(x + 1, y)]
            | (x, y) when y > 0 && board.[x, y - 1] = board.[start] -> [(x, y - 1)]
            | (x, y) when y < board.GetLength(1) - 1 && board.[x, y + 1] = board.[start] -> [(x, y + 1)]
            | _ -> []
        List.any (fun n -> findPath board n endPoint (start :: visited)) neighbors

let getWinner board =
    let height = board.GetLength(0)
    let width = board.GetLength(1)
    let playerOStart = (0, width / 2)
    let playerOEnd = (height - 1, width / 2)
    let playerXStart = (height / 2, 0)
    let playerXEnd = (height / 2, width - 1)

    if findPath board playerOStart playerOEnd [] then "O"
    elif findPath board playerXStart playerXEnd [] then "X"
    else "None"