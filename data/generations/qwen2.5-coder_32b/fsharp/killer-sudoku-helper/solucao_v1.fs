module KillerSudokuHelper

let rec combinations exclude size sum =
    let digits = [1..9] |> List.except exclude
    let rec comb acc size sum remaining =
        match size, sum with
        | 0, 0 -> [List.rev acc]
        | _, 0 | 0, _ -> []
        | _ ->
            remaining
            |> List.collect (fun x ->
                if x > sum then []
                else comb (x::acc) (size-1) (sum-x) (List.tail (List.filter ((>=) x) remaining)))
    comb [] size sum digits
    |> List.sort