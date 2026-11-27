let isPaired input =
    let rec checkStack stack char =
        match stack with
        | [] -> 
            match char with
            | '[' | '{' | '(' -> [char]
            | ']' | '}' | ')' -> failwith "Unmatched closing bracket"
            | _ -> stack
        | '[' :: rest when char = ']' -> checkStack rest (input.[0])
        | '{' :: rest when char = '}' -> checkStack rest (input.[0])
        | '(' :: rest when char = ')' -> checkStack rest (input.[0])
        | _ -> failwith "Mismatched brackets"

    let mutable stack = []
    for char in input do
        match char with
        | '[' | '{' | '(' | ']' | '}' | ')' -> stack <- checkStack stack char
        | _ -> ()

    stack = []