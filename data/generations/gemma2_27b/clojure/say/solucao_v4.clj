(ns say)

(defn number [num]
  (let [ones {"0" "zero" "1" "one" "2" "two" "3" "three" "4" "four" "5" "five" "6" "six" "7" "seven" "8" "eight" "9" "nine"}
        teens {"10" "ten" "11" "eleven" "12" "twelve" "13" "thirteen" "14" "fourteen" "15" "fifteen" "16" "sixteen" "17" "seventeen" "18" "eighteen" "19" "nineteen"}
        tens {"2" "twenty" "3" "thirty" "4" "forty" "5" "fifty" "6" "sixty" "7" "seventy" "8" "eighty" "9" "ninety"}
        scales ["" "thousand" "million" "billion" "trillion"]]
    (if (< num 0)
      "negative " (str (number (- num)))
      (cond
        (< num 10) (ones (str num))
        (< num 20) (teens (str num))
        (< num 100) (let [t (Integer. (/ num 10))
                          o (mod num 10)]
                      (str (tens (str t)) (if (= o 0) "" (str "-" (ones (str o))))))
        :else (loop [n num
                     i 0]
                 (if (< n 1000)
                   (str (number n))
                   (recur (Integer. (/ n 1000)) (inc i))
                 ))))))