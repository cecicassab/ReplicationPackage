module ListOps

let rec foldl folder state list =
    match list with
    | [] -> state
    | head :: tail -> foldl folder (folder state head) tail

let rec foldr folder list state =
    match list with
    | [] -> state
    | head :: tail -> folder head (foldr folder tail state)

let length list =
    foldl (fun acc _ -> acc + 1) 0 list

let reverse list =
    foldl (fun acc x -> x :: acc) [] list

let map f list =
    foldr (fun head acc -> f head :: acc) list []

let filter f list =
    foldr (fun head acc -> if f head then head :: acc else acc) list []

let append xs ys =
    foldr (fun head acc -> head :: acc) xs ys

let concat xs =
    foldr append [] xs