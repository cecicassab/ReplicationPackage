module BinarySearchTree

type Tree =
    | Node of int * Tree * Tree
    | Nil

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
    | Nil -> Node(value, Nil, Nil)
    | Node(data, left, right) ->
        if value <= data then
            Node(data, insert value left, right)
        else
            Node(data, left, insert value right)

let create items =
    items |> List.fold (fun tree item -> insert item tree) Nil

let rec inOrderTraversal tree acc =
    match tree with
    | Nil -> acc
    | Node (d, l, r) ->
        let acc = inOrderTraversal l acc
        let acc = d :: acc
        inOrderTraversal r acc

let sortedData node =
    inOrderTraversal node []