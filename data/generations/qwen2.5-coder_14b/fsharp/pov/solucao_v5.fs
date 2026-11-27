module Pov

type Tree = 
    | Node of int * Tree list

let rec findNode target tree =
    match tree with
    | Node(value, children) ->
        if value = target then Some(tree, children)
        else
            children
            |> List.tryPick (findNode target)
            |> Option.map (fun (subTree, rest) -> (subTree, children |> List.except [subTree] @ rest))

let rec reorientTree target tree =
    match findNode target tree with
    | Some((Node(value, children), rest)) ->
        let newChildren = children |> List.map (reorientTree target)
        Node(value, newChildren @ rest)
    | None -> tree

let pov target tree =
    reorientTree target tree