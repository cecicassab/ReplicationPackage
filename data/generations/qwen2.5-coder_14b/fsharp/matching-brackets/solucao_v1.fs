module MatchingBrackets

let isPaired input =
    let rec checkStack stack = function
        | [] -> List.isEmpty stack
        | '('::xs -> checkStack ('('::stack) xs
        | ')'::xs -> match stack with
                      | '('::rest -> checkStack rest xs
                      | _ -> false
        | '['::xs -> checkStack ('['::stack) xs
        | ']'::xs -> match stack with
                      | '['::rest -> checkStack rest xs
                      | _ -> false
        | '{'::xs -> checkStack ('{'::stack) xs
        | '}'::xs -> match stack with
                      | '{'::rest -> checkStack rest xs
                      | _ -> false
        | _::xs -> checkStack stack xs

    checkStack [] (List.ofSeq input)