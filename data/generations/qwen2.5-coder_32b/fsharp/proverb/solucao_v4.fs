module Proverb

let recite (input: string list): string list =
    let rec buildLines items =
        match items with
        | [] | [_] -> []
        | [x; y] -> [sprintf "For want of a %s the %s was lost." x y]
        | x::xs -> (sprintf "For want of a %s the %s was lost." x (List.head xs)) :: (buildLines xs)
    let finalLine = match input with | [] -> "" | x::xs -> sprintf "And all for the want of a %s." x
    (buildLines input) @ [finalLine]