module BinarySearchTree

type Tree =
    | Empty
    | Node of int * Tree * Tree

let left node =
    match node with
    | Node (_, left, _) -> left
    | Empty -> failwith "No left child"

let right node =
    match node with
    | Node (_, _, right) -> right
    | Empty -> failwith "No right child"

let data node =
    match node with
    | Node (value, _, _) -> value
    | Empty -> failwith "No data"

let rec insert tree value =
    match tree with
    | Empty -> Node (value, Empty, Empty)
    | Node (current, left, right) ->
        if value <= current then
            Node (current, insert left value, right)
        else
            Node (current, left, insert right value)

let create items =
    List.fold insert Empty items

let rec sortedData tree =
    match tree with
    | Empty -> []
    | Node (value, left, right) -> sortedData left @ [value] @ sortedData right