(ns game-of-life)

(defn count-live-neighbors [cells [x y]]
  (let [rows (count cells)
        cols (count (first cells))]
    (reduce (fn [acc [dx dy]]
              (let [nx (+ x dx)
                    ny (+ y dy)]
                (if (and (>= nx 0) (< nx rows) (>= ny 0) (< ny cols))
                  (if (= (cells nx ny) 1) (inc acc) acc)
                  acc)))
            0
            [[-1 -1] [-1 0] [-1 1] [0 -1] [0 1] [1 -1] [1 0] [1 1]])))

(defn tick [cells]
  (let [rows (count cells)
        cols (count (first cells))]
    (for [y (range rows)
          x (range cols)]
      (let [live-neighbors (count-live-neighbors cells [x y])]
        (if (= (cells x y) 1)
          (if (or (< live-neighbors 2) (> live-neighbors 3)) 0 1)
          (if (= live-neighbors 3) 1 0)))))