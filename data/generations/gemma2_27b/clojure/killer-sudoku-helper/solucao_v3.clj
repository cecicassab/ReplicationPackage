(defn combinations
  "Returns the valid combinations for a given cage."
  [cage]
  (let [sum (first cage)
        size (dec (count cage))]
    (->> (for [nums (range 1 (inc size))]
           (apply vector (range nums (inc nums))))
         (filter #(= (reduce + %) sum))
         (map #(sort it)))))