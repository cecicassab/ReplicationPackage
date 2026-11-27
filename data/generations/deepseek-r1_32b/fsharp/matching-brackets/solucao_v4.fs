module MatchingBrackets

let isPaired input =
    let mutable stack = []
    let bracketMap = dict [ (')', '('); ('}', '{'); (']', '[') ]
    for c in input do
        match c with
        | '(' | '{' | '[' -> stack <- c :: stack
        | ')' | '}' | ']' ->
            if stack |> List.isEmpty then
                return false
            else
                let top = stack |> List.head
                if top <> bracketMap.[c] then
                    return false
                else
                    stack <- stack |> List.tail
        | _ -> ()
    stack |> List.isEmpty