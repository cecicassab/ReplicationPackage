module QueenAttack

let create (position: int * int) = position

let canAttack (queen1: int * int) (queen2: int * int) =
    let (c1, r1) = queen1
    let (c2, r2) = queen2
    (r1 = r2) || (c1 = c2) || (abs(c1 - c2) = abs(r1 - r2))