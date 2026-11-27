module MatchingBrackets

let isPaired input =
    let stack = new System.Collections.Generic.Stack<char>()
    let openingBrackets = ['['; '{'; '(']
    let closingBrackets = [']'; '}'; ')']
    let mutable isPaired = true

    for c in input do
        if openingBrackets |> List.exists (fun x -> x = c) then
            stack.Push(c)
        elif closingBrackets |> List.exists (fun x -> x = c) then
            if stack.Count = 0 then
                isPaired <- false
            else
                let last = stack.Pop()
                if (c = ']' && last <> '[') || (c = '}' && last <> '{') || (c = ')' && last <> '(') then
                    isPaired <- false

    isPaired && stack.Count = 0