module CollatzConjecture

let steps (number: int): int option =
    if number <= 0 then None
    else
        let rec collatz n count =
            match n with
            | 1 -> Some count
            | _ when n % 2 = 0 -> collatz (n / 2) (count + 1)
            | _ -> collatz (3 * n + 1) (count + 1)
        collatz number 0