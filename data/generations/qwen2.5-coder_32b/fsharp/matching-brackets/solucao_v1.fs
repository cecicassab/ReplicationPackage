module MatchingBrackets

let isPaired input =
    let rec check stack = function
        | [] -> stack = []
        | h::t ->
            match h with
            | '(' | '[' | '{' -> check (h::stack) t
            | ')' -> check (stack |> List.tailOption |> Option.filter (fun x -> x = '(')) t
            | ']' -> check (stack |> List.tailOption |> Option.filter (fun x -> x = '[')) t
            | '}' -> check (stack |> List.tailOption |> Option.filter (fun x -> x = '{')) t
            | _ -> check stack t
    input |> Seq.filter (fun c -> "([{)}".Contains(c)) |> Seq.toList |> check []