module Proverb

let recite (input: string list): string list =
    let rec loop (items: string list) (acc: string list) =
        match items with
        | [] -> acc
        | head :: tail ->
            let nextItem = match tail with | [] -> "kingdom" | _ -> List.head tail
            let line = $"For want of a {head} the {nextItem} was lost."
            loop tail (acc @ [line])
    
    let proverbLines = loop input []
    proverbLines @ [ "And all for the want of a " + input.[0] + "." ]