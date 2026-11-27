(defn collatz
  "Returns the number of steps for num to reach 1
  according to the Collatz Conjecture."
  [num]
  (if (= num 1)
    0
    (inc (cond
           (even? num) (collatz (/ num 2))
           :else (collatz (+ (* 3 num) 1))))))