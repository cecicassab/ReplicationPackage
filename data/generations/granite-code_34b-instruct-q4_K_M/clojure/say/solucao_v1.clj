(ns say)

(defn number [num]
  (let [units ["zero" "one" "two" "three" "four" "five" "six" "seven" "eight" "nine"]
        teens ["eleven" "twelve" "thirteen" "fourteen" "fifteen" "sixteen" "seventeen" "eighteen" "nineteen"]
        tens ["ten" "twenty" "thirty" "forty" "fifty" "sixty" "seventy" "eighty" "ninety"]
        big-nums ["thousand" "million" "billion"]
        convert (fn [n i]
                  (if (zero? n) ""
                    (str (number n) " " (big-nums i))))
        convert-hundo (fn [n i]
                        (if (zero? n) ""
                          (str (number n) " hundred " (convert (mod n 100) (inc i)))))
        convert-thousand (fn [n i]
                           (if (zero? n) ""
                             (str (convert (mod n 1000) i) " " (convert-hundo (quot n 1000) i))))]
    (cond
      (< num 10) (units num)
      (< num 20) (teens (- num 10))
      (< num 100) (str (tens (quot num 10)) " " (convert (mod num 10) 0))
      (< num 1000) (convert-hundo num 0)
      (< num 1000000) (convert-thousand num 0)
      (< num 1000000000) (convert-thousand num 1)
      (< num 1000000000000) (convert-thousand num 2)
      :else "number too large")))