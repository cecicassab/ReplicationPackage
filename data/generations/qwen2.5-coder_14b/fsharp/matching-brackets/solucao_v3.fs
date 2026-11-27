module MatchingBrackets

let isPaired input =
    let rec checkStack stack = function
        | [] -> List.isEmpty stack
        | c::cs ->
            match c with
            | '(' | '[' | '{' -> checkStack (c::stack) cs
            | ')' -> if stack <> [] && List.head stack = '(' then checkStack (List.tail stack) cs else false
            | ']' -> if stack <> [] && List.head stack = '[' then checkStack (List.tail stack) cs else false
            | '}' -> if stack <> [] && List.head stack = '{' then checkStack (List.tail stack) cs else false
            | _ -> checkStack stack cs
    checkStack [] (List.ofSeq input)