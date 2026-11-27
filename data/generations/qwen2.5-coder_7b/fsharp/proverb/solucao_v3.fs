module Proverb

let recite (input: string list): string list =
    let rec buildProverb acc = function
        | [] -> acc
        | x::y::xs -> buildProverb (acc @ [sprintf "For want of a %s the %s was lost." x y]) (y::xs)
        | _ -> acc
    buildProverb ["And all for the want of a " + input.[0] + "."] input