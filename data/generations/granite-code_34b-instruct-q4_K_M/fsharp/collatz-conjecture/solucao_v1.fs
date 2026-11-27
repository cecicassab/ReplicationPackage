module CollatzConjecture

let steps (number: int): int option =
    let rec calculateSteps number steps =
        match number with
        | 1 -> Some steps
        | n when n % 2 = 0 -> calculateSteps (n / 2) (steps + 1)
        | n -> calculateSteps (3 * n + 1) (steps + 1)
    calculateSteps number 0