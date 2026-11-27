(ns say)

(defn number [num]
  (let [units ["zero" "one" "two" "three" "four" "five" "six" "seven" "eight" "nine"]
        teens ["ten" "eleven" "twelve" "thirteen" "fourteen" "fifteen" "sixteen" "seventeen" "eighteen" "nineteen"]
        tens ["" "" "twenty" "thirty" "forty" "fifty" "sixty" "seventy" "eighty" "ninety"]
        thousands ["" "thousand" "million" "billion"]
        to-words [num]
          (cond
            (zero? num) (first units)
            (< num 10) (nth units num)
            (< num 20) (nth teens (- num 10))
            (< num 100) (let [t (quot num 10) u (rem num 10)]
                         (str (nth tens t) (if (zero? u) "" (str "-" (nth units u)))))
            (< num 1000) (let [h (quot num 100) r (rem num 100)]
                          (str (nth units h) " hundred" (if (zero? r) "" (str " " (to-words r)))))
            :else (let [t (quot num 1000) r (rem num 1000)]
                    (str (to-words t) " thousand" (if (zero? r) "" (str " " (to-words r))))))]
    (to-words num)))