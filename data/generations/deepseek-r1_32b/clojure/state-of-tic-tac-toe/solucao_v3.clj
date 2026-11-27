(ns state-of-tic-tac-toe)

(defn gamestate
  "Returns the gamestate of a tic-tac-toe board."
  [board]
  (let [cells (flatten board)
        x (count (filter #(= % "X") cells))
        o (count (filter #(= % "O") cells))]
    (if (not (or (= x o) (= x (inc o))))
      (throw (Exception. "Invalid board: incorrect counts.")))
    (letfn [(has-won? [player]
              (or
               ;; Check rows
               (some (fn [row] (every? #(= % player) row)) board)
               ;; Check columns
               (some (fn [col]
                       (every? #(= % player) (map (fn [row] (row col)) board)))
                     (range 3))
               ;; Check diagonals
               (every? #(= % player) [(board 0 0) (board 1 1) (board 2 2)])
               (every? #(= % player) [(board 0 2) (board 1 1) (board 2 0)])))]
      (let [x-wins (has-won? "X")
            o-wins (has-won? "O")]
        (if (and x-wins o-wins)
          (throw (Exception. "Invalid board: both players have winning lines.")))
        (if (and x-wins (not (= x (inc o))))
          (throw (Exception. "Invalid board: X has won but counts are incorrect.")))
        (if (and o-wins (not (= x o)))
          (throw (Exception. "Invalid board: O has won but counts are incorrect.")))
        ;; Determine state
        (if (or x-wins o-wins)
          "win"
          (if (= (+ x o) 9)
            "draw"
            "ongoing"))))))