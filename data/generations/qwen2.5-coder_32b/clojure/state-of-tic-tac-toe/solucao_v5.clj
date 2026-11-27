(ns state-of-tic-tac-toe)

(defn gamestate
  "Returns the gamestate of a tic-tac-toe board."
  [board]
  (let [lines (concat board
                      (apply map vector board)
                      [(map-indexed #(nth %2 %1) board)
                       (map-indexed #(nth %2 (- 2 %1)) board)])
        x-count (count (filter #(= % \X) (flatten board)))
        o-count (count (filter #(= % \O) (flatten board)))
        x-win (some #(every? #(= % \X) %) lines)
        o-win (some #(every? #(= % \O) %) lines)]
    (cond
      (or (> o-count x-count) (> (- x-count o-count) 1))
      (throw (Exception. "Invalid board: wrong turn order"))
      (and x-win o-win)
      (throw (Exception. "Invalid board: continued playing after win"))
      x-win
      "win"
      o-win
      "win"
      (and (not x-win) (not o-win) (< (+ x-count o-count) 9))
      "ongoing"
      :else
      "draw")))