module Proverb

let recite (input: string list): string list =
    let rec buildLines items =
        match items with
        | [] | [_] -> []
        | x :: y :: rest -> 
            let line = sprintf "For want of a %s the %s was lost." x y
            line :: buildLines (y :: rest)
    let finalLine = 
        match input with
        | [] -> []
        | x :: _ -> [sprintf "And all for the want of a %s." x]
    buildLines input @ finalLine