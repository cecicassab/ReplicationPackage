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
    let rec helper list count =
        match list with
        | [] -> count
        | _ :: tail -> helper tail (count + 1)
    helper list 0

let reverse list =
    let rec helper list acc =
        match list with
        | [] -> acc
        | x :: xs -> helper xs (x :: acc)
    helper list []

let map f list =
    let rec helper list acc =
        match list with
        | [] -> acc
        | x :: xs -> helper xs (f x :: acc)
    helper list [] |> List.rev

let filter f list =
    let rec helper list acc =
        match list with
        | [] -> acc
        | x :: xs ->
            if f x then helper xs (x :: acc)
            else helper xs acc
    helper list [] |> List.rev

let rec append xs ys =
    match xs with
    | [] -> ys
    | x :: xs' -> x :: append xs' ys

let rec concat xs =
    match xs with
    | [] -> []
    | x :: xs' -> append x (concat xs')