module Diamond

let make letter =
    let letterCount = int letter - int 'A'
    let rows = 
        [ for i in 0 .. letterCount do
            let spaces = System.String(' ', letterCount - abs (i - letterCount))
            let chars = System.String(char (int 'A' + abs (i - letterCount)), 2)
            spaces + chars + spaces
        ]
    rows @ List.rev (rows |> List.tail)