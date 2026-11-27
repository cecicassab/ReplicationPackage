(ns state-of-tic-tac-toe)

(defn gamestate
  "Returns the gamestate of a tic-tac-toe board."
  [board]
  (let [rows (partition 3 board)
        cols (apply map vector rows)
        diags (map vector rows (reverse rows))
        diags2 (map vector cols (reverse cols))]
    (cond
      (some #(apply = %) rows) (if (= (first %) \X) :win :lose)
      (some #(apply = %) cols) (if (= (first %) \X) :win :lose)
      (some #(apply = %) diags) (if (= (first %) \X) :win :lose)
      (some #(apply = %) diags2) (if (= (first %) \X) :win :lose)
      (= (count (filter #(= \X %) board)) 9) :draw
      :else :ongoing)))