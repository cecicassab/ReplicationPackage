(ns collatz-conjecture)

(defn collatz
  "Returns the number of steps for num to reach 1
  according to the Collatz Conjecture."
  [num]
  (if (= num 1)
    0
    (if (even? num)
      (1 + (collatz (/ num 2)))
      (1 + (collatz (+ (* 3 num) 1)))))
)