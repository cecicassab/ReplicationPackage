module KillerSudokuHelper

let rec combinations exclude size sum =
    let rec helper acc digits =
        match digits with
        | [] -> acc
        | d :: rest ->
            if Set.contains d exclude then helper acc rest
            else
                let newSum = sum - d
                if newSum < 0 then helper acc rest
                elif newSum = 0 && List.length digits = size then d :: acc
                else helper (d :: acc) rest
    helper [] [1..9]