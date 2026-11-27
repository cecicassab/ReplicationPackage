module Zipper

type Tree<'a> =
    { value: 'a
      children: Tree<'a> list }

type Zipper<'a> =
    { tree: Tree<'a>
      focus: Tree<'a>
      path: (Tree<'a> * int) list }

let from_tree (tree: Tree<'a>): Zipper<'a> =
    { tree = tree
      focus = tree
      path = [] }

let to_tree (zipper: Zipper<'a>): Tree<'a> =
    zipper.tree

let value (zipper: Zipper<'a>): 'a =
    zipper.focus.value

let prev (zipper: Zipper<'a>): Zipper<'a> option =
    match zipper.path with
    | [] -> None
    | (parent, index) :: rest ->
        if index = 0 then None
        else
            let new_focus = parent.children.[index - 1]
            Some { tree = zipper.tree; focus = new_focus; path = (parent, index - 1) :: rest }

let next (zipper: Zipper<'a>): Zipper<'a> option =
    match zipper.path with
    | [] -> None
    | (parent, index) :: rest ->
        if index >= parent.children.Length - 1 then None
        else
            let new_focus = parent.children.[index + 1]
            Some { tree = zipper.tree; focus = new_focus; path = (parent, index + 1) :: rest }

let up (zipper: Zipper<'a>): Zipper<'a> option =
    match zipper.path with
    | [] -> None
    | (parent, index) :: rest ->
        Some { tree = zipper.tree; focus = parent; path = rest }

let set_value (new_value: 'a) (zipper: Zipper<'a>): Zipper<'a> =
    { zipper with focus = { zipper.focus with value = new_value } }

let insert_before (new_subtree: Tree<'a>) (zipper: Zipper<'a>): Zipper<'a> =
    match zipper.path with
    | [] -> zipper
    | (parent, index) :: rest ->
        let new_children =
            parent.children
            |> List.mapi (fun i child -> if i = index then new_subtree :: child :: [] else [child])
            |> List.concat
        let new_parent = { parent with children = new_children }
        { tree = zipper.tree; focus = new_subtree; path = (new_parent, index) :: rest }

let insert_after (new_subtree: Tree<'a>) (zipper: Zipper<'a>): Zipper<'a> =
    match zipper.path with
    | [] -> zipper
    | (parent, index) :: rest ->
        let new_children =
            parent.children
            |> List.mapi (fun i child -> if i = index then child :: new_subtree :: [] else [child])
            |> List.concat
        let new_parent = { parent with children = new_children }
        { tree = zipper.tree; focus = new_subtree; path = (new_parent, index + 1) :: rest }

let delete (zipper: Zipper<'a>): Zipper<'a> option =
    match zipper.path with
    | [] -> None
    | (parent, index) :: rest ->
        let new_children =
            parent.children
            |> List.mapi (fun i child -> if i <> index then Some child else None)
            |> List.choose id
        let new_parent = { parent with children = new_children }
        match new_children with
        | [] -> up zipper
        | _ ->
            let new_focus =
                if index < new_children.Length then new_children.[index]
                else new_children.[new_children.Length - 1]
            Some { tree = zipper.tree; focus = new_focus; path = (new_parent, index) :: rest }