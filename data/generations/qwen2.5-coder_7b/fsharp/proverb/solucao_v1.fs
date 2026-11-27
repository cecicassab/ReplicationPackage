module Proverb

let recite (input: string list): string list =
    let rec buildProverb acc = function
        | [] -> acc
        | [last] -> acc @ [sprintf "And all for the want of a %s." last]
        | head :: tail -> buildProverb (acc @ [sprintf "For want of a %s the %s was lost." head tail]) tail
    buildProverb [] input