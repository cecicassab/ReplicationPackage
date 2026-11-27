module Say

let numberToEnglish words =
    let numberToEnglishHundreds n =
        match n with
        | 0 -> ""
        | 1 -> "one hundred "
        | 2 -> "two hundred "
        | 3 -> "three hundred "
        | 4 -> "four hundred "
        | 5 -> "five hundred "
        | 6 -> "six hundred "
        | 7 -> "seven hundred "
        | 8 -> "eight hundred "
        | 9 -> "nine hundred "
        | _ -> failwith "Number out of range"

    let numberToEnglishTens n =
        match n with
        | 0 -> ""
        | 1 -> "ten "
        | 2 -> "twenty "
        | 3 -> "thirty "
        | 4 -> "forty "
        | 5 -> "fifty "
        | 6 -> "sixty "
        | 7 -> "seventy "
        | 8 -> "eighty "
        | 9 -> "ninety "
        | _ -> failwith "Number out of range"

    let numberToEnglishOnes n =
        match n with
        | 0 -> ""
        | 1 -> "one "
        | 2 -> "two "
        | 3 -> "three "
        | 4 -> "four "
        | 5 -> "five "
        | 6 -> "six "
        | 7 -> "seven "
        | 8 -> "eight "
        | 9 -> "nine "
        | 10 -> "ten "
        | 11 -> "eleven "
        | 12 -> "twelve "
        | 13 -> "thirteen "
        | 14 -> "fourteen "
        | 15 -> "fifteen "
        | 16 -> "sixteen "
        | 17 -> "seventeen "
        | 18 -> "eighteen "
        | 19 -> "nineteen "
        | _ -> failwith "Number out of range"

    let numberToEnglishThousands n =
        match n with
        | 0 -> ""
        | 1 -> "thousand "
        | 2 -> "million "
        | 3 -> "billion "
        | _ -> failwith "Number out of range"

    let numberToEnglish n =
        let hundreds = n / 100
        let tens = (n % 100) / 10
        let ones = n % 10
        let hundredsStr = numberToEnglishHundreds hundreds
        let tensStr = numberToEnglishTens tens
        let onesStr = numberToEnglishOnes ones
        let thousandsStr = numberToEnglishThousands words
        hundredsStr + tensStr + onesStr + thousandsStr

    numberToEnglish words