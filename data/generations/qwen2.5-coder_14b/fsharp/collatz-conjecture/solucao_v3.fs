module CollatzConjecture

let steps (number: int): int option =
    if number <= 0 then None
    else
        let rec countSteps n count =
            if n = 1 then Some count
            elif n % 2 = 0 then countSteps (n / 2) (count + 1)
            else countSteps (3 * n + 1) (count + 1)
        countSteps number 0