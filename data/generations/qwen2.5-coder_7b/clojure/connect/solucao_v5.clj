(ns connect)

(defn connect-winner
  "Returns the winner of the given connect board."
  [board]
  (let [rows (count board)
        cols (count (first board))
        directions [[0 1] [1 0] [1 1] [0 -1] [-1 0] [-1 -1]]
        in-bounds? (fn [[r c]] (and (>= r 0) (< r rows) (>= c 0) (< c cols)))
        get-cell (fn [[r c]] (get-in board [r c]))
        flood-fill (fn flood-fill [r c player visited]
                      (when (and (in-bounds? [r c]) (not (contains? visited [r c])) (= (get-cell [r c]) player))
                        (recur r c player (conj visited [r c]))
                        (doseq [[dr dc] directions]
                          (recur (+ r dr) (+ c dc) player visited))))
        check-winner (fn [player]
                      (let [start-cells (filter (fn [c] (= (get-cell [0 c]) player)) (range cols))]
                        (some (fn [c] (flood-fill 0 c player #{}) start-cells))))
        winner (if (check-winner \O) \O (if (check-winner \X) \X nil))]
    winner))