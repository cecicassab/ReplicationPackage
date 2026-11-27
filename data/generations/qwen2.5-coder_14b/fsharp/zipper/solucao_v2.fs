module Zipper

type Tree<'a> =
    { value: 'a
      children: Tree<'a> list }

type Zipper<'a> =
    { tree: Tree<'a>
      path: (Tree<'a> * int) list }

let from_tree (tree: Tree<'a>): Zipper<'a> =
    { tree = tree; path = [] }

let to_tree (zipper: Zipper<'a>): Tree<'a> =
    zipper.tree

let value (zipper: Zipper<'a>): 'a =
    zipper.tree.value

let prev (zipper: Zipper<'a>): Zipper<'a> option =
    match zipper.path with
    | [] -> None
    | (parent, index) :: rest ->
        if index = 0 then None
        else
            let new_index = index - 1
            let new_tree = { parent with children = List.item new_index parent.children }
            Some { tree = new_tree; path = (parent, new_index) :: rest }

let next (zipper: Zipper<'a>): Zipper<'a> option =
    match zipper.path with
    | [] -> None
    | (parent, index) :: rest ->
        if index + 1 >= List.length parent.children then None
        else
            let new_index = index + 1
            let new_tree = { parent with children = List.item new_index parent.children }
            Some { tree = new_tree; path = (parent, new_index) :: rest }

let up (zipper: Zipper<'a>): Zipper<'a> option =
    match zipper.path with
    | [] -> None
    | (parent, index) :: rest ->
        Some { tree = parent; path = rest }

let set_value (value: 'a) (zipper: Zipper<'a>): Zipper<'a> =
    { zipper with tree = { zipper.tree with value = value } }

let insert_before (new_tree: Tree<'a>) (zipper: Zipper<'a>): Zipper<'a> =
    match zipper.path with
    | [] -> zipper
    | (parent, index) :: rest ->
        let new_children = List.mapi (fun i child -> if i = index then new_tree else child) parent.children
        let new_tree = { parent with children = new_children }
        { tree = new_tree; path = (parent, index + 1) :: rest }

let insert_after (new_tree: Tree<'a>) (zipper: Zipper<'a>): Zipper<'a> =
    match zipper.path with
    | [] -> zipper
    | (parent, index) :: rest ->
        let new_children = List.mapi (fun i child -> if i = index then child else new_tree) parent.children
        let new_tree = { parent with children = new_children }
        { tree = new_tree; path = (parent, index + 1) :: rest }

let delete (zipper: Zipper<'a>): Zipper<'a> option =
    match zipper.path with
    | [] -> None
    | (parent, index) :: rest ->
        let new_children = List.mapi (fun i child -> if i <> index then child else List.head parent.children) parent.children
        let new_tree = { parent with children = new_children }
        Some { tree = new_tree; path = rest }