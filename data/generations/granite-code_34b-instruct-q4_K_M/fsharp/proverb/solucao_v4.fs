module Proverb

let recite (input: string list): string list =
    let buildProverb (input: string list) (proverb: string list) (index: int) =
        match input with
        | [] -> proverb
        | _ ->
            let nextIndex = index + 1
            let nextProverb =
                match input.Length - 1 = index with
                | true ->
                    [sprintf "And all for the want of a %s." input.Head]
                | false ->
                    [sprintf "For want of a %s the %s was lost." input.Head input.[nextIndex]]
            buildProverb input (proverb @ nextProverb) nextIndex
    buildProverb input [] 0