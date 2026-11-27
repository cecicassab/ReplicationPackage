module Pov

type Tree<'a> = Node of 'a * Tree<'a> list

let rec reparent tree node =
    let rec findAndReparent currentPath currentTree =
        match currentTree with
        | Node(value, children) when value = node ->
            (currentPath, Node(value, children))
        | Node(value, children) ->
            let newChildren = List.mapi (fun i child -> findAndReparent (currentPath @ [i]) child) children
            (currentPath, Node(value, newChildren))
    let (_, newTree) = findAndReparent [] tree
    newTree