(ns knapsack)

(defn maximum-value
  "Calculates the maximum value that can be packed."
  [maximum-weight items]
  (let [dp (transient (vec (repeat (inc maximum-weight) 0)))]
    (doseq [item items]
      (let [weight (:weight item)
            value (:value item)]
        (loop [w maximum-weight]
          (when (>= w weight)
            (let [current (get dp w)
                  new-val (+ (get dp (- w weight)) value)]
              (if (> new-val current)
                (do
                  (assoc! dp w new-val)
                  (recur (dec w)))
                (recur (dec w))))))))
    (get (persistent! dp) maximum-weight)))