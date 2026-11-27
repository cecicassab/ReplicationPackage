module Pov

type Tree =
    | Node of int * Tree list

let root (tree: Tree) =
    match tree with
    | Node (value, _) -> value

let parent (tree: Tree) (value: int) =
    match tree with
    | Node (n, children) when n = value -> None
    | Node (n, children) ->
        children
        |> List.tryFind (fun child ->
            match child with
            | Node (v, _) -> v = value)
        |> Option.map (fun child -> n)

let rec ancestors (tree: Tree) (value: int) =
    match tree with
    | Node (n, _) when n = value -> []
    | Node (n, children) ->
        children
        |> List.tryFind (fun child ->
            match child with
            | Node (v, _) -> v = value)
        |> Option.map (fun child -> n :: ancestors tree n)
        |> Option.defaultValue []

let rec descendants (tree: Tree) (value: int) =
    match tree with
    | Node (n, _) when n = value -> []
    | Node (n, children) ->
        children
        |> List.collect (fun child ->
            match child with
            | Node (v, _) -> v :: descendants tree v)

let rec siblings (tree: Tree) (value: int) =
    match tree with
    | Node (n, _) when n = value -> []
    | Node (n, children) ->
        children
        |> List.collect (fun child ->
            match child with
            | Node (v, _) -> if v = value then [] else [v])

let rec children (tree: Tree) (value: int) =
    match tree with
    | Node (n, _) when n = value -> []
    | Node (n, children) ->
        children
        |> List.collect (fun child ->
            match child with
            | Node (v, _) -> if v = value then [] else [v])

let rec path (tree: Tree) (source: int) (destination: int) =
    match tree with
    | Node (n, _) when n = source -> [source]
    | Node (n, children) ->
        children
        |> List.tryFind (fun child ->
            match child with
            | Node (v, _) -> v = source)
        |> Option.map (fun child -> n :: path tree source destination)
        |> Option.defaultValue []