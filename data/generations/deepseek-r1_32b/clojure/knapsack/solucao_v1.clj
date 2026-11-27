(ns knapsack)

(defn maximum-value
  "Calculates the maximum value that can be packed."
  [maximum-weight items]
  (let [weight-zero-items (filter #(= 0 (:weight %)) items)
        sum-zero (reduce + (map :value weight-zero-items))
        other-items (filter #(> (:weight %) 0) items)]
    (if (zero? maximum-weight)
      sum-zero
      (let [dp (vec (repeat (inc maximum-weight) 0))]
        (doseq [item other-items]
          (let [weight (:weight item)
                value (:value item)]
            (when (<= weight maximum-weight)
              (doseq [w (range maximum-weight (dec weight) -1)]
                (let [current (+ (dp (dec (- w weight))) value)]
                  (when (> current (dp w))
                    (aset dp w current)))))))
        (+ sum-zero (apply max dp)))))