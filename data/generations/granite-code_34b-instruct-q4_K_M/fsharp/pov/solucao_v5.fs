module Pov

type Tree =
    | Leaf of int
    | Node of int * Tree list

let pov (tree: Tree) (selected: int) =
    let rec findNode node =
        match node with
        | Leaf n -> n = selected
        | Node (n, children) -> n = selected || List.exists findNode children
    let rec findPath node path =
        match node with
        | Leaf n -> if n = selected then Some path else None
        | Node (n, children) -> if n = selected then Some path else List.tryPick (fun child -> findPath child (n :: path)) children
    let rec buildTree node path =
        match node with
        | Leaf n -> Leaf n
        | Node (n, children) -> if List.contains n path then Node (n, children) else Node (n, List.map (fun child -> buildTree child path) children)
    if findNode tree then
        match findPath tree [] with
        | Some path -> buildTree tree path
        | None -> failwith "Selected node is not in the tree"
    else
        failwith "Selected node is not in the tree"