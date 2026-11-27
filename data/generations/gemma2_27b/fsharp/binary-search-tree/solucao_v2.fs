module BinarySearchTree

let left node = node.Left

let right node = node.Right

let data node = node.Data

let rec create items =
    match items with
    | [] -> None
    | head :: tail ->
        let newNode = { Data = head; Left = None; Right = None }
        let rec insert node item =
            match node with
            | None -> Some newNode
            | Some n when item < data n -> Some { n with Left = insert n.Left item }
            | Some n when item > data n -> Some { n with Right = insert n.Right item }
            | Some _ -> Some newNode
        tail |> List.fold insert (Some newNode)

let rec sortedData node =
    match node with
    | None -> []
    | Some n ->
        (sortedData (left n)) @ [data n] @ (sortedData (right n))