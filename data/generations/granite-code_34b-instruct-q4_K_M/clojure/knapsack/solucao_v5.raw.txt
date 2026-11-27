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
            weight (:weight item)
            value (:value item)]
        (if (> weight remaining-weight)
          current-value
          (recur (+ current-weight weight)
                 (+ current-value value)
                 (- remaining-weight weight)
                 (rest remaining-items)))))))