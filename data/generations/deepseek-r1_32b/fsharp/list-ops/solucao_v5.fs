module ListOps

let rec foldl folder state list =
    match list with
    | [] -> state
    | x :: xs -> foldl folder (folder state x) xs

let rec foldr folder state list =
    match list with
    | [] -> state
    | x :: xs -> folder x (foldr folder state xs)

let length list =
    let rec lengthHelper list count =
        match list with
        | [] -> count
        | _ :: tail -> lengthHelper tail (count + 1)
    lengthHelper list 0

let reverse list =
    let rec revHelper list acc =
        match list with
        | [] -> acc
        | x :: xs -> revHelper xs (x :: acc)
    revHelper list []

let map f list =
    let rec mapHelper list acc =
        match list with
        | [] -> acc
        | x :: xs -> mapHelper xs (acc @ [f x])
    mapHelper list []

let filter f list =
    let rec filterHelper list acc =
        match list with
        | [] -> acc
        | x :: xs ->
            if f x then filterHelper xs (acc @ [x])
            else filterHelper xs acc
    filterHelper list []

let append xs ys =
    let rec appendHelper xs ys acc =
        match xs with
        | [] -> acc @ ys
        | x :: xs' -> appendHelper xs' ys (acc @ [x])
    appendHelper xs ys []

let concat xs =
    foldl append [] xs