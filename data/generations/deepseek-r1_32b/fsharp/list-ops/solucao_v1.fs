module ListOps

let rec foldl folder state list =
    match list with
    | [] -> state
    | x::xs -> foldl folder (folder state x) xs

let rec foldr folder state list =
    match list with
    | [] -> state
    | x::xs -> folder x (foldr folder state xs)

let length list =
    let rec helper acc = function
        | [] -> acc
        | _::xs -> helper (acc + 1) xs
    helper 0 list

let reverse list =
    let rec helper acc = function
        | [] -> acc
        | x::xs -> helper (x::acc) xs
    helper [] list

let map f list =
    match list with
    | [] -> []
    | x::xs -> f x :: map f xs

let filter f list =
    match list with
    | [] -> []
    | x::xs ->
        if f x then x :: filter f xs
        else filter f xs

let append xs ys =
    match xs with
    | [] -> ys
    | x::xs' -> x :: append xs' ys

let concat xs =
    let rec helper acc = function
        | [] -> acc
        | x::xs' -> helper (append acc x) xs'
    helper [] xs