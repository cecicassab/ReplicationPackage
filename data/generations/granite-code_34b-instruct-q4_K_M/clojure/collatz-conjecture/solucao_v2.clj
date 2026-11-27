(ns collatz-conjecture)

(defn collatz
  "Returns the number of steps for num to reach 1
  according to the Collatz Conjecture."
  [num]
  (if (<= num 0)
    (throw (IllegalArgumentException. "Only positive numbers are allowed"))
    (loop [n num, c 0]
      (if (= n 1)
        c
        (recur (if (even? n) (/ n 2) (+ (* 3 n) 1)) (inc c))))))