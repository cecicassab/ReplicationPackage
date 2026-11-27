module Proverb

let recite (input: string list): string list =
    let rec buildLines items =
        match items with
        | [] | [_] -> []
        | x :: y :: rest -> 
            $"For want of a {x} the {y} was lost." :: buildLines (y :: rest)
    let finalLine = 
        match input with
        | [] -> []
        | x :: _ -> [ $"And all for the want of a {x}." ]
    buildLines input @ finalLine