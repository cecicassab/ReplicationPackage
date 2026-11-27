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

let rec from_tree (tree: BinaryTree<'a>) =
    match tree with
    | Empty -> { Tree = tree; Focus = tree; Path = [] }
    | Node (value, left, right) ->
        let zipper = from_tree left
        { Tree = tree; Focus = tree; Path = zipper.Focus :: zipper.Path }

let to_tree (zipper: Zipper<'a>) = zipper.Tree

let value (zipper: Zipper<'a>) =
    match zipper.Focus with
    | Node (value, _, _) -> value
    | Empty -> failwith "Focus is empty"

let prev (zipper: Zipper<'a>) =
    match zipper.Path with
    | parent :: rest ->
        let newFocus =
            match parent with
            | Node (_, left, _) when left = zipper.Focus -> left
            | _ -> failwith "No previous sibling"
        { Tree = zipper.Tree; Focus = newFocus; Path = parent :: rest }
    | _ -> failwith "Focus is already at the root"

let next (zipper: Zipper<'a>) =
    match zipper.Path with
    | parent :: rest ->
        let newFocus =
            match parent with
            | Node (_, _, right) when right = zipper.Focus -> right
            | _ -> failwith "No next sibling"
        { Tree = zipper.Tree; Focus = newFocus; Path = parent :: rest }
    | _ -> failwith "Focus is already at the root"

let up (zipper: Zipper<'a>) =
    match zipper.Path with
    | parent :: rest -> { Tree = zipper.Tree; Focus = parent; Path = rest }
    | _ -> failwith "Focus is already at the root"

let set_value newValue (zipper: Zipper<'a>) =
    match zipper.Focus with
    | Node (_, _, _) -> { zipper with Focus = Node (newValue, (match zipper.Focus with Node (_, left, right) -> left), (match zipper.Focus with Node (_, left, right) -> right)) }
    | Empty -> failwith "Focus is empty"

let insert_before newTree (zipper: Zipper<'a>) =
    match zipper.Path with
    | parent :: rest ->
        let newFocus = newTree
        { zipper with Focus = newFocus; Path = newTree :: parent :: rest }
    | _ -> failwith "Focus is already at the root"

let insert_after newTree (zipper: Zipper<'a>) =
    match zipper.Path with
    | parent :: rest ->
        let newFocus = newTree
        { zipper with Focus = newFocus; Path = newTree :: parent :: rest }
    | _ -> failwith "Focus is already at the root"

let delete (zipper: Zipper<'a>) =
    match zipper.Path with
    | parent :: rest ->
        let newFocus =
            match parent with
            | Node (_, left, right) when left = zipper.Focus -> right
            | Node (_, left, right) when right = zipper.Focus -> left
            | _ -> failwith "Invalid path"
        { zipper with Focus = newFocus; Path = parent :: rest }
    | _ -> { zipper with Focus = Empty; Path = [] }