(ns collatz-conjecture)

(defn collatz
  "Returns the number of steps for num to reach 1
  according to the Collatz Conjecture."
  [num]
  (if (= num 1)
    0
    (let [next-num (if (even? num)
                     (/ num 2)
                     (+ (* 3 num) 1))]
      (1 + (collatz next-num)))))