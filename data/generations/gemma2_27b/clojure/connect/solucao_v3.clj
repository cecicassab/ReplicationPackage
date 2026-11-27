(ns connect)

(defn connect-winner
  "Returns the winner of the given connect board."
  [board]
  (let [rows (count board)
        cols (count (first board))
        o-win (fn [row col]
                (and (>= row 0) (< row rows)
                     (>= col 0) (< col cols)
                     (= (board row col) :o)))
        x-win (fn [row col]
                (and (>= row 0) (< row rows)
                     (>= col 0) (< col cols)
                     (= (board row col) :x)))
        find-path (fn [start-fn win-fn]
                    (loop [row (first (filter start-fn (range rows)))
                           col (first (filter (partial start-fn row) (range cols)))]
                      (if (win-fn row col)
                        true
                        (let [neighbors [[(dec row) (dec col)] [(dec row) col] [row (dec col)]
                                         [row (inc col)] [(inc row) (dec col)] [(inc row) col]]]
                          (if (some #(and (o-win (first %) (second %))
                                          (not (find-path start-fn win-fn))) neighbors)
                            false
                            (recur (first (filter #(o-win (first %) (second %)) neighbors))
                                   (second (first (filter #(o-win (first %) (second %)) neighbors))))))))))]
    (cond
      (find-path #(= % 0) o-win) :o
      (find-path #(= % (dec cols)) x-win) :x
      :else nil)))