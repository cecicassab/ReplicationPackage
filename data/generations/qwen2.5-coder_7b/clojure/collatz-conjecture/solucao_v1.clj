(ns collatz-conjecture)

(defn collatz
  "Returns the number of steps for num to reach 1
  according to the Collatz Conjecture."
  [num]
  (loop [n num steps 0]
    (if (= n 1)
      steps
      (if (even? n)
        (recur (/ n 2) (inc steps))
        (recur (+ (* n 3) 1) (inc steps))))))