module Zipper

type Zipper<'a> = {
    Value: 'a
    Children: Zipper<'a> list
}

let from_tree (tree: 'a) =
    { Value = tree; Children = [] }

let to_tree (zipper: Zipper<'a>) =
    zipper.Value

let value (zipper: Zipper<'a>) =
    zipper.Value

let prev (zipper: Zipper<'a>) =
    match zipper.Children with
    | [] -> None
    | x::xs -> Some x

let next (zipper: Zipper<'a>) =
    match zipper.Children with
    | [] -> None
    | _::xs -> Some xs

let up (zipper: Zipper<'a>) =
    match zipper.Children with
    | [] -> None
    | _ -> Some zipper

let set_value (value: 'a) (zipper: Zipper<'a>) =
    { zipper with Value = value }

let insert_before (subtree: Zipper<'a>) (zipper: Zipper<'a>) =
    { zipper with Children = subtree::zipper.Children }

let insert_after (subtree: Zipper<'a>) (zipper: Zipper<'a>) =
    { zipper with Children = zipper.Children@[subtree] }

let delete (zipper: Zipper<'a>) =
    match zipper.Children with
    | [] -> None
    | _ -> Some zipper