(ns collatz-conjecture)

(defn collatz
  "Returns the number of steps for num to reach 1
  according to the Collatz Conjecture."
  [num]
  (loop [n num steps 0]
    (if (= n 1)
      steps
      (recur (if (even? n) (/ n 2) (inc (* 3 n))) (inc steps)))))