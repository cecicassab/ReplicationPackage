### User:
module KillerSudokuHelper

let combinations exclude size sum =
    let rec comb acc n k =
        match k with
        | 0 -> [acc]
        | _ -> [for i in n..9 do yield! comb (acc @ [i]) (i + 1) (k - 1)]
    let rec filterCombs exclude combs =
        match combs with
        | [] -> []
        | h::t -> if List.exists (fun x -> List.contains x exclude) h then filterCombs exclude t else h::filterCombs exclude t
    let combs = comb [] 1 size
    let filteredCombs = filterCombs exclude combs
    filteredCombs
    |> List.filter (fun x -> List.sum x = sum)
    |> List.sort