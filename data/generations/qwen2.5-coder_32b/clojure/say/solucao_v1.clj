(ns say)

(defn number [num]
  (let [ones ["zero" "one" "two" "three" "four" "five" "six" "seven" "eight" "nine"]
        teens ["ten" "eleven" "twelve" "thirteen" "fourteen" "fifteen" "sixteen" "seventeen" "eighteen" "nineteen"]
        tens ["" "" "twenty" "thirty" "forty" "fifty" "sixty" "seventy" "eighty" "ninety"]
        thousands ["" "thousand" "million" "billion"]
        defang (fn [n] (if (zero? n) "" (str " " (ones n))))
        dectang (fn [n] (cond
                         (zero? n) ""
                         (< n 10) (defang n)
                         (< n 20) (str " " (nth teens (- n 10)))
                         :else (str " " (nth tens (quot n 10)) (defang (mod n 10)))))
        centang (fn [n] (if (zero? n) "" (str " hundred" (dectang (mod n 100)))))
        group (fn [n] (str (centang (quot n 100)) (dectang (mod n 100))))
        chunk (fn [n i] (let [g (group n)] (if (empty? g) "" (str g " " (nth thousands i)))))
        process (fn [n] (loop [n n i 0 result ""]
                         (if (zero? n)
                           (if (empty? result) "zero" (subs result 1))
                           (recur (quot n 1000) (inc i) (str (chunk (mod n 1000) i) result))))]
    (process num)))