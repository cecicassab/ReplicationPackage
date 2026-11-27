(ns say)

(defn number [num]
  (letfn [(units [n]
             (cond
               (= n 0) "zero"
               (= n 1) "one"
               (= n 2) "two"
               (= n 3) "three"
               (= n 4) "four"
               (= n 5) "five"
               (= n 6) "six"
               (= n 7) "seven"
               (= n 8) "eight"
               (= n 9) "nine"))
           (teens [n]
             (cond
               (= n 10) "ten"
               (= n 11) "eleven"
               (= n 12) "twelve"
               (= n 13) "thirteen"
               (= n 14) "fourteen"
               (= n 15) "fifteen"
               (= n 16) "sixteen"
               (= n 17) "seventeen"
               (= n 18) "eighteen"
               (= n 19) "nineteen"))
           (tens [n]
             (cond
               (= n 2) "twenty"
               (= n 3) "thirty"
               (= n 4) "forty"
               (= n 5) "fifty"
               (= n 6) "sixty"
               (= n 7) "seventy"
               (= n 8) "eighty"
               (= n 9) "ninety"))
           (hundreds [n]
             (str (units n) " hundred"))
           (thousands [n]
             (if (> n 0)
               (str (units n) " thousand ")
               ""))
           (millions [n]
             (if (> n 0)
               (str (units n) " million ")
               ""))
           (billions [n]
             (if (> n 0)
               (str (units n) " billion ")
               ""))]
    (let [billions-part (quot num 1000000000)
          millions-part (quot (rem num 1000000000) 1000000)
          thousands-part (quot (rem num 1000000) 1000)
          hundreds-part (quot (rem num 1000) 100)
          tens-part (quot (rem num 100) 10)
          units-part (rem num 10)]
      (str (billions billions-part)
           (millions millions-part)
           (thousands thousands-part)
           (hundreds hundreds-part)
           (if (and (> tens-part 0) (= units-part 0))
             (str (tens tens-part))
             (if (> tens-part 1)
               (str (tens tens-part) "-" (units units-part))
               (if (> tens-part 0)
                 (str (teens (+ (* tens-part 10) units-part)))
                 (units units-part))))
           ))))