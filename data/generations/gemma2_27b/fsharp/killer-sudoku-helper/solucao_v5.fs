module KillerSudokuHelper

let rec combinations exclude size sum =
    let rec helper acc digits =
        if List.length digits = size then
            if List.sum digits = sum && not (List.any (fun d -> List.contains d exclude) digits) then
                acc @ [digits]
            else
                acc
        else
            let mutable nextDigit = 1
            while nextDigit <= 9 do
                if not (List.contains nextDigit digits) then
                    helper (helper acc (digits @ [nextDigit])) (nextDigit + 1)
                nextDigit <- nextDigit + 1
            acc
    helper [] []