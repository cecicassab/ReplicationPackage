module BinarySearchTree

type Node =
    { data: int
      left: Node option
      right: Node option }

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
    match node with
    | { data = nodeData; left = None } when value <= nodeData -> { data = nodeData; left = Some { data = value; left = None; right = None }; right = None }
    | { data = nodeData; left = Some leftNode } when value <= nodeData -> { data = nodeData; left = Some (insert leftNode value); right = None }
    | { data = nodeData; right = None } when value > nodeData -> { data = nodeData; left = None; right = Some { data = value; left = None; right = None } }
    | { data = nodeData; right = Some rightNode } when value > nodeData -> { data = nodeData; left = None; right = Some (insert rightNode value) }
    | _ -> node

let rec sortedData node =
    seq {
        match node with
        | { left = Some leftNode } -> yield! sortedData leftNode
        yield node.data
        | { right = Some rightNode } -> yield! sortedData rightNode
    }

let create items =
    List.fold (fun acc item -> insert acc item) { data = 0; left = None; right = None } items