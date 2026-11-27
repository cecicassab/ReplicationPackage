(ns state-of-tic-tac-toe)

(defn gamestate
  "Returns the gamestate of a tic-tac-toe board."
  [board]
  (let [rows (partition 3 board)
        cols (apply map vector rows)
        diags [(map #(board % %) (range 3))
               (map #(board % (- 2 %)) (range 3))]
        all-lines (concat rows cols diags)]
    (cond
      (some #(= (apply distinct %) ["X"]) all-lines) "X wins"
      (some #(= (apply distinct %) ["O"]) all-lines) "O wins"
      (every? some? board) "Draw"
      :else "Ongoing")))