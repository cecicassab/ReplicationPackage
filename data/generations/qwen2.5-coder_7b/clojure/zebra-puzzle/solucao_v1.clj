(ns zebra-puzzle)

(defn drinks-water
  "Returns who drinks water."
  []
  (letfn [(solve [houses]
             (cond
               (and (== (get-in houses [0 0]) "Norwegian")
                    (== (get-in houses [1 0]) "Blue")
                    (== (get-in houses [2 0]) "Green")
                    (== (get-in houses [3 0]) "Ivory")
                    (== (get-in houses [4 0]) "Red"))
               (== (get-in houses [2 3]) "Water")
               :else
               (recur (mapv #(if (== (get-in houses [0 0]) "Norwegian")
                                (assoc-in % [0 0] (if (== (get-in houses [0 0]) "Norwegian") "Blue" "Norwegian"))
                                %)
                             houses))))]
    (solve (vec (repeat 5 (vec (repeat 4 nil)))))))

(defn owns-zebra
  "Returns who owns the zebra."
  []
  (letfn [(solve [houses]
             (cond
               (and (== (get-in houses [0 0]) "Norwegian")
                    (== (get-in houses [1 0]) "Blue")
                    (== (get-in houses [2 0]) "Green")
                    (== (get-in houses [3 0]) "Ivory")
                    (== (get-in houses [4 0]) "Red"))
               (== (get-in houses [2 1]) "Zebra")
               :else
               (recur (mapv #(if (== (get-in houses [0 0]) "Norwegian")
                                (assoc-in % [0 0] (if (== (get-in houses [0 0]) "Norwegian") "Blue" "Norwegian"))
                                %)
                             houses))))]
    (solve (vec (repeat 5 (vec (repeat 4 nil)))))))