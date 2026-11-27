(ns knapsack)

(defn maximum-value
  "Calculates the maximum value that can be packed."
  [maximum-weight items]
  (let [n (count items)]
    (loop [i n
           w maximum-weight
           dp (vec (repeat (inc maximum-weight) 0))]
      (if (zero? i)
        (dp maximum-weight)
        (let [{weight :weight value :value} (nth items (dec i))]
          (recur (dec i) w
                 (vec (for [w (range (inc maximum-weight))]
                        (if (< w weight)
                          (dp w)
                          (max (dp w) (+ value (dp (- w weight))))))))))))