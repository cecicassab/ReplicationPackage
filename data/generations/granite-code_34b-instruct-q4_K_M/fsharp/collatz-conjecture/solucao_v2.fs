module CollatzConjecture

let steps (number: int): int option =
    let rec calculateSteps n acc =
        match n with
        | 1 -> Some acc
        | _ when n % 2 = 0 -> calculateSteps (n / 2) (acc + 1)
        | _ -> calculateSteps (3 * n + 1) (acc + 1)
    calculateSteps number 0