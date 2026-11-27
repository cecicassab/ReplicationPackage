module MatchingBrackets

let isPaired input =
    let rec check stack = function
        | [] -> stack = []
        | h::t ->
            match h with
            | '(' | '{' | '[' -> check (h::stack) t
            | ')' -> check (match stack with '('::xs -> xs | _ -> '('::stack) t
            | '}' -> check (match stack with '{'::xs -> xs | _ -> '{'::stack) t
            | ']' -> check (match stack with '['::xs -> xs | _ -> '['::stack) t
            | _ -> check stack t
    check [] (Seq.toList input)