module Zipper

type 'a tree =
    | Node of 'a * 'a tree list

type 'a zipper =
    | Zipper of 'a tree * 'a tree list * 'a tree list

let from_tree (tree: 'a tree) : 'a zipper =
    Zipper(tree, [], [])

let to_tree (Zipper(tree, _, _)) : 'a tree =
    tree

let value (Zipper(value, _, _)) : 'a =
    value

let prev (Zipper(value, prev, next)) : 'a zipper option =
    match prev with
    | [] -> None
    | prev_head :: prev_tail ->
        Some(Zipper(prev_head, prev_tail, [Zipper(value, [], next)]))

let next (Zipper(value, prev, next)) : 'a zipper option =
    match next with
    | [] -> None
    | next_head :: next_tail ->
        Some(Zipper(next_head, [Zipper(value, prev, [])], next_tail))

let up (Zipper(value, prev, next)) : 'a zipper option =
    match prev with
    | [] -> None
    | prev_head :: prev_tail ->
        Some(Zipper(prev_head, prev_tail, [Zipper(value, [], next)]))

let set_value (new_value: 'a) (Zipper(_, prev, next)) : 'a zipper =
    Zipper(new_value, prev, next)

let insert_before (new_tree: 'a tree) (Zipper(value, prev, next)) : 'a zipper =
    Zipper(value, new_tree :: prev, next)

let insert_after (new_tree: 'a tree) (Zipper(value, prev, next)) : 'a zipper =
    Zipper(value, prev, new_tree :: next)

let delete (Zipper(_, prev, next)) : 'a zipper option =
    match prev with
    | [] ->
        match next with
        | [] -> None
        | next_head :: next_tail -> Some(Zipper(next_head, [], next_tail))
    | prev_head :: prev_tail ->
        Some(Zipper(prev_head, prev_tail, next))