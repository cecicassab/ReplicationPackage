module Transpose

let transpose input =
    input
    |> List.map (fun line -> line.ToCharArray())
    |> List.fold (fun acc line ->
        List.mapi (fun i col -> 
            if i < List.length acc then
                acc.[i] <- acc.[i] + line.[i]
            else
                acc <- acc @ [line.[i]]
        ) line
    ) (List.replicate (List.length (List.head input)) "")
    |> List.map (fun col -> new string(col.ToCharArray()))