(ns connect)

(defn connect-winner
  "Returns the winner of the given connect board."
  [board]
  (let [height (count board)
        width (count (first board))
        directions [[1 0] [0 1] [-1 1] [0 -1] [1 -1] [-1 0]]
        visited (atom {})
        in-bounds? (fn [x y] (and (>= x 0) (< x width) (>= y 0) (< y height)))
        get-cell (fn [x y] (get-in board [y x]))
        mark-visited (fn [x y] (swap! visited assoc [x y] true))
        is-visited? (fn [x y] (get @visited [x y]))
        neighbors (fn [x y] (filter (fn [[nx ny]] (and (in-bounds? nx ny) (not (is-visited? nx ny)))) (map (fn [[dx dy]] [(+ x dx) (+ y dy)]) directions)))
        dfs (fn [player x y]
              (when (and (in-bounds? x y) (not (is-visited? x y)) (= (get-cell x y) player))
                (mark-visited x y)
                (let [ns (neighbors x y)]
                  (if (or (and (= player \O) (= y (- height 1))) (and (= player \X) (= x (- width 1))))
                    player
                    (some dfs ns)))))
        check-player (fn [player start-x start-y]
                      (dfs player start-x start-y))]
    (cond
      (some (fn [y] (check-player \O 0 y)) (range height)) \O
      (some (fn [x] (check-player \X x 0)) (range width)) \X
      :else nil)))