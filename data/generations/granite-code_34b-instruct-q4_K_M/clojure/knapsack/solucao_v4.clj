(ns knapsack)

(defn maximum-value
  "Calculates the maximum value that can be packed."
  [maximum-weight items]
  (loop [remaining-weight maximum-weight
         remaining-items items
         current-value 0]
    (if (empty? remaining-items)
      current-value
      (let [item (first remaining-items)
            item-weight (:weight item)
            item-value (:value item)]
        (if (<= item-weight remaining-weight)
          (recur (- remaining-weight item-weight)
                 (rest remaining-items)
                 (+ current-value item-value))
          (recur remaining-weight
                 (rest remaining-items)
                 current-value))))))