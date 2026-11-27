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
               (str (if (> n 99) (hundreds (quot n 100)) "") " thousand " (number (rem n 1000)))
               ""))
          (millions [n]
             (if (> n 0)
               (str (if (> n 999) (thousands (quot n 1000)) "") " million " (number (rem n 1000000)))
               ""))
          (billions [n]
             (if (> n 0)
               (str (if (> n 999) (millions (quot n 1000000)) "") " billion " (number (rem n 1000000000)))
               ""))]
    (if (zero? num)
      "zero"
      (str (if (> num 999999999) (billions (quot num 1000000000)) "") (if (> (rem num 1000000000) 0) (str (if (> (rem num 1000000000) 999) (millions (quot (rem num 1000000000) 1000000)) "") (if (> (rem (rem num 1000000000) 1000) 0) (str (if (> (rem (rem num 1000000000) 1000) 999) (thousands (quot (rem (rem num 1000000000) 1000000) 1000)) "") (if (> (rem (rem (rem num 1000000000) 1000000) 1000) 0) (str (if (> (rem (rem (rem num 1000000000) 1000000) 1000) 999) (hundreds (quot (rem (rem (rem num 1000000000) 1000000) 1000) 100)) "") (if (> (rem (rem (rem (rem num 1000000000) 1000000) 1000) 1000) 0) (number (rem (rem (rem (rem num 1000000000) 1000000) 1000) 1000)) ""))))))))))))))