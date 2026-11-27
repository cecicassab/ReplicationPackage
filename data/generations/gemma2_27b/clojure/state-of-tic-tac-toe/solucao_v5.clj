(defn gamestate
  "Returns the gamestate of a tic-tac-toe board."
  [board]
  (let [flat-board (flatten board)
        x-count (count (filter #(= % \X) flat-board))
        o-count (count (filter #(= % \O) flat-board))]
    (cond
      (or (> x-count o-count) (< x-count o-count))
      (throw (Exception. "Invalid turn order"))
      (= x-count o-count)
      (if (some #(= % \X) (map #(apply str %) (map list (take 3 flat-board) (take 3 (drop 3 flat-board)) (take 3 (drop 6 flat-board))))))
        :win
        (if (some #(= % \O) (map #(apply str %) (map list (take 3 flat-board) (take 3 (drop 3 flat-board)) (take 3 (drop 6 flat-board))))))
          :win
          (if (or (= (nth flat-board 0) (nth flat-board 4) (nth flat-board 8))
                   (= (nth flat-board 2) (nth flat-board 4) (nth flat-board 6)))
            (if (= (nth flat-board 0) \X) :win :win)
            :ongoing))))
      :else
      :draw)))