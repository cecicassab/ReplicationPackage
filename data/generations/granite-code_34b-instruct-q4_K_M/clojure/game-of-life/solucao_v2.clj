(ns game-of-life)

(defn count-neighbors
  [row col matrix]
  (let [height (count matrix)
        width (count (first matrix))
        neighbors (for [x (range (max 0 (- row 1)) (min height (+ row 2)))
                        y (range (max 0 (- col 1)) (min width (+ col 2)))]
                    (when (and (not= x row) (not= y col))
                      (get-in matrix [x y])))]
    (count (filter true? neighbors))))

(defn tick
  [cells]
  (let [height (count cells)
        width (count (first cells))]
    (into [] (for [x (range height)]
               (into [] (for [y (range width)]
                          (let [neighbors (count-neighbors x y cells)]
                            (if (and (= 1 (get-in cells [x y])) (or (= 2 neighbors) (= 3 neighbors)))
                              true
                              (if (and (= 0 (get-in cells [x y])) (= 3 neighbors))
                                true
                                false))))))))))