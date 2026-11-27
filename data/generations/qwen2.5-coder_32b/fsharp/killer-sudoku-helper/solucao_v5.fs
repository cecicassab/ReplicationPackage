module KillerSudokuHelper

let rec combinations exclude size sum =
    let digits = [1..9] |> List.except exclude
    let rec comb acc size sum remaining =
        match size, sum with
        | 0, 0 -> [List.rev acc]
        | 0, _ -> []
        | _, _ when remaining = [] -> []
        | _ ->
            let x = List.head remaining
            let withX = comb (x::acc) (size-1) (sum-x) (List.tail remaining)
            let withoutX = comb acc size sum (List.tail remaining)
            withX @ withoutX
    comb [] size sum digits
    |> List.sort