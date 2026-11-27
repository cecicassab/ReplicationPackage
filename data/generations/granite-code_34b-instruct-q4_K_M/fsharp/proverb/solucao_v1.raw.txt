module Proverb

let recite (input: string list): string list =
    let buildProverb (input: string list) (proverb: string list) (index: int) =
        match input with
        | [] -> proverb
        | _ ->
            let first = input.[0]
            let rest = input.[1..]
            let proverb' =
                match index with
                | 0 -> []
                | _ ->
                    let line = sprintf "For want of a %s the %s was lost." first rest.[0]
                    [line]
            buildProverb rest (proverb' @ proverb) (index + 1)
    let proverb = buildProverb input [] 0
    let last =
        match input with
        | [] -> []
        | _ ->
            let first = input.[0]
            let last = sprintf "And all for the want of a %s." first
            [last]
    proverb @ last