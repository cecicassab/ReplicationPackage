(ns state-of-tic-tac-toe)

(defn gamestate
  "Returns the gamestate of a tic-tac-toe board."
  [board]
  (let [x (count (filter #(= % 'X') (flatten board)))
        o (count (filter #(= % 'O') (flatten board)))
        winning? (fn [player]
                   (let [rows (map (fn [row] (every? #(= % player) row)) board)
                         cols (map (fn [i] (every? #(= % player) (map (fn [row] (row i)) board))) (range 3))
                         diag1 (every? #(= % player) [(board 0 0) (board 1 1) (board 2 2)])
                         diag2 (every? #(= % player) [(board 0 2) (board 1 1) (board 2 0)])]
                     (or (some true? rows) (some true? cols) diag1 diag2)))]
    (let [x-wins (winning? 'X')
          o-wins (winning? 'O')]
      (cond
        (not (or (= x o) (= x (inc o)))) (throw (Exception. "Invalid board: incorrect counts."))
        (and x-wins o-wins) (throw (Exception. "Invalid board: both players can't win."))
        (and x-wins (not (= x (inc o)))) (throw (Exception. "Invalid board: X can't win with these counts."))
        (and o-wins (not (= x o))) (throw (Exception. "Invalid board: O can't win with these counts."))
        )
      (if (or x-wins o-wins)
        :win
        (if (= (+ x o) 9)
          :draw
          :ongoing
          )
        )
      )
    )
  )