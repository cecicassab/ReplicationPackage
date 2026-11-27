module MatchingBrackets

let isPaired input =
    let stack = new System.Collections.Generic.Stack<char>()
    let dict = new System.Collections.Generic.Dictionary<char, char>()
    dict.Add(')', '(')
    dict.Add(']', '[')
    dict.Add('}', '{')

    for c in input do
        if dict.ContainsKey(c) then
            if stack.Count = 0 || dict.[c] <> stack.Peek() then
                return false
            else
                stack.Pop() |> ignore
        else if c = '(' || c = '[' || c = '{' then
            stack.Push(c)

    stack.Count = 0