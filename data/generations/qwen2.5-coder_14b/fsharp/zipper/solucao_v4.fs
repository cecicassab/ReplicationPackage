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
        else Some { tree = parent.children.[index - 1]; path = (parent, index - 1) :: rest }

let next (zipper: Zipper<'a>): Zipper<'a> option =
    match zipper.path with
    | [] -> None
    | (parent, index) :: rest ->
        if index >= parent.children.Length - 1 then None
        else Some { tree = parent.children.[index + 1]; path = (parent, index + 1) :: rest }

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
        let updated_children = 
            parent.children 
            |> List.mapi (fun i child -> if i = index then new_tree :: child :: List.skip 1 parent.children else child)
        let updated_parent = { parent with children = updated_children }
        { tree = updated_parent; path = (updated_parent, index + 1) :: rest }

let insert_after (new_tree: Tree<'a>) (zipper: Zipper<'a>): Zipper<'a> =
    match zipper.path with
    | [] -> zipper
    | (parent, index) :: rest ->
        let updated_children = 
            parent.children 
            |> List.mapi (fun i child -> if i = index then child :: new_tree :: List.skip 1 parent.children else child)
        let updated_parent = { parent with children = updated_children }
        { tree = updated_parent; path = (updated_parent, index + 1) :: rest }

let delete (zipper: Zipper<'a>): Zipper<'a> option =
    match zipper.path with
    | [] -> None
    | (parent, index) :: rest ->
        let updated_children = 
            parent.children 
            |> List.mapi (fun i child -> if i = index then List.skip 1 parent.children else child)
        let updated_parent = { parent with children = updated_children }
        match next zipper with
        | Some z -> Some z
        | None -> match prev zipper with
                  | Some z -> Some z
                  | None -> up { tree = updated_parent; path = rest }