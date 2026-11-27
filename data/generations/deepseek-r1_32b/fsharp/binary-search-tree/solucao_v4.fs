module BinarySearchTree

type Node = 
    | Nil 
    | Node of int * Node * Node

let left node = 
    match node with
    | Node (_, l, _) -> l
    | Nil -> Nil

let right node = 
    match node with
    | Node (_, _, r) -> r
    | Nil -> Nil

let data node = 
    match node with
    | Node (d, _, _) -> d
    | Nil -> failwith "Cannot get data from Nil node."

let rec insert value tree = 
    match tree with
    | Nil -> Node (value, Nil, Nil)
    | Node (d, l, r) -> 
        if value <= d then
            Node (d, insert value l, r)
        else
            Node (d, l, insert value r)

let create items = 
    items |> List.fold (fun tree item -> insert item tree) Nil

let rec sortedData node = 
    match node with
    | Nil -> []
    | Node (d, l, r) -> 
        sortedData l @ [d] @ sortedData r