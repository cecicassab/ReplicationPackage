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
    let rec helper acc = function
        | [] -> List.rev acc
        | x::xs -> helper (f x :: acc) xs
    helper [] list

let filter f list =
    let rec helper acc = function
        | [] -> List.rev acc
        | x::xs -> if f x then helper (x :: acc) xs else helper acc xs
    helper [] list

let append xs ys =
    let rec helper acc = function
        | [] -> List.rev acc
        | x::xs -> helper (x :: acc) xs
    helper ys xs

let concat xs =
    let rec helper acc = function
        | [] -> List.rev acc
        | []::xss -> helper acc xss
        | (x::xs)::xss -> helper (x :: acc) (xs::xss)
    helper [] xs