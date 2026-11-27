module Pov

type Tree = 
    | Node of int * Tree list

let rec findNode target tree =
    match tree with
    | Node(value, children) ->
        if value = target then Some(tree, children)
        else
            children
            |> List.tryPick (fun child -> findNode target child)
    | _ -> None

let rec reparentNode target tree =
    match tree with
    | Node(value, children) ->
        if value = target then
            Node(value, children |> List.map (fun child -> reparentNode target child))
        else
            match findNode target tree with
            | Some((Node(targetValue, targetChildren), siblings)) ->
                let newChildren = 
                    children 
                    |> List.filter (fun child -> child <> (Node(targetValue, targetChildren)))
                    |> List.map (fun child -> reparentNode target child)
                Node(value, (Node(targetValue, newChildren) :: siblings))
            | None -> tree
    | _ -> tree

let pov target tree =
    reparentNode target tree