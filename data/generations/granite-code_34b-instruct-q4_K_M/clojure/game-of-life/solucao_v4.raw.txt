(ns game-of-life)

(defn tick
  "Returns the next generation of the cells."
  [cells]
  (let [height (count cells)
        width (count (first cells))
        get-cell (fn [x y] (if (and (>= x 0) (< x width) (>= y 0) (< y height)) (get-in cells [y x]) 0))]
    (vec (for [y (range height)]
           (vec (for [x (range width)]
                  (let [alive (get-cell x y)
                        neighbors (reduce + (for [dx [-1 0 1] dy [-1 0 1] :when (not= 0 dx dy)] (get-cell (+ x dx) (+ y dy))))]
                    (if (or (= 2 alive) (and (= 3 alive) (= 3 neighbors))) 1 0))))))))