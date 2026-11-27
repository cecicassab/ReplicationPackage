module Proverb

let recite (input: string list): string list =
    if List.isEmpty input then
        []
    else
        let pairs = List.zip input (List.tail input)
        let lines = 
            pairs 
            |> List.map (fun (current, next) -> 
                sprintf "For want of a %s the %s was lost." current next)
        let lastLine = 
            sprintf "And all for the want of a %s." (List.head input)
        lines @ [lastLine]