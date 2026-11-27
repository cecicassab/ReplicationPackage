module BinarySearchTree

type Node = {
    Data: int
    Left: Node option
    Right: Node option
}

let left node = node.Left

let right node = node.Right

let data node = node.Data

let rec create items =
    let rec insert tree item =
        match tree with
        | None -> Some { Data = item; Left = None; Right = None }
        | Some node ->
            if item <= node.Data then
                Some { node with Left = insert node.Left item }
            else
                Some { node with Right = insert node.Right item }
    List.fold insert None items

let rec sortedData node =
    match node with
    | None -> []
    | Some node ->
        sortedData node.Left @ [ node.Data ] @ sortedData node.Right