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
        (if (<= remaining-weight item-weight)
          current-value
          (recur (- remaining-weight item-weight)
                 (rest remaining-items)
                 (if (> item-value (- current-value item-value))
                   item-value
                   (- current-value item-value))))))))