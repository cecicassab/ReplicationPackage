module MatchingBrackets

let isPaired input =
    let closingToOpening = dict [ (')', '('); ('}', '{'); (']', '[') ]
    let opening = Set.ofList ['(', '{', '[']
    let initialStack = new System.Collections.Generic.Stack<char>()
    let initial = (initialStack, true)
    let final = input |> Seq.fold (fun (stack, isBalanced) c ->
        if not isBalanced then
            (stack, isBalanced)
        else
            if opening.Contains c then
                stack.Push c
                (stack, isBalanced)
            elif closingToOpening.ContainsKey c then
                if stack.Count = 0 then
                    (stack, false)
                else
                    let expected = closingToOpening.[c]
                    let actual = stack.Pop()
                    if actual = expected then
                        (stack, isBalanced)
                    else
                        (stack, false)
            else
                (stack, isBalanced)
    ) initial
    let (stack, isBalanced) = final
    isBalanced && (stack.Count = 0)