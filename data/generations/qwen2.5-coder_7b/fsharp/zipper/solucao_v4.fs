module Zipper

type 'a tree =
    | Node of 'a * 'a tree list

type 'a zipper =
    | Zipper of 'a tree * 'a tree list * 'a tree list

let from_tree (tree: 'a tree) : 'a zipper =
    Zipper(tree, [], [])

let to_tree (Zipper(tree, _, _)) : 'a tree =
    tree

let value (Zipper(Node(value, _), _, _)) : 'a =
    value

let prev (Zipper(Node(_, prev), _, _)) : 'a zipper option =
    match prev with
    | [] -> None
    | x::xs -> Some(Zipper(x, xs, []))

let next (Zipper(Node(_, _, next)) : 'a zipper) : 'a zipper option =
    match next with
    | [] -> None
    | x::xs -> Some(Zipper(x, [], xs))

let up (Zipper(Node(_, prev, next), parent, _)) : 'a zipper option =
    match parent with
    | [] -> None
    | x::xs -> Some(Zipper(x, xs, [Zipper(Node(value, prev, next), [], [])]))

let set_value (new_value: 'a) (Zipper(Node(_, prev, next), _, _)) : 'a zipper =
    Zipper(Node(new_value, prev, next), [], [])

let insert_before (new_tree: 'a tree) (Zipper(Node(value, prev, next), _, _)) : 'a zipper =
    Zipper(new_tree, prev, [Zipper(Node(value, [], []), [], next)])

let insert_after (new_tree: 'a tree) (Zipper(Node(value, prev, next), _, _)) : 'a zipper =
    Zipper(new_tree, [], next @ [Zipper(Node(value, prev, []), [], [])])

let delete (Zipper(Node(_, prev, next), _, _)) : 'a zipper option =
    match prev with
    | [] -> match next with
            | [] -> None
            | x::xs -> Some(Zipper(x, [], xs))
    | x::xs -> Some(Zipper(x, xs, next))