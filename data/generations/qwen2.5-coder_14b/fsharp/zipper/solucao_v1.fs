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
    match List.rev zipper.path with
    | [] -> None
    | (parent, i) :: rest ->
        if i = 0 then None
        else
            let new_focus = parent.children.[i - 1]
            Some { zipper with focus = new_focus; path = (parent, i - 1) :: List.rev rest }

let next (zipper: Zipper<'a>): Zipper<'a> option =
    match List.rev zipper.path with
    | [] -> None
    | (parent, i) :: rest ->
        if i = List.length parent.children - 1 then None
        else
            let new_focus = parent.children.[i + 1]
            Some { zipper with focus = new_focus; path = (parent, i + 1) :: List.rev rest }

let up (zipper: Zipper<'a>): Zipper<'a> option =
    match zipper.path with
    | [] -> None
    | (parent, i) :: rest ->
        Some { zipper with focus = parent; path = rest }

let set_value (zipper: Zipper<'a>) (new_value: 'a): Zipper<'a> =
    { zipper with focus = { zipper.focus with value = new_value } }

let insert_before (zipper: Zipper<'a>) (new_subtree: Tree<'a>): Zipper<'a> =
    match List.rev zipper.path with
    | [] -> zipper
    | (parent, i) :: rest ->
        let new_children = List.insertAt i new_subtree parent.children
        let new_focus = new_subtree
        { zipper with focus = new_focus; path = (parent, i) :: List.rev rest }

let insert_after (zipper: Zipper<'a>) (new_subtree: Tree<'a>): Zipper<'a> =
    match List.rev zipper.path with
    | [] -> zipper
    | (parent, i) :: rest ->
        let new_children = List.insertAt (i + 1) new_subtree parent.children
        let new_focus = new_subtree
        { zipper with focus = new_focus; path = (parent, i + 1) :: List.rev rest }

let delete (zipper: Zipper<'a>): Zipper<'a> option =
    match List.rev zipper.path with
    | [] -> None
    | (parent, i) :: rest ->
        let new_children = List.removeAt i parent.children
        let new_focus =
            if i < List.length new_children then new_children.[i]
            else if i > 0 then new_children.[i - 1]
            else parent
        Some { zipper with focus = new_focus; path = rest }