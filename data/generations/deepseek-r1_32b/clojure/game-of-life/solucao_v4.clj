(ns game-of-life)

(defn tick
  "Returns the next generation of the cells."
  [cells]
  (let [rows (count cells)
        cols (count (first cells))
        dirs [[-1 -1] [-1 0] [-1 1]
              [0 -1]          [0 1]
              [1 -1]  [1 0]  [1 1]]]
    (for [i (range rows)]
      (for [j (range cols)]
        (let [current (get-in cells [i j])
              live-neighbors (reduce + 0
                                      (for [dir dirs
                                            :let [ni (+ i (first dir))
                                                  nj (+ j (second dir))]
                                            :when (and (>= ni 0) (< ni rows)
                                                      (>= nj 0) (< nj cols))]
                                        (get-in cells [ni nj])))]

          (cond
            (and (= current 1) (or (= live-neighbors 2) (= live-neighbors 3))) 1
            (and (= current 0) (= live-neighbors 3)) 1
            :else 0)))))