(ns state-of-tic-tac-toe)

(defn- count-marks [board mark]
  (->> board
       (mapcat identity)
       (filter #{mark})
       count))

(defn- valid-turn-order? [board]
  (let [x-count (count-marks board \X)
        o-count (count-marks board \O)]
    (and (<= o-count x-count)
         (<= x-count (inc o-count)))))

(defn- winning-lines [board]
  [[(nth board 0) (nth board 1) (nth board 2)]
   [(nth board 3) (nth board 4) (nth board 5)]
   [(nth board 6) (nth board 7) (nth board 8)]
   [(nth board 0) (nth board 3) (nth board 6)]
   [(nth board 1) (nth board 4) (nth board 7)]
   [(nth board 2) (nth board 5) (nth board 8)]
   [(nth board 0) (nth board 4) (nth board 8)]
   [(nth board 2) (nth board 4) (nth board 6)]])

(defn- winning? [board mark]
  (some #(every? #{mark} %) (winning-lines board)))

(defn- game-ended? [board]
  (or (winning? board \X)
      (winning? board \O)
      (= 9 (count-marks board \X))))

(defn- invalid-game? [board]
  (or (not (valid-turn-order? board))
      (and (game-ended? board) (not= 9 (count-marks board \X)))))

(defn gamestate
  "Returns the gamestate of a tic-tac-toe board."
  [board]
  (cond
    (invalid-game?) (throw (Exception. "Invalid game state"))
    (winning? board \X) :win
    (winning? board \O) :win
    (= 9 (count-marks board \X)) :draw
    :else :ongoing))