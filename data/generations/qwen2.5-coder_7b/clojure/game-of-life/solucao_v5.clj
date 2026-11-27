(ns game-of-life)

(defn count-live-neighbors [cells x y]
  (let [rows (count cells)
        cols (count (first cells))]
    (reduce + (for [dx [-1 0 1]
                    dy [-1 0 1]
                    :when (and (not= dx 0 or dy 0)
                               (>= 0 (+ x dx) rows)
                               (>= 0 (+ y dy) cols))]
                (if (= 1 (get-in cells [(+ x dx) (+ y dy)])) 1 0)))))

(defn tick [cells]
  (let [rows (count cells)
        cols (count (first cells))]
    (for [x (range rows)
          y (range cols)]
      (let [live-neighbors (count-live-neighbors cells x y)
            current-cell (get-in cells [x y])]
        (if (or (and current-cell (= live-neighbors 2))
                (and (not current-cell) (= live-neighbors 3)))
          1
          0)))))