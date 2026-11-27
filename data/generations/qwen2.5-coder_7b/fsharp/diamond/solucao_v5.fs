module Diamond

let make letter =
    let letterCount = int letter - int 'A'
    let rows = 
        [ for i in 0 .. letterCount do
            let spaces = String.replicate (letterCount - abs (i - letterCount)) " "
            let chars = String.replicate (2 * abs (i - letterCount) + 1) (char (int 'A' + abs (i - letterCount)))
            spaces + chars + spaces ]
    rows @ List.rev (rows |> List.tail)