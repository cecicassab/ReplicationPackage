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
    let rec loop acc = function
        | [] -> acc
        | _::tail -> loop (acc + 1) tail
    loop 0 list

let reverse list =
    let rec loop acc = function
        | [] -> acc
        | head::tail -> loop (head::acc) tail
    loop [] list

let map f list =
    let rec loop acc = function
        | [] -> acc
        | head::tail -> loop (f head :: acc) tail
    List.rev (loop [] list)

let filter f list =
    let rec loop acc = function
        | [] -> acc
        | head::tail ->
            if f head then loop (head::acc) tail
            else loop acc tail
    List.rev (loop [] list)

let append xs ys =
    List.fold (fun acc x -> x::acc) ys xs

let concat xs =
    List.fold (fun acc x -> acc @ x) [] xs