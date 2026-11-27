module Pov

type Tree = 
    | Node of int * Tree list

let rec findNode target tree =
    match tree with
    | Node(value, children) ->
        if value = target then Some(tree, children)
        else
            let foundInChildren = children |> List.map (fun child -> findNode target child) |> List.tryFind Option.isSome
            match foundInChildren with
            | Some(Some(foundNode, siblings)) -> Some(foundNode, siblings @ List.filter (fun x -> x <> foundNode) children)
            | _ -> None

let rec reparentTree target tree =
    match findNode target tree with
    | Some(Node(targetValue, children), siblings) ->
        let newChildren = children |> List.map (fun child -> reparentTree target child)
        Node(targetValue, siblings @ newChildren)
    | _ -> tree

// Example usage:
// let tree = Node(0, [Node(1, [Node(4, []); Node(5, [])]); Node(2, [Node(6, []); Node(7, [])]); Node(3, [Node(8, []); Node(9, [])])])
// let reparentedTree = reparentTree 6 tree