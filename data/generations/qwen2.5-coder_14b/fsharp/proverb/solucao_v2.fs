module Proverb

let recite (input: string list): string list =
    let rec buildProverb acc = function
        | [] -> List.rev acc
        | [x] -> List.rev (sprintf "And all for the want of a %s." x :: acc)
        | x :: xs -> buildProverb (sprintf "For want of a %s the %s was lost." x (List.head xs) :: acc) xs
    buildProverb [] input