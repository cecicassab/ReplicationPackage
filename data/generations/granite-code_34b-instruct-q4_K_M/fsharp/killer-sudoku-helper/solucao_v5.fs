module KillerSudokuHelper

let combinations exclude size sum =
    let rec add exclude acc sum =
        match sum, exclude with
        | 0, _ -> [acc]
        | _, [] -> []
        | s, h::t ->
            if s - h >= 0 then
                add exclude (h::acc) (s - h) @ add t acc s
            else
                add t acc s

    let rec permutations acc = function
        | [] -> [acc]
        | h::t ->
            permutations (h::acc) t @ permutations acc t

    let rec filter exclude = function
        | [] -> []
        | h::t ->
            if exclude |> List.contains h then
                filter exclude t
            else
                h::filter exclude t

    let rec combinations exclude size sum =
        match size, sum with
        | 0, 0 -> [[]]
        | s, 0 -> []
        | s, s -> permutations [] exclude
        | s, _ ->
            exclude
            |> add exclude [] sum
            |> List.collect (fun c ->
                let rest = filter c exclude
                combinations rest (size - 1) (sum - c |> List.sum)
            )

    combinations exclude size sum
    |> List.map (List.sort >> List.rev)