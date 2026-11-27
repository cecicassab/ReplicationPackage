(ns state-of-tic-tac-toe)

(defn gamestate
  "Returns the gamestate of a tic-tac-toe board."
  [board]
  (let [rows board
        cols (apply map vector rows)
        diags [[(first (first rows)) (second (second rows)) (last (last rows))]
               [(last (first rows)) (second (second rows)) (first (last rows))]]
        lines (concat rows cols diags)
        x-count (count (filter #{\X} (flatten board)))
        o-count (count (filter #{\O} (flatten board)))
        win? (fn [player]
               (some #(= 3 (count (filter #{player} %))) lines))
        valid-turns? (and (<= o-count x-count) (<= x-count (inc o-count)))
        valid-game? (or (not (win? \X)) (not (win? \O)))
        win-state (cond
                   (win? \X) :win
                   (win? \O) :win
                   :else nil)
        draw-state (if (and (not win-state) (= 9 (count (filter #{\X} (flatten board)))))
                    :draw
                    nil)]
    (cond
      (not valid-turns?) (throw (Exception. "Invalid turn order"))
      (not valid-game?) (throw (Exception. "Game continued after win"))
      win-state win-state
      draw-state draw-state
      :else :ongoing)))