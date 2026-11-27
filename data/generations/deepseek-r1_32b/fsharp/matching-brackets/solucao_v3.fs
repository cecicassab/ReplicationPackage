module MatchingBrackets

let isPaired input =
    let closingToOpening = dict [ (')', '('); ('}', '{'); (']', '[') ]
    let chars = input |> List.ofSeq
    let rec helper (chars: char list) (stack: char list) =
        match chars with
        | [] -> stack = []
        | c :: rest ->
            if c = '(' || c = '{' || c = '[' then
                helper rest (c :: stack)
            elif closingToOpening.ContainsKey c then
                if stack = [] then
                    false
                else
                    let expected = closingToOpening.[c]
                    if List.head stack = expected then
                        helper rest (List.tail stack)
                    else
                        false
            else
                helper rest stack
    helper chars []