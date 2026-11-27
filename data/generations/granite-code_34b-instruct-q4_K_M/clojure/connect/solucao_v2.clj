(ns connect)

(defn connect-winner
  "Returns the winner of the given connect board."
  [board]
  (let [lines (map set (partition 3 board))
        columns (apply map vector lines)
        diagonals (map set (partition 3 (map #(get-in board %) [[0 0] [1 1] [2 2]])))
        other-diagonals (map set (partition 3 (map #(get-in board %) [[2 0] [1 1] [0 2]])))
        all-lines (concat lines columns diagonals other-diagonals)]
    (cond
      ((apply clojure.set/union all-lines) #{:o}) :o
      ((apply clojure.set/union all-lines) #{:x}) :x
      :else nil)))