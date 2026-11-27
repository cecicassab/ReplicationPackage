module Proverb

let recite (input: string list): string list = 
    if List.isEmpty input then []
    else
        let pairs = List.zip input (List.tail input)
        let linesFromPairs = pairs |> List.map (fun (a, b) -> sprintf "For want of a %s the %s was lost." a b)
        let finalLine = sprintf "And all for the want of a %s." (List.head input)
        linesFromPairs @ [finalLine]