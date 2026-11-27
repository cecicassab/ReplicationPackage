(ns game-of-life)

(defn count-live-neighbors [cells x y]
  (let [rows (count cells)
        cols (count (first cells))]
    (reduce + (map (fn [dx dy]
                      (let [nx (+ x dx)
                            ny (+ y dy)]
                        (if (and (>= nx 0) (< nx rows) (>= ny 0) (< ny cols))
                          (if (= (cells nx ny) 1) 1 0)
                          0)))
                    [-1 -1 -1 0 1 1 1]
                    [-1 0 1 -1 1 -1 0]))))

(defn tick [cells]
  (let [rows (count cells)
        cols (count (first cells))]
    (for [y (range rows)
          x (range cols)]
      (let [live-neighbors (count-live-neighbors cells x y)
            current-cell (cells x y)]
        (if (or (and (= current-cell 1) (or (= live-neighbors 2) (= live-neighbors 3)))
                (and (= current-cell 0) (= live-neighbors 3)))
          1
          0)))))