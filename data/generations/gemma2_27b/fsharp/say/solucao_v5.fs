module Say =
    let rec sayNumber n =
        let units = [| "zero"; "one"; "two"; "three"; "four"; "five"; "six"; "seven"; "eight"; "nine" |]
        let teens = [| "ten"; "eleven"; "twelve"; "thirteen"; "fourteen"; "fifteen"; "sixteen"; "seventeen"; "eighteen"; "nineteen" |]
        let tens = [| ""; ""; "twenty"; "thirty"; "forty"; "fifty"; "sixty"; "seventy"; "eighty"; "ninety" |]
        let magnitudes = [| ""; "thousand"; "million"; "billion"; "trillion" |]

        if n < 10 then
            units.[n]
        elif n < 20 then
            teens.[n - 10]
        elif n < 100 then
            let t = n / 10
            let u = n % 10
            if u = 0 then
                tens.[t]
            else
                tens.[t] + "-" + units.[u]
        else
            let rec sayChunk n magnitude =
                if n = 0 then
                    ""
                else
                    let h = n / 100
                    let r = n % 100
                    let chunkStr =
                        if h > 0 then
                            units.[h] + " hundred " + sayChunk r (magnitude)
                        else
                            sayChunk r (magnitude)
                    if magnitude <> "" then
                        chunkStr + " " + magnitude
                    else
                        chunkStr

            sayChunk n ""