module KillerSudokuHelper

let rec combinations exclude size sum =
    let rec helper acc n =
        if n = size then
            if List.sum acc = sum && not (List.contains (List.sum acc) exclude) then
                List.sort acc
            else
                None
        else
            let mutable result = None
            for i in 1 .. 9 do
                if not (List.contains i acc) then
                    match helper (acc @ [i]) (n + 1) with
                    | Some x -> result <- Some x
                    | None -> ()
            result
    helper [] 0