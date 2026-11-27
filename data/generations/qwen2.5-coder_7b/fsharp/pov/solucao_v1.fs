module Pov

type Tree<'a> = Node of 'a * Tree<'a> list

let rec reparentTree (target: 'a) (tree: Tree<'a>) : Tree<'a> =
    let rec findAndReparent currentPath currentTree =
        match currentTree with
        | Node(value, children) when value = target ->
            Node(value, List.map (fun child -> findAndReparent (currentPath @ [value]) child) children)
        | Node(value, children) ->
            Node(value, List.map (fun child -> findAndReparent currentPath child) children)
        | _ -> currentTree

    let newRoot = findAndReparent [] tree
    newRoot