module BinarySearchTree

let left node = node.Left

let right node = node.Right

let data node = node.Data

let rec create items =
    match items with
    | [] -> None
    | head :: tail ->
        let node = { Data = head; Left = None; Right = None }
        let rec insert item tree =
            match tree with
            | None -> Some node
            | Some treeNode ->
                if item < data treeNode then
                    Some { treeNode with Left = insert item treeNode.Left }
                else
                    Some { treeNode with Right = insert item treeNode.Right }
        List.fold insert (Some node) tail

let rec sortedData node =
    match node with
    | None -> []
    | Some node ->
        sortedData (left node) @ [data node] @ sortedData (right node)