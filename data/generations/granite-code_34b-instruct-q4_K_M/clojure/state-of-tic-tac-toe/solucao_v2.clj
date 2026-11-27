(ns state-of-tic-tac-toe)

(defn gamestate
  "Returns the gamestate of a tic-tac-toe board."
  [board]
  (let [rows (partition 3 board)
        cols (apply map vector rows)
        diags (map vector rows (reverse rows) cols (reverse cols))]
    (cond
      (some #(apply = %) rows cols diags) :win
      (= (flatten board) (repeat 9 nil)) :draw
      :else :ongoing)))