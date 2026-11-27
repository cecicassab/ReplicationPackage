module Say =
    let private numberNames =
        [| "zero"; "one"; "two"; "three"; "four"; "five"; "six"; "seven"; "eight"; "nine";
           "ten"; "eleven"; "twelve"; "thirteen"; "fourteen"; "fifteen"; "sixteen"; "seventeen"; "eighteen"; "nineteen" |]
    let private tensNames =
        [| ""; ""; "twenty"; "thirty"; "forty"; "fifty"; "sixty"; "seventy"; "eighty"; "ninety" |]
    let private thousandsNames =
        [| ""; "thousand"; "million"; "billion"; "trillion" |]

    let rec sayNumber (n: int64) =
        if n < 0L then
            "negative " + sayNumber(-n)
        elif n < 20L then
            numberNames.[int n]
        elif n < 100L then
            tensNames.[int (n / 10L)] + (if n % 10L = 0L then "" else " " + sayNumber(n % 10L))
        else
            let (hundreds, rest) = (n / 100L, n % 100L)
            sayNumber(hundreds) + " hundred" + (if rest = 0L then "" else " " + sayNumber(rest))

    let say (n: int64) =
        let mutable result = ""
        let mutable i = 0
        let mutable n = n

        while n > 0L do
            let chunk = n % 1000L
            if chunk > 0L then
                result <- sayNumber(chunk) + " " + thousandsNames.[i] + " " + result
            n <- n / 1000L
            i <- i + 1

        result.Trim()