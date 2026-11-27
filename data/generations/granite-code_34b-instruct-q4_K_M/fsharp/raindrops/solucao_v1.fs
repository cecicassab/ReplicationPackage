module Raindrops

let convert (number: int): string =
    let raindrops = [
        (3, "Pling");
        (5, "Plang");
        (7, "Plong")
    ]
    let rec checkDivisors (number: int) (raindrops: (int * string) list) (result: string) =
        match raindrops with
        | [] -> result
        | (divisor, sound) :: tail ->
            if number % divisor = 0 then
                checkDivisors number tail (result + sound)
            else
                checkDivisors number tail result
    checkDivisors number raindrops ""