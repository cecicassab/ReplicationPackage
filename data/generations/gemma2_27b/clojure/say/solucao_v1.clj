(ns say)

(defn number [num]
  (let [ones {"0" "zero" "1" "one" "2" "two" "3" "three" "4" "four" "5" "five" "6" "six" "7" "seven" "8" "eight" "9" "nine"}
        teens {"10" "ten" "11" "eleven" "12" "twelve" "13" "thirteen" "14" "fourteen" "15" "fifteen" "16" "sixteen" "17" "seventeen" "18" "eighteen" "19" "nineteen"}
        tens {"2" "twenty" "3" "thirty" "4" "forty" "5" "fifty" "6" "sixty" "7" "seventy" "8" "eighty" "9" "ninety"}
        scales ["" "thousand" "million" "billion" "trillion"]]
    (cond
      (= num 0) "zero"
      (< num 10) (ones (str num))
      (< num 20) (teens (str num))
      (< num 100) (str (tens (subs (str num) 0 1)) (if (= (subs (str num) 1 1) "0") "" (str "-" (ones (subs (str num) 1 1)))))
      :else (let [group (mod num 1000)
                  rest (quot num 1000)]
               (str (number group) (if (zero? rest) "" (str " " (nth scales (dec (count (str rest)))) (if (not (zero? rest)) (str " " (number rest)))))))))
))