(ns state-of-tic-tac-toe)

(defn gamestate
  "Returns the gamestate of a tic-tac-toe board."
  [board]
  (let [rows board
        cols (apply map vector rows)
        diags [[(first (first rows)) (second (second rows)) (last (last rows))]
               [(last (first rows)) (second (second rows)) (first (last rows))]]
        lines (concat rows cols diags)
        count-marks (fn [mark] (count (filter #{mark} (flatten board))))
        x-count (count-marks "X")
        o-count (count-marks "O")
        win? (fn [marks] (some #{marks} lines))
        x-win (win? "XXX")
        o-win (win? "OOO")
        valid-turns? (and (<= o-count x-count) (<= x-count (inc o-count)))
        valid-game? (or (not x-win) (not o-win))
        full-board? (= 9 (+ x-count o-count))]
    (cond
      (not valid-turns?) (throw (Exception. "Invalid turn order"))
      (and x-win o-win) (throw (Exception. "Game continued after win"))
      (not valid-game?) (throw (Exception. "Invalid game state"))
      x-win :win
      o-win :win
      full-board? :draw
      :else :ongoing)))