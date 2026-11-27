(ns connect)

(defn connect-winner
  "Returns the winner of the given connect board."
  [board]
  (let [rows (count board)
        cols (count (first board))
        find-path (fn [start-row start-col player]
                    (loop [queue [[start-row start-col]]
                           visited #{}]
                      (if (empty? queue)
                        nil
                        (let [ [row col] (first queue)
                               visited (conj visited [row col])]
                          (if (= (get-in board [row col]) player)
                            (if (= row (if (= player 'O) 0 (- rows 1)))
                              player
                              (recur (into (rest queue)
                                            (for [[r c] [[(dec row) (dec col)] [(dec row) col] [(dec row) (inc col)] [row (dec col)] [row (inc col)] [(inc row) (dec col)] [(inc row) col] [(inc row) (inc col)]]
                                                  :when (and (>= r 0) (< r rows) (>= c 0) (< c cols) (not (contains? visited [r c])))]
                                                [r c]))
                                            visited))
                            (recur (rest queue) visited))))))]
    (or (find-path (if (= (first (first board)) 'O) 0 (dec rows)) 0 'O)
        (find-path 0 (if (= (first (first board)) 'X) 0 (dec cols)) 'X))))