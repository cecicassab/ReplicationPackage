module QueenAttack

let create (position: int * int) = 
    match position with
    | row, col when row >= 0 && row <= 7 && col >= 0 && col <= 7 -> position
    | _ -> failwith "Invalid position"

let canAttack (queen1: int * int) (queen2: int * int) =
    let row1, col1 = queen1
    let row2, col2 = queen2

    row1 = row2 || col1 = col2 || abs(row1 - row2) = abs(col1 - col2)