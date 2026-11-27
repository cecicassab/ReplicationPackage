module KillerSudokuHelper

let rec combinations exclude size sum =
    let rec helper acc currentSum usedDigits =
        if currentSum = sum && List.length usedDigits = size then
            acc @ [List.sort usedDigits]
        elif currentSum > sum || List.length usedDigits = size then
            acc
        else
            let mutable newAcc = acc
            for i in 1 .. 9 do
                if not (List.contains i usedDigits) && not (List.contains i exclude) then
                    newAcc <- helper newAcc (currentSum + i) (usedDigits @ [i])
            newAcc
    helper [] 0 []