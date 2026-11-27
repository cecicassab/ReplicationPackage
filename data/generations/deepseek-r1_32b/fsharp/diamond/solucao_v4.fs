module Diamond

let make letter = 
    let c = Char.ToUpper(letter)
    let position = (c - 'A') + 1
    let rows = 2 * position - 1
    let max_level = position - 1
    let diamond = 
        [ for i in 0 .. rows-1 do
            let level = min i (rows - 1 - i)
            let letter = char (65 + level)
            let letters_part = 
                if level = 0 then
                    string letter
                else
                    string letter + (String.replicate (2*level -1) ' ') + string letter
            let leading_spaces = max_level - level
            let row = 
                (String.replicate leading_spaces ' ') 
                + letters_part 
                + (String.replicate leading_spaces ' ')
            yield row ]
    diamond |> String.concat "\n"