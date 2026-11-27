(ns game-of-life)

(defn tick
  "Returns the next generation of the cells."
  [cells]
  (let [rows (count cells)
        cols (if (zero? rows) 0 (count (first cells)))]
    (if (zero? rows)
      cells
      (mapv (fn [i]
              (mapv (fn [j]
                      (let [current (get-in cells [i j])
                            deltas [[-1 -1] [-1 0] [-1 1]
                                    [0 -1]          [0 1]
                                    [1 -1]  [1 0] [1 1]]
                            live-neighbors (count (filter (fn [[di dj]]
                                                            (let [ni (+ i di)
                                                                  nj (+ j dj)]
                                                              (and (>= ni 0) (< ni rows)
                                                                   (>= nj 0) (< nj cols)
                                                                   (= 1 (get-in cells [ni nj])))))
                                                        deltas))]
                        (if current
                          (if (or (= live-neighbors 2) (= live-neighbors 3)) 1 0)
                          (if (= live-neighbors 3) 1 0))))
                    (range cols)))
            (range rows)))))