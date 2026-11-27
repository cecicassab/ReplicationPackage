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
            | Some p ->
                if List.exists (function Node(v, _) when v = target -> true | _ -> false) newChildren then
                    Node(value, newChildren)
                else
                    Node(value, List.filter (function Node(v, _) when v <> target -> true | _ -> false) newChildren)
            | None -> Node(value, newChildren)

let reparent tree target =
    findAndReparent target tree None