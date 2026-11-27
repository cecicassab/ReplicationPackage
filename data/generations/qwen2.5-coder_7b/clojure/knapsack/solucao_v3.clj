(ns knapsack)

(defn maximum-value
  "Calculates the maximum value that can be packed."
  [maximum-weight items]
  (letfn [(knapsack-helper [i remaining-weight]
             (if (or (<= i 0) (<= remaining-weight 0))
                 0
                 (let [item (nth items (dec i))
                       item-weight (:weight item)
                       item-value (:value item)]
                   (max
                    (knapsack-helper (dec i) remaining-weight)
                    (if (<= item-weight remaining-weight)
                      (+ item-value (knapsack-helper (dec i) (- remaining-weight item-weight)))
                      0)))))]
    (knapsack-helper (count items) maximum-weight)))