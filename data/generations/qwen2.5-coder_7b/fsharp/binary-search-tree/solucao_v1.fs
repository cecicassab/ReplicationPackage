type Node<'a> = 
    | Empty
    | Node of 'a * Node<'a> * Node<'a>

let left node = 
    match node with
    | Node (_, left, _) -> left
    | Empty -> failwith "Cannot get left of an empty node"

let right node = 
    match node with
    | Node (_, _, right) -> right
    | Empty -> failwith "Cannot get right of an empty node"

let data node = 
    match node with
    | Node (data, _, _) -> data
    | Empty -> failwith "Cannot get data of an empty node"

let rec create items = 
    List.fold (fun acc item -> insert item acc) Empty items

and insert item tree = 
    match tree with
    | Empty -> Node (item, Empty, Empty)
    | Node (data, left, right) -> 
        if item <= data then Node (data, insert item left, right)
        else Node (data, left, insert item right)

let rec sortedData node = 
    match node with
    | Empty -> []
    | Node (data, left, right) -> 
        List.concat [sortedData left; [data]; sortedData right]