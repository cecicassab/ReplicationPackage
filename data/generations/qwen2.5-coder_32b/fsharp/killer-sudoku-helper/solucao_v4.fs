module KillerSudokuHelper

let rec combinations exclude size sum =
    let digits = [1..9] |> List.except exclude
    let rec comb acc size sum remaining =
        match size, sum with
        | 0, 0 -> [List.rev acc]
        | 0, _ -> []
        | _, _ when sum < 0 || remaining = [] -> []
        | _ ->
            let withFirst = comb (List.head remaining :: acc) (size - 1) (sum - List.head remaining) (List.tail remaining)
            let withoutFirst = comb acc size sum (List.tail remaining)
            List.append withFirst withoutFirst
    comb [] size sum digits
    |> List.sort