(ns connect)

(defn connect-winner
  "Returns the winner of the given connect board."
  [board]
  (let [rows (count board)
        cols (count (first board))
        directions [[1 0] [1 -1] [0 -1] [-1 -1] [-1 0] [0 1]]
        in-bounds? (fn [[r c]] (and (>= r 0) (< r rows) (>= c 0) (< c cols)))
        get-cell (fn [[r c]] (get-in board [r c]))
        flip-cell (fn [[r c] player] (assoc-in board [r c] player))
        flood-fill (fn flood-fill [r c player visited]
                     (when (and (in-bounds? [r c]) (not (contains? visited [r c])) (= (get-cell [r c]) player))
                       (let [new-visited (conj visited [r c])]
                         (doseq [[dr dc] directions]
                           (flood-fill (+ r dr) (+ c dc) player new-visited))
                         new-visited)))
        check-winner (fn [player]
                      (let [start-cells (filter (fn [c] (= (get-cell [0 c]) player)) (range cols))
                            visited (reduce (fn [acc c] (flood-fill 0 c player acc)) #{} start-cells)]
                        (some (fn [r] (= (get-cell [r 0]) player)) (range rows))))
        winner (if (check-winner "O") "O" (if (check-winner "X") "X" nil))]
    winner))