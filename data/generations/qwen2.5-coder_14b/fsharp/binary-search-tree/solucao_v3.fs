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
    | Node (data, _, _) -> data
    | Empty -> failwith "No data"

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
    | Node (data, left, right) ->
        List.append (sortedData left) (data :: sortedData right)