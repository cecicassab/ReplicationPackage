module Say

open System

let rec numberToWords n =
    let belowTwenty = [ "zero"; "one"; "two"; "three"; "four"; "five"; "six"; "seven"; "eight"; "nine"; "ten"; "eleven"; "twelve"; "thirteen"; "fourteen"; "fifteen"; "sixteen"; "seventeen"; "eighteen"; "nineteen" ]
    let tens = [ "zero"; "ten"; "twenty"; "thirty"; "forty"; "fifty"; "sixty"; "seventy"; "eighty"; "ninety" ]
    let thousands = [ "zero"; "thousand"; "million"; "billion" ]

    let rec helper n index =
        if n = 0 then ""
        elif n < 20 then belowTwenty.[n] + " "
        elif n < 100 then tens.[n / 10] + " " + helper (n % 10) index
        else belowTwenty.[n / 100] + " hundred " + helper (n % 100) index

    let result = helper n 0
    if result.Trim().EndsWith(" ") then result.TrimEnd(' ') else result

let say number =
    if number < 0 || number > 999999999999 then failwith "Number out of range"
    numberToWords number