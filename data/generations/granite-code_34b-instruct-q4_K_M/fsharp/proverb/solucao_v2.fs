module Proverb

let recite (input: string list): string list =
    let buildProverb (lines: string list) (item: string) =
        match lines with
        | [] -> sprintf "For want of a %s the %s was lost." item item :: lines
        | _ -> sprintf "For want of a %s the %s was lost." item item :: sprintf "And all for the want of a %s." item :: lines

    let rec buildVerses (verses: string list) (items: string list) =
        match items with
        | [] -> verses
        | _ -> buildVerses (buildProverb verses items.Head) items.Tail

    buildVerses [] input