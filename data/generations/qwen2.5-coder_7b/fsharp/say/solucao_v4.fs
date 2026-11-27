module Say

let rec numberToWords n =
    let belowTwenty = [ "zero"; "one"; "two"; "three"; "four"; "five"; "six"; "seven"; "eight"; "nine"; "ten"; "eleven"; "twelve"; "thirteen"; "fourteen"; "fifteen"; "sixteen"; "seventeen"; "eighteen"; "nineteen" ]
    let tens = [ "zero"; "ten"; "twenty"; "thirty"; "forty"; "fifty"; "sixty"; "seventy"; "eighty"; "ninety" ]
    let thousands = [ "zero"; "thousand"; "million"; "billion" ]

    let rec helper n index =
        match n with
        | 0 -> ""
        | _ when n < 20 -> belowTwenty.[n] + " "
        | _ when n < 100 -> tens.[n / 10] + " " + helper (n % 10) index
        | _ ->
            let word = belowTwenty.[n / 100] + " hundred " + helper (n % 100) index
            if word.Trim().EndsWith(" ") then word.TrimEnd(' ') else word
            + " " + thousands.[index] + " "

    let result = helper n 0
    if result.Trim().EndsWith(" ") then result.TrimEnd(' ') else result

let say number = numberToWords number