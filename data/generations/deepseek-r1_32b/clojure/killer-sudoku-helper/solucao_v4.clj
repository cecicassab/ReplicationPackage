(ns killer-sudoku-helper)

(defn combinations
  "Returns the valid combinations for a given cage."
  [cage]
  (let [size (:size cage)
        sum (:sum cage)
        used (:used cage)
        available (vec (remove used (range 1 10)))]
    (letfn [(generate-sorted-combinations [available size]
              (if (zero? size)
                [[]]
                (let [n (count available)]
                  (if (>= size n)
                    []
                    (mapcat (fn [i]
                              (map (fn [comb] (cons (nth available i) comb))
                                   (generate-sorted-combinations (subvec available (inc i)) (dec size))))
                            (range 0 (- n size -1)))))))]
      (->> (generate-sorted-combinations available size)
           (filter (fn [combo] (= sum (apply + combo))))
           (sort)))))