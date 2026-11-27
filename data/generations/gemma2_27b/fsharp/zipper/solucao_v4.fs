module Zipper

type BinaryTree<'a> =
    | Node of value: 'a * left: BinaryTree<'a> * right: BinaryTree<'a>
    | Empty

type Zipper<'a> =
    {
        Tree: BinaryTree<'a>
        Focus: BinaryTree<'a>
        Path: BinaryTree<'a> list
    }

let rec from_tree tree =
    match tree with
    | Empty -> { Tree = tree; Focus = tree; Path = [] }
    | Node (value, left, right) ->
        { Tree = tree; Focus = tree; Path = [left; right] }

let to_tree (zipper: Zipper<'a>) = zipper.Tree

let value (zipper: Zipper<'a>) =
    match zipper.Focus with
    | Node (value, _, _) -> value
    | Empty -> failwith "Focus is empty"

let prev (zipper: Zipper<'a>) =
    match zipper.Path with
    | left :: right :: rest ->
        {
            Tree = zipper.Tree
            Focus = left
            Path = right :: rest
        }
    | _ -> zipper

let next (zipper: Zipper<'a>) =
    match zipper.Path with
    | left :: right :: rest ->
        {
            Tree = zipper.Tree
            Focus = right
            Path = left :: rest
        }
    | _ -> zipper

let up (zipper: Zipper<'a>) =
    match zipper.Path with
    | parent :: rest ->
        {
            Tree = zipper.Tree
            Focus = parent
            Path = rest
        }
    | _ -> zipper

let set_value newValue (zipper: Zipper<'a>) =
    match zipper.Focus with
    | Node (_, left, right) ->
        {
            Tree = zipper.Tree
            Focus = Node (newValue, left, right)
            Path = zipper.Path
        }
    | Empty -> zipper

let insert_before newTree (zipper: Zipper<'a>) =
    match zipper.Path with
    | parent :: rest ->
        let newFocus = Node (value zipper.Focus, newTree, zipper.Focus)
        {
            Tree = zipper.Tree
            Focus = newFocus
            Path = parent :: rest
        }
    | _ -> zipper

let insert_after newTree (zipper: Zipper<'a>) =
    match zipper.Path with
    | parent :: rest ->
        let newFocus = Node (value zipper.Focus, zipper.Focus, newTree)
        {
            Tree = zipper.Tree
            Focus = newFocus
            Path = parent :: rest
        }
    | _ -> zipper

let delete (zipper: Zipper<'a>) =
    match zipper.Path with
    | prev :: rest ->
        {
            Tree = zipper.Tree
            Focus = prev
            Path = rest
        }
    | _ -> zipper