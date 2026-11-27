(ns game-of-life)

(defn count-live-neighbors [cells x y]
  (let [rows (count cells)
        cols (count (first cells))]
    (reduce (fn [acc [dx dy]]
              (+ acc (if (and (>= 0 (+ x dx) rows) (>= 0 (+ y dy) cols))
                      (if (= 1 (get-in cells [(+ x dx) (+ y dy)])) 1 0)
                      0)))
            0
            [[-1 -1] [-1 0] [-1 1] [0 -1] [0 1] [1 -1] [1 0] [1 1]])))

(defn tick [cells]
  (let [rows (count cells)
        cols (count (first cells))]
    (for [y (range rows)]
      (for [x (range cols)]
        (let [live-neighbors (count-live-neighbors cells x y)]
          (if (= 1 (get-in cells [y x]))
            (if (or (< live-neighbors 2) (> live-neighbors 3)) 0 1)
            (if (= live-neighbors 3) 1 0)))))))