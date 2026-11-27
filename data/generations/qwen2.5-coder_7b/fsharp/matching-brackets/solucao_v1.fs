module MatchingBrackets

let isPaired input =
    let rec check stack chars =
        match chars with
        | [] -> List.isEmpty stack
        | c :: cs ->
            match c with
            | '(' | '[' | '{' -> check (c :: stack) cs
            | ')' when List.head stack = '(' -> check (List.tail stack) cs
            | ']' when List.head stack = '[' -> check (List.tail stack) cs
            | '}' when List.head stack = '{' -> check (List.tail stack) cs
            | _ -> false
    check [] (List.filter (fun c -> c = '(' || c = ')' || c = '[' || c = ']' || c = '{' || c = '}') input)