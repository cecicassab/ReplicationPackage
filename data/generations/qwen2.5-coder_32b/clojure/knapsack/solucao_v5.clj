(ns knapsack)

(defn maximum-value
  "Calculates the maximum value that can be packed."
  [maximum-weight items]
  (let [n (count items)]
    (loop [i n
           w maximum-weight
           memo (vec (repeat (inc n) (vec (repeat (inc maximum-weight) 0)))]
      (if (or (zero? i) (zero? w))
        (memo n w)
        (let [{:keys [weight value]} (nth items (dec i))]
          (recur (dec i) w
                 (assoc-in memo [i w]
                           (if (> weight w)
                             (memo (dec i) w)
                             (max (memo (dec i) w)
                                  (+ value (memo (dec i) (- w weight)))))))))))