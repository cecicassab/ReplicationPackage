module Say

let private belowTwenty = 
    [|"zero"; "one"; "two"; "three"; "four"; "five"; "six"; "seven"; "eight"; "nine"; 
      "ten"; "eleven"; "twelve"; "thirteen"; "fourteen"; "fifteen"; "sixteen"; "seventeen"; 
      "eighteen"; "nineteen"|]

let private tens = 
    [|""; ""; "twenty"; "thirty"; "forty"; "fifty"; "sixty"; "seventy"; "eighty"; "ninety"|]

let private thousands = 
    [|"thousand"; "million"; "billion"|]

let private numberToWords n =
    match n with
    | 0 -> belowTwenty.[0]
    | _ when n < 20 -> belowTwenty.[n]
    | _ when n < 100 -> 
        let ten = n / 10
        let unit = n % 10
        if unit = 0 then tens.[ten]
        else tens.[ten] + "-" + belowTwenty.[unit]
    | _ when n < 1000 -> 
        let hundred = n / 100
        let remainder = n % 100
        belowTwenty.[hundred] + " hundred" + (if remainder = 0 then "" else " " + numberToWords remainder)
    | _ -> 
        let rec helper n i =
            if n = 0 then ""
            else
                let part = n % 1000
                let suffix = if i = 0 then "" else " " + thousands.[i - 1]
                let words = if part = 0 then "" else numberToWords part + suffix
                let rest = n / 1000
                let restWords = helper rest (i + 1)
                if words = "" then restWords
                elif restWords = "" then words
                else restWords + " " + words
        helper n 0

let numberToEnglishWords n =
    numberToWords n