module BinarySearchTree

let left node = node.Left

let right node = node.Right

let data node = node.Data

let rec create items =
    match items with
    | [] -> None
    | head :: tail ->
        let newNode = { Data = head; Left = None; Right = None }
        let rec insert item node =
            match node with
            | None -> Some newNode
            | Some n when item < data n -> Some { n with Left = insert item n.Left }
            | Some n when item > data n -> Some { n with Right = insert item n.Right }
            | Some _ -> Some newNode
        List.fold insert (Some newNode) tail

let rec sortedData node =
    match node with
    | None -> []
    | Some n ->
        sortedData (left n) @ [data n] @ sortedData (right n)