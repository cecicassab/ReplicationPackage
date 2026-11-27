(ns state-of-tic-tac-toe)

(defn gamestate
  "Returns the gamestate of a tic-tac-toe board."
  [board]
  (letfn [(has-won? [player]
            (or
             (some (fn [row] (every? #(= % player) row)) board)
             (some (fn [i]
                     (let [col (map (fn [row] (get-in row [i])) board)]
                       (every? #(= % player) col)))
                   (range 3))
             (every? #(= % player) [(get-in board [0 0]) (get-in board [1 1]) (get-in board [2 2])])
             (every? #(= % player) [(get-in board [0 2]) (get-in board [1 1]) (get-in board [2 0])])))
          (board-full? []
            (not (some nil? (flatten board))))
          (count-players []
            (let [xs (count (filter #(= % 'X') (flatten board)))
                  os (count (filter #(= % 'O') (flatten board)))]
              [xs os]))]
    (if (not (= 3 (count board)))
      (throw (Exception. "Invalid board: not 3 rows.")))
    (doseq [row board]
      (if (not (= 3 (count row)))
        (throw (Exception. "Invalid board: row does not have 3 elements."))))
    (let [[xs os] (count-players)]
      (if (not (or (= xs os) (= xs (inc os))))
        (throw (Exception. "Invalid board: wrong turn order.")))
      (let [x-wins (has-won? 'X')
            o-wins (has-won? 'O')]
        (if (and x-wins o-wins)
          (throw (Exception. "Invalid board: both players have winning lines.")))
        (if x-wins
          (if (not (= xs (inc os)))
            (throw (Exception. "Invalid board: X has a winning line but counts are wrong."))))
        (if o-wins
          (if (not (= xs os))
            (throw (Exception. "Invalid board: O has a winning line but counts are wrong."))))
        (if x-wins
          :win
          (if o-wins
            :win
            (if (board-full?)
              :draw
              :ongoing)))))))