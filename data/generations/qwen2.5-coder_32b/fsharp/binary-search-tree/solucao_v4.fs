module BinarySearchTree

type Tree<'a> =
    | Empty
    | Node of 'a * Tree<'a> * Tree<'a>

let left node =
    match node with
    | Node (_, l, _) -> l
    | Empty -> Empty

let right node =
    match node with
    | Node (_, _, r) -> r
    | Empty -> Empty

let data node =
    match node with
    | Node (d, _, _) -> d
    | Empty -> failwith "Cannot get data from an empty node"

let rec insert value tree =
    match tree with
    | Empty -> Node (value, Empty, Empty)
    | Node (d, l, r) ->
        if value <= d then
            Node (d, insert value l, r)
        else
            Node (d, l, insert value r)

let create items =
    List.fold (fun tree item -> insert item tree) Empty items

let rec sortedData node =
    match node with
    | Empty -> []
    | Node (d, l, r) -> sortedData l @ [d] @ sortedData r