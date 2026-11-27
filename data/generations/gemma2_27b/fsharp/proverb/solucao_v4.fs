module Proverb

let recite (input: string list): string list =
    let rec loop acc = function
        | [] -> acc
        | [last] -> acc @ [$"For want of a {last} the kingdom was lost."]
        | head :: tail -> loop (acc @ [$"For want of a {head} the {List.head tail} was lost."]) tail
    loop [] input @ [ "And all for the want of a " + input.[0] + "." ]