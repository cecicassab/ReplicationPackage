module Connect

type Player = O | X
type Board = Player option [,]

let winner (board: Board): Player option =
    let width = board.GetLength 0
    let height = board.GetLength 1
    let inline inBounds x y = x >= 0 && x < width && y >= 0 && y < height
    let rec checkConnection x y dir dx dy =
        if inBounds x y && board.[x, y] = Some O then
            let x' = x + dx
            let y' = y + dy
            if inBounds x' y' && board.[x', y'] = Some O then
                checkConnection x' y' dir dx dy
            else
                Some O
        elif inBounds x y && board.[x, y] = Some X then
            let x' = x - dx
            let y' = y - dy
            if inBounds x' y' && board.[x', y'] = Some X then
                checkConnection x' y' dir dx dy
            else
                Some X
        else
            None
    let rec checkWin x y dir dx dy =
        if inBounds x y && board.[x, y] = Some O then
            let x' = x + dx
            let y' = y + dy
            if inBounds x' y' && board.[x', y'] = Some O then
                checkWin x' y' dir dx dy
            else
                checkConnection x y dir dx dy
        elif inBounds x y && board.[x, y] = Some X then
            let x' = x - dx
            let y' = y - dy
            if inBounds x' y' && board.[x', y'] = Some X then
                checkWin x' y' dir dx dy
            else
                checkConnection x y dir dx dy
        else
            None
    let rec checkRows x y dir =
        if y < height then
            match checkWin x y dir 0 1 with
            | Some player -> Some player
            | None -> checkRows x (y + 1) dir
        else
            None
    let rec checkCols x y dir =
        if x < width then
            match checkWin x y dir 1 0 with
            | Some player -> Some player
            | None -> checkCols (x + 1) y dir
        else
            None
    match checkRows 0 0 1 with
    | Some player -> Some player
    | None -> checkCols 0 0 1