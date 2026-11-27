module Zipper

type Tree<'a> =
    | Node of 'a * Tree<'a> list

type Zipper<'a> =
    { Focus: Tree<'a>
      Path: (Tree<'a> list * Tree<'a> option * Tree<'a> list) list }

let rec from_tree tree =
    { Focus = tree; Path = [] }

let rec to_tree zipper =
    match zipper.Path with
    | [] -> zipper.Focus
    | (left, parent, right) :: rest ->
        let newFocus =
            match parent with
            | Some p -> Node(p, left @ (zipper.Focus :: right))
            | None -> Node((), left @ (zipper.Focus :: right))
        to_tree { Focus = newFocus; Path = rest }

let value zipper =
    match zipper.Focus with
    | Node(v, _) -> v

let prev zipper =
    match zipper.Path with
    | (left, parent, right) :: rest ->
        match left with
        | [] -> None
        | prevFocus :: newLeft ->
            let newFocus = List.last left
            Some { Focus = newFocus; Path = (newLeft, parent, zipper.Focus :: right) :: rest }
    | [] -> None

let next zipper =
    match zipper.Path with
    | (left, parent, right) :: rest ->
        match right with
        | [] -> None
        | nextFocus :: newRight ->
            Some { Focus = nextFocus; Path = (zipper.Focus :: left, parent, newRight) :: rest }
    | [] -> None

let up zipper =
    match zipper.Path with
    | (left, parent, right) :: rest ->
        let newFocus =
            match parent with
            | Some p -> Node(p, left @ (zipper.Focus :: right))
            | None -> Node((), left @ (zipper.Focus :: right))
        Some { Focus = newFocus; Path = rest }
    | [] -> None

let set_value newValue zipper =
    match zipper.Focus with
    | Node(_, children) -> { Focus = Node(newValue, children); Path = zipper.Path }

let insert_before subtree zipper =
    match zipper.Path with
    | (left, parent, right) :: rest ->
        { Focus = subtree; Path = (left, parent, zipper.Focus :: right) :: rest }
    | [] -> { Focus = subtree; Path = ([], None, [zipper.Focus]) :: rest }

let insert_after subtree zipper =
    match zipper.Path with
    | (left, parent, right) :: rest ->
        { Focus = subtree; Path = (zipper.Focus :: left, parent, right) :: rest }
    | [] -> { Focus = subtree; Path = ([zipper.Focus], None, []) :: rest }

let delete zipper =
    match zipper.Path with
    | (left, parent, right) :: rest ->
        match right with
        | nextFocus :: newRight ->
            { Focus = nextFocus; Path = rest }
        | [] ->
            match left with
            | prevFocus :: newLeft ->
                { Focus = prevFocus; Path = rest }
            | [] ->
                match parent with
                | Some p -> { Focus = Node(p, []); Path = rest }
                | None -> { Focus = Node((), []); Path = rest }
    | [] -> { Focus = Node((), []); Path = [] }