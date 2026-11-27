module Pov

type Tree = 
    | Node of int * Tree list

let rec reorientTree (tree: Tree) (target: int) : Tree =
    let rec findNode path tree =
        match tree with
        | Node(value, children) ->
            if value = target then (List.rev path, tree)
            else
                let found = children |> List.tryFindMap (fun child -> findNode ((value, children) :: path) child)
                match found with
                | Some result -> result
                | None -> (path, Node(value, []))

    let (path, targetNode) = findNode [] tree

    let rec buildNewTree path node =
        match path with
        | [] -> node
        | (parentValue, parentChildren) :: rest ->
            let newChildren = 
                parentChildren 
                |> List.filter (fun child -> child <> node)
                |> List.map (buildNewTree rest)
            Node(parentValue, newChildren)

    buildNewTree path targetNode

// Example usage:
// let tree = Node(0, [Node(1, [Node(4, []); Node(5, [])]); Node(2, [Node(6, []); Node(7, [])]); Node(3, [Node(8, []); Node(9, [])])])
// let reorientedTree = reorientTree tree 6