module BinarySearchTree

type Node = 
    | Empty
    | Node of int * Node * Node

let left (Node (_, left, _)) = left
let right (Node (_, _, right)) = right
let data (Node (data, _, _)) = data

let rec create items =
    List.fold (fun acc item -> insert acc item) Empty items

and insert tree item =
    match tree with
    | Empty -> Node (item, Empty, Empty)
    | Node (data, left, right) ->
        if item <= data then Node (data, insert left item, right)
        else Node (data, left, insert right item)

let rec sortedData tree =
    match tree with
    | Empty -> []
    | Node (data, left, right) -> sortedData left @ [data] @ sortedData right