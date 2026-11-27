module Pov

type Tree = Node of int * Tree list

let pov (n: int) (tree: Tree) =
    let rec findNode n (Node (x, xs)) =
        if x = n then Some(Node (x, xs))
        else
            xs
            |> List.map (findNode n)
            |> List.filter (fun x -> x.IsSome)
            |> List.tryHead

    match findNode n tree with
    | Some(Node (x, xs)) -> Node (x, xs)
    | None -> failwith "Node not found"