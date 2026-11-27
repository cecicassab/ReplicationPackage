module Pov

type Tree =
    | Node of value: int * children: Tree list

let reparent (tree: Tree) (pov: int): Tree =
    let rec findNode node =
        match node with
        | Node (value, children) when value = pov -> Some node
        | Node (_, children) ->
            children
            |> List.tryPick findNode

    let rec reparent' node =
        match node with
        | Node (value, children) ->
            match value = pov with
            | true -> Node (value, children)
            | false ->
                match findNode (Node (value, children)) with
                | Some n -> reparent' n
                | None -> Node (value, children)

    reparent' tree