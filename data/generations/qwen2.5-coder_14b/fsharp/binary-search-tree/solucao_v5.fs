module BinarySearchTree

type Tree =
    | Empty
    | Node of int * Tree * Tree

let left node =
    match node with
    | Node (_, left, _) -> left
    | Empty -> failwith "Left of an empty node"

let right node =
    match node with
    | Node (_, _, right) -> right
    | Empty -> failwith "Right of an empty node"

let data node =
    match node with
    | Node (data, _, _) -> data
    | Empty -> failwith "Data of an empty node"

let rec insert value tree =
    match tree with
    | Empty -> Node (value, Empty, Empty)
    | Node (data, left, right) ->
        if value <= data then
            Node (data, insert value left, right)
        else
            Node (data, left, insert value right)

let create items =
    List.fold insert Empty items

let rec sortedData tree =
    match tree with
    | Empty -> []
    | Node (data, left, right) -> sortedData left @ [data] @ sortedData right