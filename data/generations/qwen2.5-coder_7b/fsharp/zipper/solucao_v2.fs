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

let prev (Zipper(Node(_, prev), [], _)) : 'a zipper option =
    match prev with
    | [] -> None
    | x::xs -> Some(Zipper(x, xs, [Node(value, prev)]))

let next (Zipper(Node(_, _, next), [], _)) : 'a zipper option =
    match next with
    | [] -> None
    | x::xs -> Some(Zipper(x, [Node(value, prev)], xs))

let up (Zipper(Node(_, prev), [], next)) : 'a zipper option =
    match prev with
    | [] -> None
    | x::xs -> Some(Zipper(x, xs, [Node(value, prev)] @ next))

let set_value (new_value: 'a) (Zipper(Node(_, prev), [], next)) : 'a zipper =
    Zipper(Node(new_value, prev), [], next)

let insert_before (new_tree: 'a tree) (Zipper(Node(value, prev), [], next)) : 'a zipper =
    Zipper(new_tree, prev, [Node(value, prev)] @ next)

let insert_after (new_tree: 'a tree) (Zipper(Node(value, prev), [], next)) : 'a zipper =
    Zipper(new_tree, [Node(value, prev)], next)

let delete (Zipper(Node(_, prev, next), [], _)) : 'a zipper option =
    match prev with
    | [] -> match next with
            | [] -> None
            | x::xs -> Some(Zipper(x, [], xs))
    | x::xs -> Some(Zipper(x, xs, next))