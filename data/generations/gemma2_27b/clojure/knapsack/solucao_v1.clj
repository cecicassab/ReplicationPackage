(defn maximum-value
  "Calculates the maximum value that can be packed."
  [maximum-weight items]
  (loop [i (count items)
         dp (vec (repeat (+ 1 maximum-weight) 0))]
    (if (zero? i)
      (last dp)
      (let [item (nth items (- i 1))]
        (recur (- i 1)
               (vec (map-indexed
                      (fn [j val]
                        (if (>= j (:weight item))
                          (max val
                               (+ (:value item) (nth dp (- j (:weight item)))))))
                      dp))))))