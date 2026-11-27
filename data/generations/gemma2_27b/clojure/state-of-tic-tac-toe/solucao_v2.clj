(defn gamestate
  "Returns the gamestate of a tic-tac-toe board."
  [board]
  (let [flat-board (flatten board)
        x-count (count (filter #(= % \X) flat-board))
        o-count (count (filter #(= % \O) flat-board))
        valid-board? (and (= (+ x-count o-count) (count flat-board))
                          (or (= x-count o-count) (= x-count (inc o-count))))]
    (if (not valid-board?)
      (throw (Exception. "Invalid board"))
      (let [win-conditions [[0 1 2] [3 4 5] [6 7 8]
                           [0 3 6] [1 4 7] [2 5 8]
                           [0 4 8] [2 4 6]]
            winner (first (filter #(every? #(= (flat-board %) \X) %) win-conditions))
            winner2 (first (filter #(every? #(= (flat-board %) \O) %) win-conditions))]
        (cond
          winner (do (println "Winner: X") :win)
          winner2 (do (println "Winner: O") :win)
          (= (count (filter #(not (nil? %)) flat-board)) 9) :draw
          :else :ongoing)))))