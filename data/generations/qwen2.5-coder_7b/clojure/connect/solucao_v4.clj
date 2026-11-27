(ns connect)

(defn connect-winner
  "Returns the winner of the given connect board."
  [board]
  (let [height (count board)
        width (count (first board))
        directions [[1 0] [1 -1] [0 -1] [-1 -1] [-1 0] [0 1]]
        in-bounds? (fn [[x y]] (and (>= x 0) (< x height) (>= y 0) (< y width)))
        get-cell (fn [[x y]] (get-in board [x y]))
        opposite-side? (fn [player side] (or (and (= player "O") (= side "bottom")) (and (= player "X") (= side "right"))))
        flood-fill [player side visited x y]
          (if (or (not (in-bounds? [x y])) (not= (get-cell [x y]) player) (contains? visited [x y]))
            visited
            (let [new-visited (conj visited [x y])]
              (reduce (fn [v dir] (flood-fill player side v (+ x (dir 0)) (+ y (dir 1)))) new-visited directions))))
        check-win [player side]
          (let [visited (flood-fill player side #{} 0 (if (= side "top") 0 (dec height)))]
            (some (fn [y] (opposite-side? player (get-cell [(if (= side "top") (dec height) 0) y]))) visited)))]
    (if (or (check-win "O" "top") (check-win "X" "right"))
      (if (check-win "O" "top") "O" "X")
      "None")))