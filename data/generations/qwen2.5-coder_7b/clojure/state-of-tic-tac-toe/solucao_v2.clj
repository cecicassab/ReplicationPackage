(ns state-of-tic-tac-toe)

(defn gamestate
  "Returns the gamestate of a tic-tac-toe board."
  [board]
  (let [rows (partition 3 board)
        cols (apply mapv vector rows)
        diags [(mapv nth board [0 4 8]) (mapv nth board [2 4 6])]
        all-lines (concat rows cols diags)]
    (cond
      (some #(= % ["X" "X" "X"]) all-lines) "X wins"
      (some #(= % ["O" "O" "O"]) all-lines) "O wins"
      (every? some? board) "Draw"
      :else "Ongoing")))