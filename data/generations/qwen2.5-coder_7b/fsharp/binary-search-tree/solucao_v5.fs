type Node = 
    | Empty
    | Node of int * Node * Node

let left (Node (_, left, _)) = left
let right (Node (_, _, right)) = right
let data (Node (data, _, _)) = data

let rec create items =
    List.fold (fun acc item -> insert item acc) Empty items

and insert item tree =
    match tree with
    | Empty -> Node (item, Empty, Empty)
    | Node (data, left, right) ->
        if item <= data then Node (data, insert item left, right)
        else Node (data, left, insert item right)

let rec sortedData tree =
    match tree with
    | Empty -> []
    | Node (data, left, right) -> sortedData left @ [data] @ sortedData right