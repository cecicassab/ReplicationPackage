module Say

let rec numberToWords (n: int) =
    let ones = ["zero"; "one"; "two"; "three"; "four"; "five"; "six"; "seven"; "eight"; "nine"]
    let teens = ["ten"; "eleven"; "twelve"; "thirteen"; "fourteen"; "fifteen"; "sixteen"; "seventeen"; "eighteen"; "nineteen"]
    let tens = ["zero"; "ten"; "twenty"; "thirty"; "forty"; "fifty"; "sixty"; "seventy"; "eighty"; "ninety"]
    
    let twoDigitsToWords (n: int) =
        if n < 10 then ones.[n]
        elif n < 20 then teens.[n - 10]
        else tens.[n / 10] + (if n % 10 = 0 then "" else "-" + ones.[n % 10])
    
    let threeDigitsToWords (n: int) =
        if n < 100 then twoDigitsToWords n
        else ones.[n / 100] + " hundred" + (if n % 100 = 0 then "" else " " + twoDigitsToWords (n % 100))
    
    let rec helper (n: int) (suffix: string) =
        if n = 0 then ""
        elif n < 1000 then threeDigitsToWords n + suffix
        else
            let thousands = n / 1000
            let remainder = n % 1000
            helper thousands (if suffix = "" then " thousand" else suffix + " thousand") + (if remainder = 0 then "" else " " + helper remainder "")
    
    if n = 0 then "zero"
    else helper n ""

let say (n: int) =
    if n < 0 || n > 999999999999 then failwith "Number out of range"
    else numberToWords n