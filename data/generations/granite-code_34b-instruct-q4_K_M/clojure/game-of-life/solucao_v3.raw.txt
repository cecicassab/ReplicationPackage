(ns game-of-life)

(defn count-neighbors
  "Count the number of live neighbors for a given cell."
  [cells row col]
  (let [height (count cells)
        width (count (first cells))
        neighbors (for [r (range (max 0 (dec row)) (min height (inc row)))
                        c (range (max 0 (dec col)) (min width (inc col)))
                        :when (and (not= r row) (not= c col))]
                    (get-in cells [r c]))]
    (apply + neighbors)))

(defn tick
  "Returns the next generation of the cells."
  [cells]
  (let [height (count cells)
        width (count (first cells))]
    (vec (for [row (range height)]
           (vec (for [col (range width)]
                  (let [neighbors (count-neighbors cells row col)
                        current (get-in cells [row col])]
                    (if (and current (or (= neighbors 2) (= neighbors 3)))
                      true
                      (and (not current) (= neighbors 3)))))))))))