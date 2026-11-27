module BinarySearchTree

type Node = {
    data: int
    left: Node option
    right: Node option
}

let left node  = node.left

let right node = node.right

let data node = node.data

let rec create items =
    match items with
    | [] -> None
    | x::xs -> Some { data = x; left = create (List.filter (fun y -> y < x) xs); right = create (List.filter (fun y -> y > x) xs) }

let rec sortedData node =
    match node with
    | None -> []
    | Some n -> List.append (sortedData n.left) (List.append [n.data] (sortedData n.right))