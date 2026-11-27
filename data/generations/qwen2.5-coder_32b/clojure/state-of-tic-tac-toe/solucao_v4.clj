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
        x-wins (some #(= [\X \X \X] %) lines)
        o-wins (some #(= [\O \O \O] %) lines)]
    (cond
      (or (and x-wins o-wins)
          (> (Math/abs (- x-count o-count)) 1)
          (and x-wins (> o-count x-count))
          (and o-wins (>= x-count o-count))) (throw (Exception. "Invalid board"))
      (or x-wins o-wins) (if x-wins "win" "win")
      (= 9 (+ x-count o-count)) "draw"
      :else "ongoing")))