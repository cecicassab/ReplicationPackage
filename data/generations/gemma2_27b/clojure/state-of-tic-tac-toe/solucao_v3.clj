(defn gamestate
  "Returns the gamestate of a tic-tac-toe board."
  [board]
  (let [flat-board (flatten board)
        x-count (count (filter #(= % \X) flat-board))
        o-count (count (filter #(= % \O) flat-board))]
    (cond
      (not= (+ x-count o-count) (count flat-board))
      (throw (Exception. "Invalid board"))

      (or (> x-count o-count) (< x-count o-count))
      (throw (Exception. "Invalid board"))

      (and (= x-count o-count) (some #(= % \X) (last board)))
      (throw (Exception. "Invalid board"))

      :else
      (let [win-conditions [[0 1 2] [3 4 5] [6 7 8]
                           [0 3 6] [1 4 7] [2 5 8]
                           [0 4 8] [2 4 6]]]
        (if (some #(every? #(= (get flat-board %) \X) %) win-conditions)
          :win
          (if (some #(every? #(= (get flat-board %) \O) %) win-conditions)
            :win
            (if (= (count (filter #(not (nil? %)) flat-board)) 9)
              :draw
              :ongoing)))))))