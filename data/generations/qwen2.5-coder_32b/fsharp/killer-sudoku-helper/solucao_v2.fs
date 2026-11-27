module KillerSudokuHelper

let rec combinations exclude size sum =
    let digits = [1..9] |> List.except exclude
    let rec comb acc size sum remaining =
        match size, sum with
        | 0, 0 -> [List.rev acc]
        | 0, _ -> []
        | _, _ when remaining = [] -> []
        | _ ->
            let head = List.head remaining
            let withHead = comb (head::acc) (size-1) (sum-head) (List.tail remaining)
            let withoutHead = comb acc size sum (List.tail remaining)
            withHead @ withoutHead
    comb [] size sum digits