(ns knapsack)

(defn maximum-value
  "Calculates the maximum value that can be packed."
  [maximum-weight items]
  (let [n (count items)]
    (loop [w 0
           dp (vec (repeat (inc maximum-weight) 0))]
      (if (>= w maximum-weight)
        (peek dp)
        (recur (inc w)
               (reduce (fn [dp' item]
                         (let [wt (:weight item)
                               val (:value item)]
                           (if (>= wt w)
                             dp'
                             (assoc dp' w (max (nth dp' w) (+ val (nth dp' (- w wt))))))))
                       dp items))))))