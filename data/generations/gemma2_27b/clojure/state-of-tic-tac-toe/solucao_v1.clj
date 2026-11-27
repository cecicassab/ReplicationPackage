(defn gamestate
  "Returns the gamestate of a tic-tac-toe board."
  [board]
  (let [flat-board (flatten board)
        x-count (count (filter #(= % \X) flat-board))
        o-count (count (filter #(= % \O) flat-board))]
    (cond
      (not= (count flat-board) 9) (throw (Exception. "Invalid board size"))
      (or (> x-count o-count) (< x-count o-count)) (throw (Exception. "Invalid turn order"))
      (= x-count o-count) :ongoing
      :else
      (let [win-conditions [[0 1 2] [3 4 5] [6 7 8] [0 3 6] [1 4 7] [2 5 8] [0 4 8] [2 4 6]]]
        (if (some #(every? #(= (get flat-board %) \X) %) win-conditions)
          :win
          (if (some #(every? #(= (get flat-board %) \O) %) win-conditions)
            :win
            :draw)))))))