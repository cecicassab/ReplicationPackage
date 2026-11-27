module Pov

type Tree<'T> = Node of 'T * Tree<'T> list

let rec reparent tree node =
    let rec findNode (Node (value, children)) target =
        if value = target then Some (Node (value, children))
        else
            children
            |> List.tryPick (fun child -> findNode child target)
    let rec updateParent (Node (value, children)) parent =
        if value = node then Some (Node (value, children))
        else
            children
            |> List.mapi (fun i child -> updateParent child (if i = 0 then Some (Node (value, children)) else parent))
            |> List.tryPick (fun child -> updateParent child parent)
    match findNode tree node with
    | Some foundNode ->
        match updateParent foundNode None with
        | Some newTree -> newTree
        | None -> tree
    | None -> tree