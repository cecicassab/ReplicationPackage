module Pov

type Tree<'a> =
    | Node of 'a * Tree<'a> list

let rec findAndReparent target current parent =
    match current with
    | Node(value, children) ->
        if value = target then
            Node(value, List.map (fun child -> findAndReparent target child (Some current)) children)
        else
            let newChildren =
                children
                |> List.map (fun child -> findAndReparent target child (Some current))
                |> List.filter (function Node(_, _) -> true | _ -> false)
            match parent with
            | Some p -> Node(value, newChildren @ [p])
            | None -> Node(value, newChildren)

let reparent tree target =
    match tree with
    | Node(value, children) ->
        if value = target then
            tree
        else
            let newTree = findAndReparent target tree None
            match newTree with
            | Node(_, children) -> List.find (fun child -> child <> tree) children
            | _ -> failwith "Target not found in tree"