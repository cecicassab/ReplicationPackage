module Say

let rec numberToWords n =
    let belowTwenty = [| "zero"; "one"; "two"; "three"; "four"; "five"; "six"; "seven"; "eight"; "nine"; "ten"; "eleven"; "twelve"; "thirteen"; "fourteen"; "fifteen"; "sixteen"; "seventeen"; "eighteen"; "nineteen" |]
    let tens = [| ""; ""; "twenty"; "thirty"; "forty"; "fifty"; "sixty"; "seventy"; "eighty"; "ninety" |]
    let rec helper n =
        match n with
        | 0 -> ""
        | x when x < 20 -> belowTwenty.[x]
        | x when x < 100 -> tens.[x / 10] + (if x % 10 = 0 then "" else "-" + belowTwenty.[x % 10])
        | x when x < 1000 -> belowTwenty.[x / 100] + " hundred" + (if x % 100 = 0 then "" else " " + helper (x % 100))
        | x when x < 1000000 -> helper (x / 1000) + " thousand" + (if x % 1000 = 0 then "" else " " + helper (x % 1000))
        | x when x < 1000000000 -> helper (x / 1000000) + " million" + (if x % 1000000 = 0 then "" else " " + helper (x % 1000000))
        | x -> helper (x / 1000000000) + " billion" + (if x % 1000000000 = 0 then "" else " " + helper (x % 1000000000))
    helper n

let say n = numberToWords n