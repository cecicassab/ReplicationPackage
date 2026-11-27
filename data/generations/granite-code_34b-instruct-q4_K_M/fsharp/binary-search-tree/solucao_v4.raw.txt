module BinarySearchTree

type Node = {
    data: int
    left: Node option
    right: Node option
}

let left node  = node.left

let right node = node.right

let data node = node.data

let create items =
    let rec insert (node: Node option) (item: int) =
        match node with
        | None -> Some { data = item; left = None; right = None }
        | Some n ->
            if item <= n.data then
                { n with left = insert n.left item } |> Some
            else
                { n with right = insert n.right item } |> Some
    items
    |> List.fold insert None

let sortedData node =
    let rec inorder n =
        match n with
        | None -> []
        | Some n ->
            inorder n.left
            @ [n.data]
            @ inorder n.right
    inorder node