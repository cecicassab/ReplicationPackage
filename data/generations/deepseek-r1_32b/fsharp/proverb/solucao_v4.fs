module Proverb

let recite (input: string list): string list =
    if input.IsEmpty then
        []
    else
        let lines = 
            [for i in 0..input.Length - 2 do
                let current = input[i]
                let next = input[i + 1]
                yield $"For want of a {current} the {next} was lost."]
        let finalLine = $"And all for the want of a {input[0]}."
        lines @ [finalLine]