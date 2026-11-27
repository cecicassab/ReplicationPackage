(ns state-of-tic-tac-toe)

(defn gamestate
  "Returns the gamestate of a tic-tac-toe board."
  [board]
  (let [rows (partition 3 board)
        cols (apply map vector rows)
        diags [(map nth (range 3) board) (map nth (range 2 -1 -1) board)]
        lines (concat rows cols diags)]
    (cond
      (some #(= % ["X" "X" "X"]) lines) "win"
      (some #(= % ["O" "O" "O"]) lines) "win"
      (some #{nil} board) "ongoing"
      :else "draw")))