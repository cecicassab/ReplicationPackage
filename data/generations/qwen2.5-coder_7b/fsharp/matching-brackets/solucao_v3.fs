module MatchingBrackets

let isPaired input =
    let rec check stack chars =
        match chars with
        | [] -> stack = []
        | c :: cs ->
            match c, stack with
            | '(', ')' | '[', ']' | '{', '}' -> check (List.tail stack) cs
            | '(', _ | '[', _ | '{', _ -> check (c :: stack) cs
            | ')', _ | ']', _ | '}', _ -> false
    check [] (List.ofSeq input)