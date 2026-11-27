module Say

let numberToEnglishWord (number: int) =
    let ones place value =
        match value with
        | 1 -> sprintf "%i %s" value (place |> numberToEnglishWord)
        | _ -> sprintf "%i %ss" value (place |> numberToEnglishWord)

    let tens value =
        match value with
        | 2 -> "twenty"
        | 3 -> "thirty"
        | 4 -> "forty"
        | 5 -> "fifty"
        | 6 -> "sixty"
        | 7 -> "seventy"
        | 8 -> "eighty"
        | 9 -> "ninety"
        | _ -> ""

    let teens value =
        match value with
        | 10 -> "ten"
        | 11 -> "eleven"
        | 12 -> "twelve"
        | 13 -> "thirteen"
        | 14 -> "fourteen"
        | 15 -> "fifteen"
        | 16 -> "sixteen"
        | 17 -> "seventeen"
        | 18 -> "eighteen"
        | 19 -> "nineteen"
        | _ -> ""

    let hundreds value =
        match value with
        | 1 -> "one hundred"
        | 2 -> "two hundred"
        | 3 -> "three hundred"
        | 4 -> "four hundred"
        | 5 -> "five hundred"
        | 6 -> "six hundred"
        | 7 -> "seven hundred"
        | 8 -> "eight hundred"
        | 9 -> "nine hundred"
        | _ -> ""

    let thousands value =
        match value with
        | 1 -> "one thousand"
        | _ -> "thousand"

    let millions value =
        match value with
        | 1 -> "one million"
        | _ -> "million"

    let billions value =
        match value with
        | 1 -> "one billion"
        | _ -> "billion"

    let rec formatNumber number =
        match number with
        | 0 -> "zero"
        | n when n < 0 -> "minus " + formatNumber (-n)
        | n when n < 20 -> teens n
        | n when n < 100 ->
            let t = n / 10
            let o = n % 10
            match o with
            | 0 -> tens t
            | _ -> sprintf "%s-%s" (tens t) (ones "one" o)
        | n when n < 1000 ->
            let h = n / 100
            let t = n % 100
            match t with
            | 0 -> hundreds h
            | _ -> sprintf "%s %s" (hundreds h) (formatNumber t)
        | n when n < 1000000 ->
            let k = n / 1000
            let h = n % 1000
            match h with
            | 0 -> ones "thousand" k
            | _ -> sprintf "%s %s" (ones "thousand" k) (formatNumber h)
        | n when n < 1000000000 ->
            let m = n / 1000000
            let k = n % 1000000
            match k with
            | 0 -> ones "million" m
            | _ -> sprintf "%s %s" (ones "million" m) (formatNumber k)
        | n when n < 1000000000000 ->
            let b = n / 1000000000
            let m = n % 1000000000
            match m with
            | 0 -> ones "billion" b
            | _ -> sprintf "%s %s" (ones "billion" b) (formatNumber m)
        | _ -> ""

    formatNumber number