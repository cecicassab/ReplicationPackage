(defn combinations
  "Returns the valid combinations for a given cage."
  [cage]
  (let [target-sum (:target-sum cage)
        size (:size cage)
        existing-numbers (:existing-numbers cage)]
    (->> (range 1 10)
         (filter #(not (contains? existing-numbers %)))
         (apply cartesian-product (repeat size))
         (filter #(= (reduce + %) target-sum))
         (map sort)
         set
         seq)))