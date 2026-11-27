module Transpose

let transpose input =
    input
    |> Seq.map Seq.toList
    |> Seq.toList
    |> List.fold (fun acc row ->
        List.zip acc row
        |> List.map (fun (a, b) -> a @ [b])
        |> List.append [List.replicate (List.length row) ' ']
        |> List.map (fun l -> l @ [' '])
        |> List.map (List.rev >> List.skipWhile ((=) ' ') >> List.rev)
    ) (List.replicate (List.length (Seq.head input)) [])
    |> List.map (List.rev >> List.skipWhile ((=) ' ') >> List.rev)
    |> List.map (fun l -> new string(l |> Seq.toArray))