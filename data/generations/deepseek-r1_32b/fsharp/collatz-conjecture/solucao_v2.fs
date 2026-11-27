module CollatzConjecture

let steps (number: int): int option =
    if number < 1 then None
    else
        let mutable steps = 0
        let mutable n = number
        while n <> 1 do
            if n % 2 = 0 then
                n <- n / 2
            else
                n <- 3 * n + 1
            steps <- steps + 1
        Some steps