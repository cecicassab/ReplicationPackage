module Say =
    let private units = [| "zero"; "one"; "two"; "three"; "four"; "five"; "six"; "seven"; "eight"; "nine" |]
    let private teens = [| "ten"; "eleven"; "twelve"; "thirteen"; "fourteen"; "fifteen"; "sixteen"; "seventeen"; "eighteen"; "nineteen" |]
    let private tens = [| ""; ""; "twenty"; "thirty"; "forty"; "fifty"; "sixty"; "seventy"; "eighty"; "ninety" |]
    let private scales = [| "thousand"; "million"; "billion"; "trillion" |]

    let rec sayNumber (n: int64) =
        if n < 0L then
            "negative " + sayNumber (-n)
        elif n < 10L then
            units.[int n]
        elif n < 20L then
            teens.[int (n - 10L)]
        elif n < 100L then
            let t = int (n / 10L)
            tens.[t] + (if n % 10L <> 0L then " " + sayNumber (n % 10L) else "")
        else
            let rec sayChunk (n: int64) (scale: string) =
                if n < 1000L then
                    sayNumber n
                else
                    let chunk = n / 1000L
                    let remainder = n % 1000L
                    sayNumber chunk + " " + scale + (if remainder <> 0L then " " + sayChunk remainder "" else "")
            sayChunk (n / 1000L) scales.[0]