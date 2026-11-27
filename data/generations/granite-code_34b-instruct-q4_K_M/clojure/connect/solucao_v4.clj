(ns connect)

(defn connect-winner
  "Returns the winner of the given connect board."
  [board]
  (let [lines (map set (partition 3 board))
        columns (apply map vector lines)
        diagonals [(set (map #(get-in board %) [[0 0] [1 1] [2 2]]))
                   (set (map #(get-in board %) [[0 2] [1 1] [2 0]]))]
        players (distinct (apply concat board))
        check-lines (fn [lines] (some #(= % players) lines))
        check-diagonals (fn [diagonals] (some #(= % players) diagonals))]
    (or (check-lines lines) (check-lines columns) (check-diagonals diagonals))))