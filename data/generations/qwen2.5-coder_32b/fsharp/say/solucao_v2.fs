module Say

let private belowTwenty = 
    [| "zero"; "one"; "two"; "three"; "four"; "five"; "six"; "seven"; "eight"; "nine"; 
       "ten"; "eleven"; "twelve"; "thirteen"; "fourteen"; "fifteen"; "sixteen"; "seventeen"; 
       "eighteen"; "nineteen" |]

let private tens = 
    [| ""; ""; "twenty"; "thirty"; "forty"; "fifty"; "sixty"; "seventy"; "eighty"; "ninety" |]

let private groupNames = 
    [| ""; "thousand"; "million"; "billion" |]

let private numberToWords n =
    if n < 20 then belowTwenty.[n]
    elif n < 100 then 
        let ten = n / 10
        let unit = n % 10
        if unit = 0 then tens.[ten]
        else tens.[ten] + "-" + belowTwenty.[unit]
    else 
        let hundred = n / 100
        let remainder = n % 100
        belowTwenty.[hundred] + " hundred" + (if remainder > 0 then " " + numberToWords remainder else "")

let rec private numberToWordsWithGroups n groupIndex =
    if n = 0 then ""
    else
        let currentGroup = n % 1000
        let currentWords = numberToWords currentGroup
        let groupWord = if groupIndex > 0 && currentGroup > 0 then " " + groupNames.[groupIndex] else ""
        let rest = numberToWordsWithGroups (n / 1000) (groupIndex + 1)
        if rest = "" then currentWords + groupWord
        elif currentWords = "" then rest
        else currentWords + groupWord + " " + rest

let numberToEnglishWords n =
    if n = 0 then "zero"
    else numberToWordsWithGroups n 0