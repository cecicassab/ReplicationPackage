module ListOps

let rec foldl folder state list =
    match list with
    | [] -> state
    | h :: t -> foldl folder (folder state h) t

let rec foldr folder state list =
    match list with
    | [] -> state
    | h :: t -> folder h (foldr folder state t)

let length list =
    let rec helper list count =
        match list with
        | [] -> count
        | _ :: t -> helper t (count + 1)
    helper list 0

let reverse list =
    let rec helper list acc =
        match list with
        | [] -> acc
        | h :: t -> helper t (h :: acc)
    helper list []

let map f list =
    let rec helper list acc =
        match list with
        | [] -> acc
        | h :: t -> helper t (f h :: acc)
    helper list [] |> List.rev

let filter f list =
    let rec helper list acc =
        match list with
        | [] -> acc
        | h :: t ->
            if f h then helper t (h :: acc)
            else helper t acc
    helper list [] |> List.rev

let append xs ys =
    let rec helper xs ys acc =
        match xs with
        | [] -> acc @ ys
        | h :: t -> helper t ys (h :: acc)
    helper xs ys [] |> List.rev

let concat xs =
    let rec helper xs acc =
        match xs with
        | [] -> acc
        | h :: t -> helper t (append h acc)
    helper xs []