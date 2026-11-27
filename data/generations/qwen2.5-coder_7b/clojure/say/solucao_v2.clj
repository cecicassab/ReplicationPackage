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
             (str (units n) " thousand"))
          (millions [n]
             (str (units n) " million"))
          (billions [n]
             (str (units n) " billion"))
          (trillions [n]
             (str (units n) " trillion"))
          (helper [n]
             (cond
               (<= n 9) (units n)
               (<= n 19) (teens n)
               (<= n 99) (str (tens (quot n 10)) (if (mod n 10) (str "-" (units (mod n 10))) ""))
               (<= n 999) (str (hundreds (quot n 100)) (if (or (> (mod n 100) 0) (> (quot n 100) 0)) (str " " (helper (mod n 100))) ""))
               (<= n 999999) (str (thousands (quot n 1000)) (if (or (> (mod n 1000) 0) (> (quot n 1000) 0)) (str " " (helper (mod n 1000))) ""))
               (<= n 999999999) (str (millions (quot n 1000000)) (if (or (> (mod n 1000000) 0) (> (quot n 1000000) 0)) (str " " (helper (mod n 1000000))) ""))
               (<= n 999999999999) (str (billions (quot n 1000000000)) (if (or (> (mod n 1000000000) 0) (> (quot n 1000000000) 0)) (str " " (helper (mod n 1000000000))) ""))
               (<= n 999999999999999) (str (trillions (quot n 1000000000000)) (if (or (> (mod n 1000000000000) 0) (> (quot n 1000000000000) 0)) (str " " (helper (mod n 1000000000000))) "")))
               :else ""))]
    (if (zero? num)
      "zero"
      (helper num))))