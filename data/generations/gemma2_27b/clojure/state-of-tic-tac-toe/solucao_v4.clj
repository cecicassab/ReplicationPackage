(defn gamestate
  "Returns the gamestate of a tic-tac-toe board."
  [board]
  (let [flat-board (flatten board)
        x-count (count (filter #(= % \X) flat-board))
        o-count (count (filter #(= % \O) flat-board))]
    (cond
      (not= (+ x-count o-count) (count flat-board)) :invalid
      (> x-count o-count) :invalid
      (= x-count o-count) (if (some #(= % \X) (map #(apply str %) (for [i (range 3) j (range 3)] [i j])))
                           :win
                           :ongoing)
      (= o-count (+ x-count 1)) (if (some #(= % \O) (map #(apply str %) (for [i (range 3) j (range 3)] [i j])))
                                   :win
                                   :ongoing)
      :else :invalid)))