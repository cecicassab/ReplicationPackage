module BinarySearchTree

type Node = 
    | Nil 
    | Node of int * Node * Node

let left node = 
    match node with 
    | Node(_, l, _) -> l
    | Nil -> Nil

let right node = 
    match node with 
    | Node(_, _, r) -> r
    | Nil -> Nil

let data node = 
    match node with 
    | Node(d, _, _) -> d
    | Nil -> failwith "Node is nil"

let create items = 
    let insertItem tree item = 
        match tree with 
        | Nil -> Node(item, Nil, Nil)
        | Node(d, l, r) -> 
            if item <= d then 
                Node(d, insertItem l item, r)
            else 
                Node(d, l, insertItem r item)
    items |> List.fold insertItem Nil

let sortedData node = 
    let rec inOrderTraversal acc n = 
        match n with 
        | Nil -> acc
        | Node(d, l, r) -> 
            let leftAcc = inOrderTraversal acc l
            let currentAcc = leftAcc @ [d]
            inOrderTraversal currentAcc r
    inOrderTraversal [] node