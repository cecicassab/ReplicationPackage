module Proverb

let recite (input: string list): string list =
    let buildProverb (input: string list) =
        let buildLine (index: int) (item: string) =
            match index with
            | 0 -> sprintf "For want of a %s the %s was lost." item input.[index + 1]
            | i when i = input.Length - 1 -> sprintf "And all for the want of a %s." item
            | _ -> sprintf "For want of a %s the %s was lost." item input.[index + 1]
        input
        |> List.mapi buildLine
    buildProverb input