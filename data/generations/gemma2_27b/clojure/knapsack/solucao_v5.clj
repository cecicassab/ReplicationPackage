(defn maximum-value
  "Calculates the maximum value that can be packed."
  [maximum-weight items]
  (loop [i (dec (count items))
         dp (vec (repeat (+ 1 maximum-weight) 0))]
    (if (< i 0)
      (apply max dp)
      (let [current-item (nth items i)
            current-weight (:weight current-item)
            current-value (:value current-item)]
        (recur (dec i)
               (vec (map-indexed
                      (fn [j v]
                        (if (< (+ current-weight j) maximum-weight)
                          (max v (+ current-value (dp (- (+ current-weight j) current-weight))))
                          v))
                      dp)))))))