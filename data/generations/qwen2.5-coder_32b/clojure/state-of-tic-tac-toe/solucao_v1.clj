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
        o-win (some #(every? #(= % \O) %) lines)
        invalid-turns (or (> o-count x-count) (> (- x-count o-count) 1))
        invalid-game (or (and x-win o-win) (and x-win (> o-count (- x-count 1))) (and o-win (> x-count o-count)))]
    (cond
      invalid-turns (throw (Exception. "Invalid turn order"))
      invalid-game (throw (Exception. "Game played after win"))
      x-win :win
      o-win :win
      (= 9 (+ x-count o-count)) :draw
      :else :ongoing)))