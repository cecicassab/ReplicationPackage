module Proverb

let recite (input: string list): string list =
    let rec buildProverb acc = function
        | [] -> acc
        | [x] -> acc @ [sprintf "And all for the want of a %s." x]
        | x :: y :: xs -> buildProverb (acc @ [sprintf "For want of a %s the %s was lost." x y]) (y :: xs)
    buildProverb [] input