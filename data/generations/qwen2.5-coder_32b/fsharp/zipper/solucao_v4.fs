module Zipper

type Tree<'a> =
    | Node of 'a * Tree<'a> list

type Zipper<'a> =
    { Focus: Tree<'a>
      Path: (Tree<'a> list * Tree<'a> option * Tree<'a> list) list }

let from_tree (tree: Tree<'a>) : Zipper<'a> =
    { Focus = tree; Path = [] }

let to_tree (zipper: Zipper<'a>) : Tree<'a> =
    let rec rebuild path focus =
        match path with
        | [] -> focus
        | (before, parent, after) :: rest ->
            let newParent =
                match parent with
                | Some p -> Node(p, before @ (focus :: after))
                | None -> Node((), before @ (focus :: after))
            rebuild rest newParent
    rebuild zipper.Path zipper.Focus

let value (zipper: Zipper<'a>) : 'a =
    match zipper.Focus with
    | Node(v, _) -> v

let set_value (newValue: 'a) (zipper: Zipper<'a>) : Zipper<'a> =
    match zipper.Focus with
    | Node(_, children) -> { zipper with Focus = Node(newValue, children) }

let prev (zipper: Zipper<'a>) : Zipper<'a> option =
    match zipper.Path with
    | (before, parent, after) :: rest ->
        match List.rev before with
        | [] -> None
        | focus :: newBefore ->
            Some { Focus = focus; Path = (List.rev newBefore, parent, after :: before) :: rest }
    | [] -> None

let next (zipper: Zipper<'a>) : Zipper<'a> option =
    match zipper.Path with
    | (before, parent, after) :: rest ->
        match after with
        | [] -> None
        | focus :: newAfter ->
            Some { Focus = focus; Path = (before, parent, newAfter) :: rest }
    | [] -> None

let up (zipper: Zipper<'a>) : Zipper<'a> option =
    match zipper.Path with
    | (before, Some parent, after) :: rest ->
        Some { Focus = Node(parent, before @ (zipper.Focus :: after)); Path = rest }
    | _ -> None

let insert_before (newTree: Tree<'a>) (zipper: Zipper<'a>) : Zipper<'a> =
    match zipper.Path with
    | (before, parent, after) :: rest ->
        { Focus = newTree; Path = (before, parent, zipper.Focus :: after) :: rest }
    | [] -> { Focus = newTree; Path = [] }

let insert_after (newTree: Tree<'a>) (zipper: Zipper<'a>) : Zipper<'a> =
    match zipper.Path with
    | (before, parent, after) :: rest ->
        { Focus = newTree; Path = (zipper.Focus :: before, parent, after) :: rest }
    | [] -> { Focus = newTree; Path = [] }

let delete (zipper: Zipper<'a>) : Zipper<'a> option =
    match zipper.Path with
    | (before, parent, after) :: rest ->
        match after with
        | nextNode :: newAfter ->
            Some { Focus = nextNode; Path = (before, parent, newAfter) :: rest }
        | [] ->
            match List.rev before with
            | prevNode :: newBefore ->
                Some { Focus = prevNode; Path = (List.rev newBefore, parent, after) :: rest }
            | [] ->
                match parent with
                | Some p -> Some { Focus = Node(p, []); Path = rest }
                | None -> None
    | [] -> None