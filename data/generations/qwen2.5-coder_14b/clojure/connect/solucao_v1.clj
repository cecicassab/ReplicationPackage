(ns connect)

(defn connect-winner
  "Returns the winner of the given connect board."
  [board]
  (let [height (count board)
        width (count (first board))
        directions [[0 1] [1 1] [1 0]]
        visited (atom #{})
        in-bounds? (fn [[x y]] (and (>= x 0) (< x height) (>= y 0) (< y width)))
        get-neighbors (fn [[x y]] (filter in-bounds? (map (fn [[dx dy]] [(+ x dx) (+ y dy)]) directions)))
        dfs (fn [player x y]
              (when (and (in-bounds? [x y]) (not (contains? @visited [x y])))
                (swap! visited conj [x y])
                (if (or (and (= player \O) (= y (- width 1)))
                        (and (= player \X) (= x (- height 1))))
                  true
                  (some (fn [[nx ny]] (dfs player nx ny)) (get-neighbors [x y])))))
        check-player (fn [player start-x start-y]
                      (some (fn [y] (dfs player start-x y)) (range height)))]
    (cond
      (check-player \O 0 0) \O
      (check-player \X 0 0) \X
      :else nil)))