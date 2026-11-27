module Pov

type Tree =
    | Leaf of int
    | Branch of int * Tree list

let reparent (tree: Tree) (newRoot: int) =
    let rec findNode node =
        match node with
        | Leaf n -> if n = newRoot then Some(node) else None
        | Branch(n, children) -> if n = newRoot then Some(node) else List.tryPick findNode children
    let rec removeNode node =
        match node with
        | Leaf n -> Leaf n
        | Branch(n, children) -> if n = newRoot then Leaf n else Branch(n, List.map removeNode children)
    let rec replaceNode node =
        match node with
        | Leaf n -> Leaf n
        | Branch(n, children) -> if n = newRoot then Branch(n, [ Leaf newRoot ]) else Branch(n, List.map replaceNode children)
    match findNode tree with
    | Some(node) -> replaceNode (removeNode tree)
    | None -> failwith "Node not found"