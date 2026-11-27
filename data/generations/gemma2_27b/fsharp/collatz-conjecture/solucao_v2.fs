module CollatzConjecture

let rec steps (number: int): int option =
    if number = 1 then Some 0
    elif number % 2 = 0 then 
        let nextNumber = number / 2
        let| Some result| = steps nextNumber
        Some (result + 1)
    else
        let nextNumber = 3 * number + 1
        let| Some result| = steps nextNumber
        Some (result + 1)