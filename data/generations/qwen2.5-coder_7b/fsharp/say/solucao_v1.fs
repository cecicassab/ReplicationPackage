module Say

open System

let rec numberToWords n =
    let ones = [ "zero"; "one"; "two"; "three"; "four"; "five"; "six"; "seven"; "eight"; "nine" ]
    let teens = [ "ten"; "eleven"; "twelve"; "thirteen"; "fourteen"; "fifteen"; "sixteen"; "seventeen"; "eighteen"; "nineteen" ]
    let tens = [ "twenty"; "thirty"; "forty"; "fifty"; "sixty"; "seventy"; "eighty"; "ninety" ]
    let thousands = [ "thousand"; "million"; "billion"; "trillion" ]

    let rec helper n index =
        match n with
        | 0 -> ""
        | _ when n < 20 -> ones.[n] + " "
        | _ when n < 100 -> tens.[n / 10] + (if n % 10 <> 0 then "-" + ones.[n % 10] else "") + " "
        | _ -> ones.[n / 100] + "hundred " + helper (n % 100) index

    let result = helper n 0
    if result.Trim() = "" then "zero" else result.Trim()

let say number =
    numberToWords number