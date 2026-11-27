module KillerSudokuHelper

let rec combinations exclude size sum =
    let rec helper remaining exclude =
        match remaining, exclude with
        | 0, _ -> [[]]
        | _, [] -> []
        | n, x::xs when n <= x -> (x :: List.collect (fun ys -> helper (remaining - x) ys) xs) @ helper remaining xs
        | _ -> helper remaining xs
    List.sort (helper sum (List.sort exclude))