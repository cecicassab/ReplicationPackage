module MatchingBrackets

let isPaired input =
    let stack = System.Collections.Generic.Stack<char>()
    let pairs = Map.ofList [ ('{', '}'); ('[', ']'); ('(', ')') ]

    let rec check (stack: System.Collections.Generic.Stack<char>) (input: string) (index: int) =
        if index = input.Length then
            stack.Count = 0
        else
            let current = input.[index]
            match pairs.TryFind current with
            | Some expected when current = expected -> check stack input (index + 1)
            | Some expected when current <> expected -> false
            | None -> check (stack.Push(current)) input (index + 1)
            | _ -> check (stack.Pop()) input (index + 1)

    check stack input 0