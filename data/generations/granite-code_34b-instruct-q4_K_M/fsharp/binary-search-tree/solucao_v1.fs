module BinarySearchTree

type BinarySearchTree =
    | Node of int * BinarySearchTree option * BinarySearchTree option
    | Empty

let left node  =
    match node with
    | Empty -> None
    | Node(_,l,_) -> l

let right node =
    match node with
    | Empty -> None
    | Node(_,_,r) -> r

let data node =
    match node with
    | Empty -> failwith "Node is empty"
    | Node(d,_,_) -> d

let rec insert x = function
    | Empty -> Node(x, None, None)
    | Node(y,l,r) as n ->
        if x = y then n
        elif x < y then Node(y, Some(insert x l), r)
        else Node(y, l, Some(insert x r))

let create items =
    let rec create' xs =
        match xs with
        | [] -> Empty
        | x::xs -> insert x (create' xs)
    create' items

let sortedData node =
    let rec inorder = function
        | Empty -> []
        | Node(x,l,r) -> inorder l @ [x] @ inorder r
    inorder node