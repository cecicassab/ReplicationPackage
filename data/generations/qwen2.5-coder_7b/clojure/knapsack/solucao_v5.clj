(ns knapsack)

(defn maximum-value
  "Calculates the maximum value that can be packed."
  [maximum-weight items]
  (let [n (count items)]
    (if (or (zero? n) (zero? maximum-weight))
      0
      (letfn [(knapsack [i w]
                 (if (or (<= i 0) (<= w 0))
                   0
                   (let [item (nth items (dec i))
                         item-weight (:weight item)
                         item-value (:value item)]
                     (max (knapsack (dec i) w)
                          (if (<= item-weight w)
                            (+ item-value (knapsack (dec i) (- w item-weight)))
                            0))))))
        result (knapsack n maximum-weight))]
      result)))