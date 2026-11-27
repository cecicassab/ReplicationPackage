(ns connect)

(defn connect-winner
  "Returns the winner of the given connect board."
  [board]
  (let [rows (count board)
        cols (count (first board))
        o-win (atom nil)
        x-win (atom nil)]
    (doseq [row (range rows)]
      (doseq [col (range cols)]
        (let [cell (get-in board [row col])]
          (when (and cell (= cell \O))
            (swap! o-win #(or % (find-path board row col \O))))
          (when (and cell (= cell \X))
            (swap! x-win #(or % (find-path board row col \X)))))))
    (cond
      @o-win true \O
      @x-win true \X
      :else nil)))

(defn find-path
  "Recursively finds a path from a starting cell to a winning side."
  [board row col player]
  (if (or (zero? row) (>= row (count board)) (zero? col) (>= col (count (first board))))
    (case player
      \O (if (= row (dec (count board))) true false)
      \X (if (= col (dec (count (first board)))) true false))
    (let [cell (get-in board [row col])]
      (if (and cell (= cell player))
        (or (find-path board (dec row) col player)
            (find-path board (inc row) col player)
            (find-path board row (dec col) player)
            (find-path board row (inc col) player))
        false))))