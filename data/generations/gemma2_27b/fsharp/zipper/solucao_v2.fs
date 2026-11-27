module Zipper

type BinaryTree<'a> = 
    | Leaf
    | Node of value: 'a * left: BinaryTree<'a> * right: BinaryTree<'a>

type Zipper<'a> = 
    {
        Focus: 'a
        Path: BinaryTree<'a> list
    }

let rec from_tree tree =
    match tree with
    | Leaf -> { Focus = failwith "Cannot create zipper from empty tree"; Path = [] }
    | Node (value, left, right) -> { Focus = value; Path = [tree] }

let to_tree (zipper: Zipper<'a>) =
    let rec buildTree path focus =
        match path with
        | [] -> Leaf
        | head::tail ->
            match head with
            | Node (_, left, right) -> Node (focus, buildTree tail left, buildTree tail right)
            | _ -> failwith "Invalid zipper path"
    buildTree zipper.Path zipper.Focus

let value (zipper: Zipper<'a>) =
    zipper.Focus

let prev (zipper: Zipper<'a>) =
    let rec findPrev path =
        match path with
        | [] -> failwith "No previous node"
        | head::tail ->
            match head with
            | Node (_, left, right) ->
                if right = Leaf then
                    findPrev tail
                else
                    { Focus = value (from_tree right); Path = head::tail }
            | _ -> failwith "Invalid zipper path"
    findPrev zipper.Path

let next (zipper: Zipper<'a>) =
    let rec findNext path =
        match path with
        | [] -> failwith "No next node"
        | head::tail ->
            match head with
            | Node (_, left, right) ->
                if left = Leaf then
                    findNext tail
                else
                    { Focus = value (from_tree left); Path = head::tail }
            | _ -> failwith "Invalid zipper path"
    findNext zipper.Path

let up (zipper: Zipper<'a>) =
    match zipper.Path with
    | [] -> failwith "Already at root"
    | head::tail ->
        { Focus = head |> function Node (v, _, _) -> v; _ -> failwith "Invalid zipper path"; Path = tail }

let set_value newValue (zipper: Zipper<'a>) =
    { zipper with Focus = newValue }

let insertBefore newTree (zipper: Zipper<'a>) =
    let rec insertBefore' path =
        match path with
        | [] -> failwith "Cannot insert before root"
        | head::tail ->
            match head with
            | Node (_, left, right) ->
                { Focus = zipper.Focus; Path = Node (zipper.Focus, newTree, right)::tail }
            | _ -> failwith "Invalid zipper path"
    insertBefore' zipper.Path

let insertAfter newTree (zipper: Zipper<'a>) =
    let rec insertAfter' path =
        match path with
        | [] -> failwith "Cannot insert after root"
        | head::tail ->
            match head with
            | Node (_, left, right) ->
                { Focus = zipper.Focus; Path = Node (zipper.Focus, left, newTree)::tail }
            | _ -> failwith "Invalid zipper path"
    insertAfter' zipper.Path

let delete (zipper: Zipper<'a>) =
    let rec delete' path =
        match path with
        | [] -> failwith "Cannot delete root"
        | head::tail ->
            match head with
            | Node (_, left, right) ->
                match tail with
                | [] -> { Focus = value (from_tree left); Path = [] }
                | parent::rest ->
                    { Focus = value (from_tree left); Path = parent::rest }
            | _ -> failwith "Invalid zipper path"
    delete' zipper.Path