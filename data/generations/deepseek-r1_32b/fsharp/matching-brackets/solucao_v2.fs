module MatchingBrackets

let isPaired input =
    let stack = ref []
    let mutable balanced = true
    for c in input do
        if not balanced then
            continue
        match c with
        | '(' | '{' | '[' ->
            stack := c :: !stack
        | ')' | '}' | ']' ->
            if !stack = [] then
                balanced <- false
            else
                let top = List.head !stack
                if (c = ')' && top = '(') || (c = '}' && top = '{') || (c = ']' && top = '[') then
                    stack := List.tail !stack
                else
                    balanced <- false
        | _ -> ()
    balanced && (!stack = [])