(ns collatz-conjecture)

(defn collatz
  "Returns the number of steps for num to reach 1
  according to the Collatz Conjecture."
  [num]
  (if (= num 1)
    0
    (loop [n num, steps 0]
      (if (= n 1)
        steps
        (let [next-n (if (even? n) (/ n 2) (+ (* 3 n) 1))]
          (recur next-n (inc steps))))))
)