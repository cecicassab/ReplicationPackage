### Response:
fsharp
module Zipper =

    type Zipper<'a> = {
        Tree: Tree<'a>
        Focus: 'a
    }

    and Tree<'a> =
        | Node of 'a * Tree<'a> list
        | Empty

    let from_tree (tree: Tree<'a>) =
        match tree with
        | Empty -> failwith "Empty tree"
        | Node (x, _) -> { Tree = tree; Focus = x }

    let to_tree (zipper: Zipper<'a>) =
        zipper.Tree

    let value (zipper: Zipper<'a>) =
        zipper.Focus

    let prev (zipper: Zipper<'a>) =
        match zipper.Tree with
        | Empty -> failwith "Empty tree"
        | Node (_, []) -> failwith "No previous node"
        | Node (x, y::ys) -> { Tree = Node (x, ys); Focus = y }

    let next (zipper: Zipper<'a>) =
        match zipper.Tree with
        | Empty -> failwith "Empty tree"
        | Node (_, []) -> failwith "No next node"
        | Node (x, y::ys) -> { Tree = Node (x, ys); Focus = y }

    let up (zipper: Zipper<'a>) =
        match zipper.Tree with
        | Empty -> failwith "Empty tree"
        | Node (x, y::ys) -> { Tree = Node (x, ys); Focus = y }

    let set_value (x: 'a) (zipper: Zipper<'a>) =
        { zipper with Focus = x }

    let insert_before (subtree: Tree<'a>) (zipper: Zipper<'a>) =
        match zipper.Tree with
        | Empty -> failwith "Empty tree"
        | Node (x, y::ys) -> { Tree = Node (x, subtree::y::ys); Focus = subtree }

    let insert_after (subtree: Tree<'a>) (zipper: Zipper<'a>) =
        match zipper.Tree with
        | Empty -> failwith "Empty tree"
        | Node (x, y::ys) -> { Tree = Node (x, y::subtree::ys); Focus = subtree }

    let delete (zipper: Zipper<'a>) =
        match zipper.Tree with
        | Empty -> failwith "Empty tree"
        | Node (x, y::ys) -> { Tree = Node (x, ys); Focus = y }