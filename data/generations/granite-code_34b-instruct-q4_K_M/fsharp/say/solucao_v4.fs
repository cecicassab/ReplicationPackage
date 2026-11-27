module Say

let numberToEnglish wordList number =
    let rec numberToEnglish' number words =
        match number with
        | 0 -> words
        | _ ->
            let word = wordList.[number % 10]
            let words' = match number / 10 with
                         | 0 -> word
                         | x -> numberToEnglish' x (word + " " + words)
            words'
    numberToEnglish' number ""

let numberToEnglish words number =
    let wordList = words.Split [| ' ' |]
    numberToEnglish' wordList number