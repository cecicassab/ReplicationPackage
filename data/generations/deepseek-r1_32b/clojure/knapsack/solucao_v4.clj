(ns knapsack)

(defn maximum-value
  "Calculates the maximum value that can be packed."
  [maximum-weight items]
  (let [n (count items)
        dp (vec (repeat (inc maximum-weight) 0))]
    (doseq [i (range n)]
      (let [current-weight (:weight (nth items i))
            current-value (:value (nth items i))]
        (doseq [w (range maximum-weight (dec current-weight) -1)]
          (if (<= current-weight w)
            (set! (nth dp w) (max (nth dp w) (+ (nth dp (- w current-weight)) current-value)))))))
    (last dp)))