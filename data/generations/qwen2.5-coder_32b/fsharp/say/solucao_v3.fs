module Say

let private belowTwenty = 
    [| "zero"; "one"; "two"; "three"; "four"; "five"; "six"; "seven"; "eight"; "nine"; "ten";
       "eleven"; "twelve"; "thirteen"; "fourteen"; "fifteen"; "sixteen"; "seventeen"; "eighteen"; "nineteen" |]

let private tens = 
    [| ""; ""; "twenty"; "thirty"; "forty"; "fifty"; "sixty"; "seventy"; "eighty"; "ninety" |]

let private thousands = 
    [| ""; "thousand"; "million"; "billion" |]

let private twoDigits n =
    if n < 20 then belowTwenty.[n]
    else
        let ten = n / 10
        let unit = n % 10
        if unit = 0 then tens.[ten]
        else tens.[ten] + "-" + belowTwenty.[unit]

let private threeDigits n =
    let hundred = n / 100
    let remainder = n % 100
    if hundred = 0 then twoDigits remainder
    elif remainder = 0 then belowTwenty.[hundred] + " hundred"
    else belowTwenty.[hundred] + " hundred " + twoDigits remainder

let rec numberToWords n =
    if n = 0 then "zero"
    else
        let rec helper n index acc =
            if n = 0 then acc
            else
                let part = n % 1000
                let wordPart = if part = 0 then "" else threeDigits part + " " + thousands.[index]
                let newAcc = if wordPart = "" then acc else if acc = "" then wordPart else wordPart + " " + acc
                helper (n / 1000) (index + 1) newAcc
        helper n 0 ""

let numberToWords n = numberToWords n |> fun s -> s.Trim()