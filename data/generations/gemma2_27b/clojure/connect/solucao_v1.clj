(ns connect)

(defn connect-winner
  "Returns the winner of the given connect board."
  [board]
  (let [rows (count board)
        cols (count (first board))
        find-path (fn [start-row start-col player]
                     (loop [queue [[start-row start-col]]
                            visited #{[start-row start-col]}]
                       (if (empty? queue)
                         nil
                         (let [[row col] (first queue)
                               new-queue (rest queue)]
                           (cond
                             (= row 0 (dec rows)) player
                             (= col 0 (dec cols)) player
                             :else (doseq [[r c] [[(inc row) col] [(dec row) col] [row (inc col)] [row (dec col)]]]
                                      (when (and (>= r 0) (< r rows) (>= c 0) (< c cols)
                                                 (not (contains? visited [r c]))
                                                 (= (get (get board r) c) player))
                                        (recur (conj new-queue [r c]) (conj visited [r c]))))))))]
    (or (find-path 0 0 :O)
        (find-path 0 0 :X))))