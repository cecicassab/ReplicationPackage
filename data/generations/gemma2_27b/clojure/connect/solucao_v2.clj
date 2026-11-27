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
                              visited (conj visited [row col])]
                          (if (= (get-in board [row col]) player)
                            (if (or (= row 0) (= row (dec rows)))
                              player
                              (recur (into (rest queue)
                                            (for [[r c] [[(dec row) col] [(inc row) col] [row (dec col)] [row (inc col)]]]
                                              (when (and (>= r 0) (< r rows) (>= c 0) (< c cols) (not (contains? visited [r c])))
                                                [r c]))))
                            (recur (rest queue)))))))
        o-path (find-path (dec rows) 0 \O)
        x-path (find-path 0 (dec cols) \X)]
    (cond
      o-path \O
      x-path \X
      :else nil)))