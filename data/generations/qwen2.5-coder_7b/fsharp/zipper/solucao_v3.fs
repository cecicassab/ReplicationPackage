module Zipper

open System.Collections.Generic

type 'a Tree =
    | Node of 'a * 'a Tree list

type 'a Zipper =
    | Zipper of 'a Tree * 'a Tree list * 'a Tree list

let from_tree (tree: 'a Tree) : 'a Zipper =
    Zipper(tree, [], [])

let to_tree (Zipper(tree, _, _)) : 'a Tree =
    tree

let value (Zipper(Node(value, _), _, _)) : 'a =
    value

let prev (Zipper(Node(_, prev), parent, next)) : 'a Zipper option =
    match prev with
    | [] -> None
    | x::xs -> Some(Zipper(x, xs, [Node(value, prev); Node(value, next)]))

let next (Zipper(Node(_, prev), parent, next)) : 'a Zipper option =
    match next with
    | [] -> None
    | x::xs -> Some(Zipper(x, [Node(value, prev); Node(value, next)], xs))

let up (Zipper(Node(_, prev), parent, next)) : 'a Zipper option =
    match parent with
    | [] -> None
    | x::xs -> Some(Zipper(x, xs, [Node(value, prev); Node(value, next)]))

let set_value (new_value: 'a) (Zipper(_, prev, next)) : 'a Zipper =
    Zipper(Node(new_value, prev), prev, next)

let insert_before (new_tree: 'a Tree) (Zipper(Node(value, prev), parent, next)) : 'a Zipper =
    Zipper(new_tree, prev, [Node(value, prev); Node(value, next)])

let insert_after (new_tree: 'a Tree) (Zipper(Node(value, prev), parent, next)) : 'a Zipper =
    Zipper(new_tree, [Node(value, prev); Node(value, next)], next)

let delete (Zipper(Node(_, prev), parent, next)) : 'a Zipper option =
    match prev with
    | [] -> 
        match next with
        | [] -> 
            match parent with
            | [] -> None
            | x::xs -> Some(Zipper(x, xs, []))
        | x::xs -> Some(Zipper(x, xs, next))
    | x::xs -> Some(Zipper(x, xs, next))