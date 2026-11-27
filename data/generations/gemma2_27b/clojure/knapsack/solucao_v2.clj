(defn maximum-value
  "Calculates the maximum value that can be packed."
  [maximum-weight items]
  (loop [i (count items)
         dp (vec (repeat (+ 1 maximum-weight) 0))]
    (if (zero? i)
      (apply max dp)
      (let [item (nth items (dec i))
            weight (:weight item)
            value (:value item)]
        (recur (dec i)
               (vec (map-indexed
                      (fn [j v]
                        (if (< (+ weight j) maximum-weight)
                          (max v (+ value (dp (- (+ weight j) weight))))
                          v))
                      dp))))))