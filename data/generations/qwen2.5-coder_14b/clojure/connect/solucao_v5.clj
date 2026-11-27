(ns connect)

(defn connect-winner
  "Returns the winner of the given connect board."
  [board]
  (let [height (count board)
        width (count (first board))
        directions [[0 1] [1 0] [1 1] [1 -1]]
        visited (atom {})
        in-bounds? (fn [[x y]] (and (>= x 0) (< x height) (>= y 0) (< y width)))
        get-neighbors (fn [[x y]] (filter in-bounds? (map (fn [[dx dy]] [(+ x dx) (+ y dy)]) directions)))
        dfs (fn [player x y]
              (when (and (in-bounds? [x y]) (not (get @visited [x y])) (#{player} (get-in board [x y])))
                (swap! visited assoc [x y] true)
                (let [neighbors (get-neighbors [x y])]
                  (when (some (fn [[nx ny]] (dfs player nx ny)) neighbors)
                    true))))
        check-top-bottom (fn [player]
                          (some (fn [y] (dfs player 0 y)) (range width)))
        check-left-right (fn [player]
                          (some (fn [x] (dfs player x 0)) (range height)))]
    (cond
      (check-top-bottom \O) \O
      (check-left-right \X) \X
      :else nil)))