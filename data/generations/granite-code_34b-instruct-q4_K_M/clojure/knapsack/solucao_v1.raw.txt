(ns knapsack)

(defn maximum-value
  "Calculates the maximum value that can be packed."
  [maximum-weight items]
  (loop [current-weight 0
         current-value 0
         remaining-weight maximum-weight
         remaining-items items]
    (if (empty? remaining-items)
      current-value
      (let [item (first remaining-items)
            item-weight (:weight item)
            item-value (:value item)]
        (if (<= item-weight remaining-weight)
          (recur (+ current-weight item-weight)
                 (+ current-value item-value)
                 (- remaining-weight item-weight)
                 (rest remaining-items))
          (recur current-weight
                 current-value
                 remaining-weight
                 (rest remaining-items)))))))