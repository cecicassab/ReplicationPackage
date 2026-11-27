module Say

let rec numberToWords n =
    let ones = ["zero"; "one"; "two"; "three"; "four"; "five"; "six"; "seven"; "eight"; "nine"]
    let teens = ["ten"; "eleven"; "twelve"; "thirteen"; "fourteen"; "fifteen"; "sixteen"; "seventeen"; "eighteen"; "nineteen"]
    let tens = ["zero"; "ten"; "twenty"; "thirty"; "forty"; "fifty"; "sixty"; "seventy"; "eighty"; "ninety"]

    let twoDigitsToWords n =
        if n < 10 then ones.[n]
        elif n < 20 then teens.[n - 10]
        else
            let ten = n / 10
            let one = n % 10
            if one = 0 then tens.[ten]
            else tens.[ten] + " " + ones.[one]

    let threeDigitsToWords n =
        let hundred = n / 100
        let remainder = n % 100
        if hundred = 0 then twoDigitsToWords remainder
        else ones.[hundred] + " hundred" + (if remainder = 0 then "" else " " + twoDigitsToWords remainder)

    let rec helper n =
        match n with
        | 0 -> ""
        | x when x < 1000 -> threeDigitsToWords n
        | x when x < 1000000 -> threeDigitsToWords (n / 1000) + " thousand" + (if n % 1000 = 0 then "" else " " + helper (n % 1000))
        | x when x < 1000000000 -> threeDigitsToWords (n / 1000000) + " million" + (if n % 1000000 = 0 then "" else " " + helper (n % 1000000))
        | _ -> threeDigitsToWords (n / 1000000000) + " billion" + (if n % 1000000000 = 0 then "" else " " + helper (n % 1000000000))

    if n = 0 then "zero"
    else helper n

let sayNumber n = numberToWords n