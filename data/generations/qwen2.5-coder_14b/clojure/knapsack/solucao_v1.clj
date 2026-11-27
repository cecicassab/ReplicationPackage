(ns knapsack)

(defn maximum-value
  "Calculates the maximum value that can be packed."
  [maximum-weight items]
  (let [dp (vec (repeat (inc maximum-weight) 0))]
    (doseq [item items]
      (let [weight (:weight item)
            value (:value item)]
        (dotimes [w (dec maximum-weight) (dec weight) -1]
          (when (>= w weight)
            (aset dp w (max (aget dp w) (+ value (aget dp (- w weight)))))))))
    (aget dp maximum-weight)))