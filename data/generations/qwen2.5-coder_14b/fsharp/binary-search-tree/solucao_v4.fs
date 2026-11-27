module BinarySearchTree

type TreeNode =
    { data: int
      left: TreeNode option
      right: TreeNode option }

let left node =
    match node with
    | { left = Some leftNode } -> leftNode
    | _ -> failwith "Left child does not exist"

let right node =
    match node with
    | { right = Some rightNode } -> rightNode
    | _ -> failwith "Right child does not exist"

let data node =
    node.data

let rec insert node value =
    if value <= node.data then
        match node.left with
        | Some leftNode -> { node with left = Some (insert leftNode value) }
        | None -> { node with left = Some { data = value; left = None; right = None } }
    else
        match node.right with
        | Some rightNode -> { node with right = Some (insert rightNode value) }
        | None -> { node with right = Some { data = value; left = None; right = None } }

let rec sortedData node =
    seq {
        yield! node.left |> Option.map sortedData |> Option.defaultValue Seq.empty
        yield node.data
        yield! node.right |> Option.map sortedData |> Option.defaultValue Seq.empty
    }

let create items =
    let rec buildTree = function
        | [] -> None
        | x::xs ->
            let root = { data = x; left = None; right = None }
            xs
            |> List.fold (fun acc value -> insert acc value) root
            |> Some
    buildTree items