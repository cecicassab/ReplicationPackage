(ns say)

(defn number [num]
  (let [units ["zero" "one" "two" "three" "four" "five" "six" "seven" "eight" "nine" "ten" "eleven" "twelve" "thirteen" "fourteen" "fifteen" "sixteen" "seventeen" "eighteen" "nineteen"]
        teens ["twenty" "thirty" "forty" "fifty" "sixty" "seventy" "eighty" "ninety"]
        big-nums ["thousand" "million" "billion" "trillion" "quadrillion" "quintillion" "sextillion" "septillion" "octillion" "nonillion" "decillion" "undecillion" "duodecillion" "tredecillion" "quattuordecillion" "quindecillion" "sexdecillion" "septendecillion" "octodecillion" "novemdecillion" "vigintillion"]
        convert-num (fn [n i] (condp > n
                              100 (str (teens (quot n 10)) (when (not= (rem n 10) 0) "-" (units (rem n 10))))
                              1000 (str (units (quot n 1000)) " " (big-nums i) " " (convert-num (rem n 1000) (inc i)))
                              (units n)))]
    (convert-num num 0)))