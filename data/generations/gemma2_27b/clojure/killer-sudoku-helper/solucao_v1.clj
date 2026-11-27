(defn combinations
  "Returns the valid combinations for a given cage."
  [cage]
  (let [target-sum (:target-sum cage)
        size (:size cage)]
    (->> (range 1 10)
         (combinations-of-size size)
         (filter #(= (apply + %) target-sum))
         (filter #(apply distinct %))
         (sort))))

(defn combinations-of-size
  "Returns all combinations of a given size from a sequence."
  [seq size]
  (if (= size 1)
    (map vector seq)
    (for [x seq
          y (combinations-of-size (rest seq) (dec size))]
      (conj y x))))