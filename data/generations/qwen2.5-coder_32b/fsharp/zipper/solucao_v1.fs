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
    | (leftSiblings, rightSiblings) :: rest ->
        let newFocus = Node(match zipper.Focus with Node(v, _) -> v, List.rev leftSiblings @ rightSiblings)
        to_tree { Focus = newFocus; Parents = rest }

let value zipper =
    match zipper.Focus with
    | Node(v, _) -> v

let prev zipper =
    match zipper.Parents with
    | (leftSiblings, rightSiblings) :: rest ->
        match List.rev leftSiblings with
        | prevFocus :: restLeft ->
            let newLeftSiblings = List.rev restLeft
            { Focus = prevFocus; Parents = (newLeftSiblings, zipper.Focus :: rightSiblings) :: rest }
        | [] -> zipper
    | [] -> zipper

let next zipper =
    match zipper.Parents with
    | (leftSiblings, rightSiblings) :: rest ->
        match rightSiblings with
        | nextFocus :: restRight ->
            { Focus = nextFocus; Parents = (zipper.Focus :: leftSiblings, restRight) :: rest }
        | [] -> zipper
    | [] -> zipper

let up zipper =
    match zipper.Parents with
    | (leftSiblings, rightSiblings) :: rest ->
        let newFocus = Node(match zipper.Focus with Node(v, _) -> v, List.rev leftSiblings @ rightSiblings)
        { Focus = newFocus; Parents = rest }
    | [] -> zipper

let set_value newValue zipper =
    match zipper.Focus with
    | Node(_, children) -> { Focus = Node(newValue, children); Parents = zipper.Parents }

let insert_before newTree zipper =
    match zipper.Parents with
    | (leftSiblings, rightSiblings) :: rest ->
        { Focus = newTree; Parents = (leftSiblings, zipper.Focus :: rightSiblings) :: rest }
    | [] -> zipper

let insert_after newTree zipper =
    match zipper.Parents with
    | (leftSiblings, rightSiblings) :: rest ->
        { Focus = newTree; Parents = (zipper.Focus :: leftSiblings, rightSiblings) :: rest }
    | [] -> zipper

let delete zipper =
    match zipper.Parents with
    | (leftSiblings, rightSiblings) :: rest ->
        match rightSiblings with
        | nextFocus :: restRight ->
            { Focus = nextFocus; Parents = (leftSiblings, restRight) :: rest }
        | [] ->
            match List.rev leftSiblings with
            | prevFocus :: restLeft ->
                { Focus = prevFocus; Parents = (List.rev restLeft, rightSiblings) :: rest }
            | [] ->
                match rest with
                | [] -> from_tree (Node(unbox 0, [])) // Assuming 'a is unboxable, otherwise handle appropriately
                | _ -> up { Focus = Node(unbox 0, []); Parents = rest } // Assuming 'a is unboxable, otherwise handle appropriately
    | [] -> from_tree (Node(unbox 0, [])) // Assuming 'a is unboxable, otherwise handle appropriately