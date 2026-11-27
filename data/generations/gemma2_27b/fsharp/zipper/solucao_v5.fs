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

let to_tree (zipper: Zipper<'a>) =
    zipper.Tree

let value (zipper: Zipper<'a>) =
    match zipper.Focus with
    | Node (value, _, _) -> value
    | Empty -> failwith "Focus is empty"

let prev (zipper: Zipper<'a>) =
    match zipper.Path with
    | [] -> failwith "No previous node"
    | prev :: rest ->
        {
            Tree = zipper.Tree
            Focus = prev
            Path = rest
        }

let next (zipper: Zipper<'a>) =
    match zipper.Path with
    | [] -> failwith "No next node"
    | prev :: rest ->
        {
            Tree = zipper.Tree
            Focus = prev
            Path = rest
        }

let up (zipper: Zipper<'a>) =
    match zipper.Path with
    | [] -> failwith "Focus is already at the root"
    | parent :: rest ->
        {
            Tree = zipper.Tree
            Focus = parent
            Path = rest
        }

let set_value newValue (zipper: Zipper<'a>) =
    match zipper.Focus with
    | Node (_, _, _) ->
        {
            Tree = zipper.Tree
            Focus = Node (newValue, zipper.Focus, zipper.Focus)
            Path = zipper.Path
        }
    | Empty -> failwith "Focus is empty"

let insert_before newTree (zipper: Zipper<'a>) =
    match zipper.Path with
    | [] -> failwith "Focus is at the root"
    | parent :: rest ->
        let newFocus = Node (zipper.Focus, newTree, zipper.Focus)
        {
            Tree = zipper.Tree
            Focus = newFocus
            Path = parent :: rest
        }

let insert_after newTree (zipper: Zipper<'a>) =
    match zipper.Path with
    | [] -> failwith "Focus is at the root"
    | parent :: rest ->
        let newFocus = Node (zipper.Focus, zipper.Focus, newTree)
        {
            Tree = zipper.Tree
            Focus = newFocus
            Path = parent :: rest
        }

let delete (zipper: Zipper<'a>) =
    match zipper.Path with
    | [] -> { Tree = Empty; Focus = Empty; Path = [] }
    | parent :: rest ->
        {
            Tree = zipper.Tree
            Focus = parent
            Path = rest
        }