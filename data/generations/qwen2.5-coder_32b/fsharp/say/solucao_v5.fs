module Say

let private belowTwenty = 
    [| "zero"; "one"; "two"; "three"; "four"; "five"; "six"; "seven"; "eight"; "nine"; 
       "ten"; "eleven"; "twelve"; "thirteen"; "fourteen"; "fifteen"; "sixteen"; "seventeen"; 
       "eighteen"; "nineteen" |]

let private tens = 
    [| ""; ""; "twenty"; "thirty"; "forty"; "fifty"; "sixty"; "seventy"; "eighty"; "ninety" |]

let private numberToWords n =
    match n with
    | 0 -> ""
    | n when n < 20 -> belowTwenty.[n]
    | n when n < 100 -> tens.[n / 10] + (if n % 10 = 0 then "" else "-" + belowTwenty.[n % 10])
    | n when n < 1000 -> belowTwenty.[n / 100] + " hundred" + (if n % 100 = 0 then "" else " " + numberToWords (n % 100))
    | n when n < 1000000 -> numberToWords (n / 1000) + " thousand" + (if n % 1000 = 0 then "" else " " + numberToWords (n % 1000))
    | n when n < 1000000000 -> numberToWords (n / 1000000) + " million" + (if n % 1000000 = 0 then "" else " " + numberToWords (n % 1000000))
    | n -> numberToWords (n / 1000000000) + " billion" + (if n % 1000000000 = 0 then "" else " " + numberToWords (n % 1000000000))

let number n = numberToWords n