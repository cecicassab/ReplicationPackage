module MatchingBrackets

let isPaired input =
    let rec check stack = function
        | [] -> stack = []
        | h::t ->
            match h with
            | '(' | '{' | '[' -> check (h::stack) t
            | ')' -> (stack <> [] && List.head stack = '(') && check (List.tail stack) t
            | '}' -> (stack <> [] && List.head stack = '{') && check (List.tail stack) t
            | ']' -> (stack <> [] && List.head stack = '[') && check (List.tail stack) t
            | _ -> check stack t
    check [] (List.ofSeq input)