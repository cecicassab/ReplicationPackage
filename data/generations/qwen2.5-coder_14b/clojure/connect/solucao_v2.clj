(ns connect)

(defn connect-winner
  "Returns the winner of the given connect board."
  [board]
  (let [width (count (first board))
        height (count board)
        directions [[0 1] [1 0] [1 1] [1 -1]]
        visited (atom {})
        in-bounds? (fn [[x y]] (and (>= x 0) (< x width) (>= y 0) (< y height)))
        get-neighbors (fn [[x y]]
                       (filter in-bounds?
                              (for [[dx dy] directions]
                                [(+ x dx) (+ y dy)])))
        dfs (fn [player pos]
              (let [key (str pos)]
                (when (and (not (contains? @visited key))
                           (= player (get-in board pos)))
                  (swap! visited assoc key true)
                  (every? identity
                          (map #(dfs player %) (get-neighbors pos))))))
        check-top-bottom (fn []
                          (let [top-row (for [x (range width)] [x 0])
                                bottom-row (for [x (range width)] [x (dec height))]
                                o-win (some #(dfs \O %) top-row)
                                x-win (some #(dfs \X %) bottom-row)]
                            (cond
                              o-win \O
                              x-win \X
                              :else nil)))
        check-left-right (fn []
                          (let [left-col (for [y (range height)] [0 y])
                                right-col (for [y (range height)] [(dec width) y])]
                                o-win (some #(dfs \O %) left-col)
                                x-win (some #(dfs \X %) right-col)]
                            (cond
                              o-win \O
                              x-win \X
                              :else nil)))]
    (or (check-top-bottom) (check-left-right))))