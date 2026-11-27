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
        x-win? (some #(= [\X \X \X] %) lines)
        o-win? (some #(= [\O \O \O] %) lines)]
    (cond
      (or (and x-win? o-win?)
          (> (Math/abs (- x-count o-count)) 1)
          (and x-win? (> o-count x-count))
          (and o-win? (>= x-count o-count))) (throw (Exception. "Invalid board"))
      (or x-win? o-win?) (if x-win? :win :win)
      (= 9 (+ x-count o-count)) :draw
      :else :ongoing)))