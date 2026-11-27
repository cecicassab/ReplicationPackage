module BinarySearchTree

type Node = {
    Data: int
    Left: Node option
    Right: Node option
}

let left node  = node.Left

let right node = node.Right

let data node = node.Data

let rec create items =
    match items with
    | [] -> None
    | items ->
        let mid = items.Length / 2
        let left = items.[..mid-1]
        let right = items.[mid+1..]
        Some {
            Data = items.[mid]
            Left = create left
            Right = create right
        }

let rec sortedData node =
    match node with
    | None -> []
    | Some node ->
        let left = sortedData node.Left
        let right = sortedData node.Right
        let data = [node.Data]
        left @ data @ right