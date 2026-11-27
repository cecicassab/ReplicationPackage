module QueenAttack

let create (position: int * int) = position

let canAttack (queen1: int * int) (queen2: int * int) =
    let queen1File = fst queen1
    let queen1Rank = snd queen1
    let queen2File = fst queen2
    let queen2Rank = snd queen2

    queen1File = queen2File
    || queen1Rank = queen2Rank
    || abs(queen1File - queen2File) = abs(queen1Rank - queen2Rank)