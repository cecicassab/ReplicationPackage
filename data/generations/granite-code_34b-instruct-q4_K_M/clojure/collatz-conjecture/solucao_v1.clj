(ns collatz-conjecture)

(defn collatz
  "Returns the number of steps for num to reach 1
  according to the Collatz Conjecture."
  [num]
  (loop [n num c 0]
    (if (= 1 n)
      c
      (recur (if (even? n)
               (/ n 2)
               (+ (* 3 n) 1))
             (inc c)))))