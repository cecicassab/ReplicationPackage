module Say

let rec numberToWords (n: int) =
    let ones = ["zero"; "one"; "two"; "three"; "four"; "five"; "six"; "seven"; "eight"; "nine"]
    let teens = ["ten"; "eleven"; "twelve"; "thirteen"; "fourteen"; "fifteen"; "sixteen"; "seventeen"; "eighteen"; "nineteen"]
    let tens = ["zero"; "ten"; "twenty"; "thirty"; "forty"; "fifty"; "sixty"; "seventy"; "eighty"; "ninety"]

    let twoDigitsToWords (n: int) =
        if n < 10 then ones.[n]
        elif n < 20 then teens.[n - 10]
        else
            let ten = n / 10
            let one = n % 10
            if one = 0 then tens.[ten]
            else tens.[ten] + "-" + ones.[one]

    let threeDigitsToWords (n: int) =
        if n < 100 then twoDigitsToWords n
        else
            let hundred = n / 100
            let remainder = n % 100
            ones.[hundred] + " hundred" + (if remainder = 0 then "" else " " + twoDigitsToWords remainder)

    let rec helper (n: int) (suffix: string) =
        if n = 0 then ""
        elif n < 1000 then threeDigitsToWords n + suffix
        else
            let billion = n / 1000000000
            let million = (n / 1000000) % 1000
            let thousand = (n / 1000) % 1000
            let remainder = n % 1000
            let result =
                (if billion > 0 then helper billion " billion" else "") +
                (if million > 0 then helper million " million" else "") +
                (if thousand > 0 then helper thousand " thousand" else "") +
                (if remainder > 0 then threeDigitsToWords remainder else "")
            result.Trim()

    helper n ""

let say (n: int) =
    if n < 0 || n > 999999999999 then failwith "Number out of range"
    numberToWords n