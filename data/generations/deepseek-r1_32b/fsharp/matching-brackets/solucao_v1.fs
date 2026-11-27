module MatchingBrackets

open System.Collections.Generic

let isPaired input =
    let stack = new Stack<char>()
    let bracketMap = Map.ofList [ (')', '('); ('}', '{'); (']', '[') ]
    let mutable balanced = true
    for c in input do
        if not balanced then
            continue
        match c with
        | '(' | '{' | '[' -> stack.Push(c)
        | ')' | '}' | ']' ->
            if stack.Count = 0 then
                balanced <- false
            else
                let top = stack.Pop()
                if top <> bracketMap.[c] then
                    balanced <- false
        | _ -> ()
    if stack.Count > 0 then
        balanced <- false
    balanced