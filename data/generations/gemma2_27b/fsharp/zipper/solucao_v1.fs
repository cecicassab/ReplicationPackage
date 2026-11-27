module Zipper

type BinaryTree<'a> =
    | Leaf
    | Node of value: 'a * left: BinaryTree<'a> * right: BinaryTree<'a>

type Zipper<'a> =
    {
        Tree: BinaryTree<'a>
        Focus: BinaryTree<'a>
        Path: BinaryTree<'a> list
    }

let rec from_tree (tree: BinaryTree<'a>) =
    match tree with
    | Leaf -> { Tree = tree; Focus = tree; Path = [] }
    | Node (_, left, right) ->
        let zipper = from_tree left
        { zipper with Focus = tree; Path = tree :: zipper.Path }

let to_tree (zipper: Zipper<'a>) =
    let rec buildTree path focus =
        match focus with
        | Leaf -> Leaf
        | Node (value, left, right) ->
            Node (value, buildTree (focus :: path) left, buildTree (focus :: path) right)
    buildTree [] zipper.Focus

let value (zipper: Zipper<'a>) =
    match zipper.Focus with
    | Leaf -> failwith "Focus is a leaf"
    | Node (value, _, _) -> value

let prev (zipper: Zipper<'a>) =
    match zipper.Path with
    | [] -> zipper // No previous node
    | parent :: path ->
        let rec findLeftmostChild parent =
            match parent with
            | Leaf -> Leaf
            | Node (_, left, right) ->
                match left with
                | Leaf -> parent
                | _ -> findLeftmostChild left
        let newFocus = findLeftmostChild parent
        { zipper with Focus = newFocus; Path = parent :: path }

let next (zipper: Zipper<'a>) =
    match zipper.Path with
    | [] -> zipper // No next node
    | parent :: path ->
        let rec findRightmostChild parent =
            match parent with
            | Leaf -> Leaf
            | Node (_, _, right) ->
                match right with
                | Leaf -> parent
                | _ -> findRightmostChild right
        let newFocus = findRightmostChild parent
        { zipper with Focus = newFocus; Path = parent :: path }

let up (zipper: Zipper<'a>) =
    match zipper.Path with
    | [] -> zipper // Already at the root
    | parent :: path -> { zipper with Focus = parent; Path = path }

let set_value newValue (zipper: Zipper<'a>) =
    match zipper.Focus with
    | Leaf -> failwith "Focus is a leaf"
    | Node (_, _, _) -> { zipper with Focus = Node (newValue, (match zipper.Focus with | Node (_, left, right) -> left), (match zipper.Focus with | Node (_, left, right) -> right)) }

let insertBefore newTree (zipper: Zipper<'a>) =
    match zipper.Focus with
    | Leaf -> failwith "Focus is a leaf"
    | Node (_, _, _) ->
        let newPath = zipper.Focus :: zipper.Path
        { zipper with Focus = newTree; Path = newPath }

let insertAfter newTree (zipper: Zipper<'a>) =
    match zipper.Focus with
    | Leaf -> failwith "Focus is a leaf"
    | Node (_, _, _) ->
        let newPath = zipper.Focus :: zipper.Path
        { zipper with Focus = newTree; Path = newPath }

let delete (zipper: Zipper<'a>) =
    match zipper.Path with
    | [] -> { zipper with Focus = Leaf; Path = [] } // Deleting root
    | parent :: path ->
        let newFocus =
            match parent with
            | Leaf -> failwith "Parent is a leaf"
            | Node (_, left, right) ->
                if zipper.Focus = left then right
                else left
        { zipper with Focus = newFocus; Path = path }