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
    let rec len acc = function
        | [] -> acc
        | _::xs -> len (acc + 1) xs
    len 0 list

let reverse list =
    let rec rev acc = function
        | [] -> acc
        | x::xs -> rev (x::acc) xs
    rev [] list

let map f list =
    let rec map' acc = function
        | [] -> List.rev acc
        | x::xs -> map' (f x :: acc) xs
    map' [] list

let filter f list =
    let rec filter' acc = function
        | [] -> List.rev acc
        | x::xs -> if f x then filter' (x :: acc) xs else filter' acc xs
    filter' [] list

let append xs ys =
    let rec append' acc = function
        | [] -> List.rev acc
        | x::xs -> append' (x :: acc) xs
    append' ys xs

let concat xs =
    let rec concat' acc = function
        | [] -> List.rev acc
        | x::xs -> concat' (append' x acc) xs
    concat' [] xs