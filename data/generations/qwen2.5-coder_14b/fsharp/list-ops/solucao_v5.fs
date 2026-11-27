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
    let rec aux count = function
        | [] -> count
        | _::xs -> aux (count + 1) xs
    aux 0 list

let reverse list =
    let rec aux acc = function
        | [] -> acc
        | x::xs -> aux (x::acc) xs
    aux [] list

let map f list =
    let rec aux acc = function
        | [] -> List.rev acc
        | x::xs -> aux (f x :: acc) xs
    aux [] list

let filter f list =
    let rec aux acc = function
        | [] -> List.rev acc
        | x::xs -> if f x then aux (x :: acc) xs else aux acc xs
    aux [] list

let append xs ys =
    let rec aux acc = function
        | [] -> List.rev acc @ ys
        | x::xs -> aux (x :: acc) xs
    aux [] xs

let concat xs =
    let rec aux acc = function
        | [] -> List.rev acc
        | x::xs -> aux (append x acc) xs
    aux [] xs