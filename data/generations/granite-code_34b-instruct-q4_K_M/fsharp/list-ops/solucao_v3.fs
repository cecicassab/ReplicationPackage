module ListOps

let rec foldl folder state list =
    match list with
    | [] -> state
    | head::tail -> foldl folder (folder state head) tail

let rec foldr folder state list =
    match list with
    | [] -> state
    | head::tail -> folder head (foldr folder state tail)

let length list =
    foldl (fun acc _ -> acc + 1) 0 list

let reverse list =
    foldl (fun acc x -> x::acc) [] list

let map f list =
    foldl (fun acc x -> f x :: acc) [] list

let filter f list =
    foldl (fun acc x -> if f x then x :: acc else acc) [] list

let append xs ys =
    foldr (fun x acc -> x :: acc) ys xs

let concat xs =
    foldr append [] xs