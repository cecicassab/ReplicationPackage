module Proverb

let recite (input: string list): string list =
    let rec buildProverb lst acc =
        match lst with
        | [] -> acc
        | [x] -> (sprintf "And all for the want of a %s." x) :: acc
        | x :: xs -> (sprintf "For want of a %s the %s was lost." x (List.head xs)) :: buildProverb xs acc
    buildProverb input [] |> List.rev