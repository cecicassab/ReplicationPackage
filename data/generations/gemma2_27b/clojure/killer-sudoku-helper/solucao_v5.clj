(defn combinations
  "Returns the valid combinations for a given cage."
  [cage]
  (let [target-sum (:sum cage)
        size (:size cage)]
    (->> (range 1 10)
         (combinations-of size)
         (filter #(= target-sum (apply + %)))
         (map sort)
         distinct)))

(defn combinations-of
  "Returns a lazy sequence of all combinations of size k from the given sequence."
  [k coll]
  (if (= k 1)
    (map vector coll)
    (for [x coll
          y (combinations-of (dec k) (rest coll))]
      (conj y x))))