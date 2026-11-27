(ns knapsack)

(defn maximum-value
  "Calculates the maximum value that can be packed."
  [maximum-weight items]
  (let [n (count items)]
    (if (or (zero? n) (zero? maximum-weight))
      0
      (letfn [(dp [i w]
                 (cond
                   (or (neg? i) (zero? w)) 0
                   (>= (get-in items [i :weight]) w)
                   (max (get-in items [i :value]) (+ (dp (dec i) (- w (get-in items [i :weight]))) (dp (dec i) w)))
                   :else (dp (dec i) w)))]
        (dp (dec n) maximum-weight)))))