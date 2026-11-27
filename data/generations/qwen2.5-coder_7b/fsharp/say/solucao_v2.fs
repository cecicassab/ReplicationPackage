module Say

let rec numberToWords n =
    let belowTwenty = [ "zero"; "one"; "two"; "three"; "four"; "five"; "six"; "seven"; "eight"; "nine"; "ten"; "eleven"; "twelve"; "thirteen"; "fourteen"; "fifteen"; "sixteen"; "seventeen"; "eighteen"; "nineteen" ]
    let tens = [ "zero"; "ten"; "twenty"; "thirty"; "forty"; "fifty"; "sixty"; "seventy"; "eighty"; "ninety" ]
    let thousands = [ "zero"; "thousand"; "million"; "billion" ]

    let rec helper n index =
        match n with
        | 0 -> ""
        | _ when n < 20 -> belowTwenty.[n] + " "
        | _ when n < 100 -> tens.[n / 10] + " " + helper (n % 10) 0
        | _ -> belowTwenty.[n / 100] + " hundred " + helper (n % 100) 0
        | _ -> helper (n / 1000) (index + 1) + thousands.[index] + ", " + helper (n % 1000) (index + 1)

    let result = helper n 0.TrimEnd(',', ' ')
    if result = "" then "zero" else result

let say number = numberToWords number