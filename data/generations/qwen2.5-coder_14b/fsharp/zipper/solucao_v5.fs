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
    | (parent, index) :: path ->
        if index = 0 then None
        else
            let new_focus = parent.children.[index - 1]
            Some { tree = zipper.tree; focus = new_focus; path = (parent, index - 1) :: path }

let next (zipper: Zipper<'a>): Zipper<'a> option =
    match zipper.path with
    | [] -> None
    | (parent, index) :: path ->
        if index + 1 >= parent.children.Length then None
        else
            let new_focus = parent.children.[index + 1]
            Some { tree = zipper.tree; focus = new_focus; path = (parent, index + 1) :: path }

let up (zipper: Zipper<'a>): Zipper<'a> option =
    match zipper.path with
    | [] -> None
    | (parent, index) :: path ->
        Some { tree = zipper.tree; focus = parent; path = path }

let set_value (new_value: 'a) (zipper: Zipper<'a>): Zipper<'a> =
    { zipper with focus = { zipper.focus with value = new_value } }

let insert_before (new_subtree: Tree<'a>) (zipper: Zipper<'a>): Zipper<'a> =
    match zipper.path with
    | [] -> zipper
    | (parent, index) :: path ->
        let new_children =
            parent.children
            |> List.mapi (fun i child -> if i = index then new_subtree :: child :: [] else child)
        let new_focus = new_subtree
        { tree = zipper.tree; focus = new_focus; path = (parent, index + 1) :: path }

let insert_after (new_subtree: Tree<'a>) (zipper: Zipper<'a>): Zipper<'a> =
    match zipper.path with
    | [] -> zipper
    | (parent, index) :: path ->
        let new_children =
            parent.children
            |> List.mapi (fun i child -> if i = index then child :: new_subtree :: [] else child)
        let new_focus = new_subtree
        { tree = zipper.tree; focus = new_focus; path = (parent, index + 2) :: path }

let delete (zipper: Zipper<'a>): Zipper<'a> option =
    match zipper.path with
    | [] -> None
    | (parent, index) :: path ->
        let new_children =
            parent.children
            |> List.mapi (fun i child -> if i <> index then child else [])
            |> List.filter (fun child -> child <> [])
        let new_focus =
            if index + 1 < new_children.Length then new_children.[index + 1]
            elif index > 0 then new_children.[index - 1]
            else parent
        Some { tree = zipper.tree; focus = new_focus; path = path }