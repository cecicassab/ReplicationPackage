module Say

let numberToEnglish wordList n =
    let words =
        [| "zero"; "one"; "two"; "three"; "four"; "five"; "six"; "seven"; "eight"; "nine";
           "ten"; "eleven"; "twelve"; "thirteen"; "fourteen"; "fifteen"; "sixteen"; "seventeen"; "eighteen"; "nineteen" |]

    let tens =
        [| ""; ""; "twenty"; "thirty"; "forty"; "fifty"; "sixty"; "seventy"; "eighty"; "ninety" |]

    let rec numberToEnglish' wordList n =
        match n with
        | 0 -> ""
        | n when n < 20 -> wordList.[n]
        | n when n < 100 ->
            let tens = n / 10
            let units = n % 10
            match units with
            | 0 -> wordList.[tens]
            | _ -> sprintf "%s-%s" wordList.[tens] (numberToEnglish' wordList units)
        | n when n < 1000 ->
            let hundreds = n / 100
            let rest = n % 100
            match rest with
            | 0 -> sprintf "%s hundred" (wordList.[hundreds])
            | _ -> sprintf "%s hundred and %s" (wordList.[hundreds]) (numberToEnglish' wordList rest)
        | n when n < 1000000 ->
            let thousands = n / 1000
            let rest = n % 1000
            match rest with
            | 0 -> sprintf "%s thousand" (numberToEnglish' wordList thousands)
            | _ -> sprintf "%s thousand %s" (numberToEnglish' wordList thousands) (numberToEnglish' wordList rest)
        | n when n < 1000000000 ->
            let millions = n / 1000000
            let rest = n % 1000000
            match rest with
            | 0 -> sprintf "%s million" (numberToEnglish' wordList millions)
            | _ -> sprintf "%s million %s" (numberToEnglish' wordList millions) (numberToEnglish' wordList rest)
        | n when n < 1000000000000 ->
            let billions = n / 1000000000
            let rest = n % 1000000000
            match rest with
            | 0 -> sprintf "%s billion" (numberToEnglish' wordList billions)
            | _ -> sprintf "%s billion %s" (numberToEnglish' wordList billions) (numberToEnglish' wordList rest)
        | _ -> failwith "Number is too large"

    numberToEnglish' words n