(ns say)

(defn number [num]
  (let [units ["zero" "one" "two" "three" "four" "five" "six" "seven" "eight" "nine"]
        teens ["ten" "eleven" "twelve" "thirteen" "fourteen" "fifteen" "sixteen" "seventeen" "eighteen" "nineteen"]
        tens ["" "" "twenty" "thirty" "forty" "fifty" "sixty" "seventy" "eighty" "ninety"]
        thousands ["" "thousand" "million" "billion"]
        defang (fn [n] (cond
                        (< n 10) (units n)
                        (< n 20) (teens (- n 10))
                        (< n 100) (let [t (quot n 10)
                                        u (rem n 10)]
                                    (if (zero? u)
                                      (tens t)
                                      (str (tens t) "-" (units u))))
                        (< n 1000) (let [h (quot n 100)
                                         r (rem n 100)]
                                     (if (zero? r)
                                       (str (units h) " hundred")
                                       (str (units h) " hundred " (defang r))))
                        :else (let [t (quot n 1000)
                                    r (rem n 1000)]
                                (if (zero? r)
                                  (str (defang t) " " (thousands (quot (Math/log10 n) 3)))
                                  (str (defang t) " " (thousands (quot (Math/log10 n) 3)) " " (defang r))))))
    (if (zero? num)
      "zero"
      (defang num))))