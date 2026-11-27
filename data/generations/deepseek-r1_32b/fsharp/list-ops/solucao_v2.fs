module ListOps

let rec foldl folder state list =
    match list with
    | [] -> state
    | x :: xs -> foldl folder (folder state x) xs

let rec foldr folder state list =
    match list with
    | [] -> state
    | x :: xs -> folder x (foldr folder state xs)

let rec length list =
    match list with
    | [] -> 0
    | _ :: xs -> 1 + length xs

let rec reverse list =
    match list with
    | [] -> []
    | x :: xs -> append (reverse xs) [x]

let rec map f list =
    match list with
    | [] -> []
    | x :: xs -> f x :: map f xs

let rec filter f list =
    match list with
    | [] -> []
    | x :: xs ->
        if f x then x :: filter f xs
        else filter f xs

let rec append xs ys =
    match xs with
    | [] -> ys
    | x :: xs' -> x :: append xs' ys

let rec concat xs =
    match xs with
    | [] -> []
    | x :: xs' -> append x (concat xs')