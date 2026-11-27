(ns say)

(defn number [num]
  (let [units ["zero" "one" "two" "three" "four" "five" "six" "seven" "eight" "nine"]
        teens ["ten" "eleven" "twelve" "thirteen" "fourteen" "fifteen" "sixteen" "seventeen" "eighteen" "nineteen"]
        tens ["" "" "twenty" "thirty" "forty" "fifty" "sixty" "seventy" "eighty" "ninety"]
        thousands ["" "thousand" "million" "billion"]
        
        defn- two-digits [n]
        (cond
          (< n 10) (units n)
          (< n 20) (teens (- n 10))
          :else (let [t (quot n 10)
                      u (rem n 10)]
                  (if (zero? u)
                    (tens t)
                    (str (tens t) "-" (units u)))))
        
        defn- three-digits [n]
        (let [h (quot n 100)
              r (rem n 100)]
          (cond
            (zero? h) (two-digits r)
            (zero? r) (str (units h) " hundred")
            :else (str (units h) " hundred " (two-digits r)))))
    
    (cond
      (zero? num) "zero"
      :else (loop [n num scale 0 result ""]
              (if (zero? n)
                (clojure.string/trim result)
                (let [chunk (rem n 1000)
                      words (three-digits chunk)
                      suffix (thousands scale)
                      new-result (if (or (empty? words) (empty? suffix))
                                   (str words " " suffix " " result)
                                   (str words " " suffix " " result))]
                  (recur (quot n 1000) (inc scale) new-result))))))