(ns state-of-tic-tac-toe)

(defn gamestate
  "Returns the gamestate of a tic-tac-toe board."
  [board]
  (cond
    (invalid-board? board) (throw (ex-info "Invalid board" {:board board}))
    (draw? board) :draw
    (win? board) :win
    :else :ongoing))

(defn invalid-board? [board]
  (or (wrong-turn-order? board) (continued-playing-after-win? board)))

(defn wrong-turn-order? [board]
  (some #(= \O %) (flatten board)))

(defn continued-playing-after-win? [board]
  (and (win? board) (some #(not= \space %) (flatten board))))

(defn draw? [board]
  (= 9 (count (filter #(= \space %) (flatten board)))))

(defn win? [board]
  (or (row-win? board) (column-win? board) (diagonal-win? board)))

(defn row-win? [board]
  (some #(= [\X \X \X] %) board))

(defn column-win? [board]
  (some #(= [\X \X \X] %) (apply map vector board)))

(defn diagonal-win? [board]
  (or (= [\X \X \X] (map #(get-in board %) [[0 0] [1 1] [2 2]]))
      (= [\X \X \X] (map #(get-in board %) [[0 2] [1 1] [2 0]]))))