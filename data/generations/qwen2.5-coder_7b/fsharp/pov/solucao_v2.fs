module Pov

type Tree<'a> = Node of 'a * Tree<'a> list

let rec reparent tree node =
    let rec findAndReparent currentPath currentTree =
        match currentTree with
        | Node(value, children) when value = node ->
            List.foldBack (fun child acc -> Node(child, acc)) currentPath (Node(node, []))
        | Node(value, children) ->
            let newChildren = List.mapi (fun i child -> findAndReparent (Node(value, currentPath :: List.tail currentPath)) child) children
            Node(value, newChildren)
    findAndReparent [] tree