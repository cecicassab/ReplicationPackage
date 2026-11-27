let isPaired input =
    let mutable stack = []
    for c in input do
        match c with
        | '[' | '{' | '(' -> stack <- c :: stack
        | ']' -> if stack.IsEmpty || stack.Head <> '[' then return false else stack <- stack.Tail
        | '}' -> if stack.IsEmpty || stack.Head <> '{' then return false else stack <- stack.Tail
        | ')' -> if stack.IsEmpty || stack.Head <> '(' then return false else stack <- stack.Tail
        | _ -> ()
    stack.IsEmpty