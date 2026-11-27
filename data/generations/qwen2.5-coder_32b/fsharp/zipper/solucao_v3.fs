module Zipper

type Tree<'a> =
    | Node of 'a * Tree<'a> list

type Zipper<'a> = {
    Focus: Tree<'a>
    Parents: (Tree<'a> list * Tree<'a> list) list
}

let rec from_tree tree =
    { Focus = tree; Parents = [] }

let rec to_tree zipper =
    match zipper.Parents with
    | [] -> zipper.Focus
    | (leftSiblings, rightSiblings) :: parentZippers ->
        let newFocus = Node(match zipper.Focus with Node(v, _) -> v, leftSiblings @ rightSiblings)
        to_tree { Focus = newFocus; Parents = parentZippers }

let value zipper =
    match zipper.Focus with
    | Node(v, _) -> v

let prev zipper =
    match zipper.Parents with
    | [] -> None
    | (leftSiblings, rightSiblings) :: parentZippers ->
        match leftSiblings with
        | [] -> None
        | prevSibling :: rest ->
            let newLeftSiblings = rest
            let newRightSiblings = zipper.Focus :: rightSiblings
            Some { Focus = prevSibling; Parents = (newLeftSiblings, newRightSiblings) :: parentZippers }

let next zipper =
    match zipper.Parents with
    | [] -> None
    | (leftSiblings, rightSiblings) :: parentZippers ->
        match rightSiblings with
        | [] -> None
        | nextSibling :: rest ->
            let newLeftSiblings = zipper.Focus :: leftSiblings
            let newRightSiblings = rest
            Some { Focus = nextSibling; Parents = (newLeftSiblings, newRightSiblings) :: parentZippers }

let up zipper =
    match zipper.Parents with
    | [] -> None
    | (leftSiblings, rightSiblings) :: parentZippers ->
        let newFocus = Node(match zipper.Focus with Node(v, _) -> v, leftSiblings @ rightSiblings)
        Some { Focus = newFocus; Parents = parentZippers }

let set_value newValue zipper =
    match zipper.Focus with
    | Node(_, children) -> { Focus = Node(newValue, children); Parents = zipper.Parents }

let insert_before newTree zipper =
    match zipper.Parents with
    | [] -> zipper
    | (leftSiblings, rightSiblings) :: parentZippers ->
        let newLeftSiblings = leftSiblings @ [newTree]
        { Focus = zipper.Focus; Parents = (newLeftSiblings, rightSiblings) :: parentZippers }

let insert_after newTree zipper =
    match zipper.Parents with
    | [] -> zipper
    | (leftSiblings, rightSiblings) :: parentZippers ->
        let newRightSiblings = newTree :: rightSiblings
        { Focus = zipper.Focus; Parents = (leftSiblings, newRightSiblings) :: parentZippers }

let delete zipper =
    match zipper.Parents with
    | [] -> from_tree (Node(unbox 0, [])) // Assuming 'a can be unboxed to 0, adjust as necessary
    | (leftSiblings, rightSiblings) :: parentZippers ->
        match rightSiblings with
        | nextSibling :: rest ->
            { Focus = nextSibling; Parents = (leftSiblings, rest) :: parentZippers }
        | [] ->
            match leftSiblings with
            | lastSibling :: rest ->
                { Focus = lastSibling; Parents = (rest, []) :: parentZippers }
            | [] ->
                match parentZippers with
                | [] -> from_tree (Node(unbox 0, [])) // Assuming 'a can be unboxed to 0, adjust as necessary
                | _ -> up zipper |> Option.get