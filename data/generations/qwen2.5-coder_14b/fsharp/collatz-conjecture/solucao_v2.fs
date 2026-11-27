module CollatzConjecture

let steps (number: int): int option =
    if number <= 0 then None
    else
        let rec countSteps n count =
            match n with
            | 1 -> Some count
            | _ when n % 2 = 0 -> countSteps (n / 2) (count + 1)
            | _ -> countSteps (3 * n + 1) (count + 1)
        countSteps number 0