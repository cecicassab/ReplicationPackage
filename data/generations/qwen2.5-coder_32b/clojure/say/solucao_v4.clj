(ns say)

(defn number [num]
  (let [units ["zero" "one" "two" "three" "four" "five" "six" "seven" "eight" "nine"]
        teens ["ten" "eleven" "twelve" "thirteen" "fourteen" "fifteen" "sixteen" "seventeen" "eighteen" "nineteen"]
        tens ["" "" "twenty" "thirty" "forty" "fifty" "sixty" "seventy" "eighty" "ninety"]
        thousands ["" "thousand" "million" "billion"]
        defang (fn [n]
                 (loop [n n parts []]
                   (if (zero? n)
                     (reverse parts)
                     (recur (quot n 1000) (conj parts (mod n 1000))))))
        three-digits (fn [n]
                       (cond
                         (zero? n) ""
                         (< n 10) (units n)
                         (< n 20) (teens (- n 10))
                         (< n 100) (str (tens (quot n 10)) (when-not (zero? (mod n 10)) (str "-" (units (mod n 10)))))
                         :else (str (units (quot n 100)) " hundred" (when-not (zero? (mod n 100)) (str " " (three-digits (mod n 100))))))]
    (->> (defang num)
         (map-indexed (fn [i n] (when-not (zero? n) (str (three-digits n) " " (thousands i)))))
         (remove empty?)
         (clojure.string/join " ")
         (clojure.string/trim)))