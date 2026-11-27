(ns knapsack)

(defn maximum-value
  "Calculates the maximum value that can be packed."
  [maximum-weight items]
  (let [dp (make-array Long/TYPE (inc maximum-weight))]
    (dotimes [w (inc maximum-weight)]
      (aset dp w 0))
    (doseq [item items]
      (let [weight (:weight item)
            value (:value item)]
        (when (<= weight maximum-weight)
          (doseq [w (range maximum-weight (dec weight) -1)]
            (let [current (aget dp w)
                  candidate (+ (aget dp (- w weight)) value)]
              (when (> candidate current)
                (aset dp w candidate)))))))
    (aget dp maximum-weight)))