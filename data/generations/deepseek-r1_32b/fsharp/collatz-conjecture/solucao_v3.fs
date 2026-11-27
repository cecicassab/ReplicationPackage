module CollatzConjecture

let steps (number: int): int option =
    if number < 1 then
        None
    else
        let mutable n = number
        let mutable count = 0
        while n <> 1 do
            if n % 2 = 0 then
                n <- n / 2
            else
                n <- 3 * n + 1
            count <- count + 1
        Some(count)