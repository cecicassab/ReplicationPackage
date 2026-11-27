module MatchingBrackets

let isPaired input =
    let stack = new System.Collections.Generic.Stack<char>()
    let brackets = Map.ofList [ ('{', '}'); ('[', ']'); ('(', ')') ]

    let rec checkBrackets (stack: System.Collections.Generic.Stack<char>) (input: string) (i: int) =
        if i = input.Length then
            stack.Count = 0
        else
            let current = input.[i]
            match brackets.TryFind current with
            | Some(expected) ->
                if stack.Count = 0 || stack.Peek() <> expected then
                    false
                else
                    stack.Pop() |> ignore
                    checkBrackets stack input (i + 1)
            | None -> checkBrackets stack input (i + 1)

    checkBrackets stack input 0