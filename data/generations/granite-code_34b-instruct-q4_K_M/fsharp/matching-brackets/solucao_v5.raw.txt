module MatchingBrackets

let isPaired input =
    let stack = new System.Collections.Generic.Stack<char>()
    let brackets = Map.ofList [ ('{', '}'); ('[', ']'); ('(', ')') ]
    let rec checkBrackets (stack: System.Collections.Generic.Stack<char>) (input: string) =
        if input.Length = 0 then
            stack.Count = 0
        else
            let current = input.[0]
            if brackets.ContainsKey(current) then
                stack.Push(current)
                checkBrackets stack input.Substring(1)
            elif brackets.ContainsValue(current) then
                if stack.Count = 0 || brackets.[stack.Peek()] <> current then
                    false
                else
                    stack.Pop()
                    checkBrackets stack input.Substring(1)
            else
                checkBrackets stack input.Substring(1)
    checkBrackets stack input