module CollatzConjecture

let steps (number: int): int option =
    if number <= 0 then
        None
    else
        let rec calculateSteps currentNumber steps =
            if currentNumber = 1 then
                steps
            else
                let nextNumber =
                    if currentNumber % 2 = 0 then
                        currentNumber / 2
                    else
                        currentNumber * 3 + 1
                calculateSteps nextNumber (steps + 1)
        Some(calculateSteps number 0)