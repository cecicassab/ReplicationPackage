module BinarySearchTree

type Node = {
    Data: int
    Left: Node option
    Right: Node option
}

let left node = node.Left

let right node = node.Right

let data node = node.Data

let create items =
    let rec insert tree item =
        match tree with
        | None -> Some { Data = item; Left = None; Right = None }
        | Some node ->
            if item <= node.Data then
                Some { node with Left = insert node.Left item }
            else
                Some { node with Right = insert node.Right item }
    List.fold insert None items

let sortedData node =
    let rec collect tree acc =
        match tree with
        | None -> acc
        | Some node ->
            collect node.Left (collect node.Right (node.Data :: acc))
    collect node []