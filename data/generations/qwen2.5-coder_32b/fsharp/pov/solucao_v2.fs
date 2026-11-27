module Pov

type Tree<'a> = 
    | Node of 'a * Tree<'a> list

let rec findAndReparent target current parent =
    match current with
    | Node(value, children) when value = target -> 
        Node(value, List.map (fun child -> findAndReparent target child (Some current)) children)
    | Node(value, children) -> 
        let newChildren = 
            children 
            |> List.map (fun child -> findAndReparent target child (Some current))
            |> List.filter (function Node(v, _) -> v <> target)
        match parent with
        | Some(Node(pValue, pChildren)) -> 
            Node(value, Node(pValue, newChildren) :: pChildren)
        | None -> Node(value, newChildren)

let reparent tree target =
    findAndReparent target tree None