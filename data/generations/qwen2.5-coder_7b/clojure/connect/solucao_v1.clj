(ns connect)

(defn connect-winner
  "Returns the winner of the given connect board."
  [board]
  (let [rows (count board)
        cols (count (first board))
        directions [[1 0] [1 -1] [0 -1] [-1 -1] [-1 0] [0 1]]
        in-bounds? (fn [[r c]] (and (>= r 0) (< r rows) (>= c 0) (< c cols)))
        flood-fill [player start-row start-col visited]
        (let [stack [[start-row start-col]]
              fill (fn [[r c]]
                     (doseq [d directions]
                       (let [nr (+ r (first d))
                             nc (+ c (second d))]
                         (when (and (in-bounds? [nr nc])
                                    (= (get-in board [nr nc]) player)
                                    (not (contains? visited [nr nc])))
                           (swap! visited conj [nr nc])
                           (swap! stack conj [nr nc])))))]
          (while (seq @stack)
            (fill (pop @stack)))))
    (let [player-connections (atom #{})
          check-connections [player]
          (fn []
            (doseq [r (range rows)]
              (doseq [c (range cols)]
                (when (= (get-in board [r c]) player)
                  (let [visited (atom #{[r c]})]
                    (flood-fill player r c visited)
                    (when (or (some (fn [[nr nc]] (= nr 0)) @visited)
                               (some (fn [[nr nc]] (= nr (dec rows))) @visited))
                      (swap! player-connections conj player))))))
          (check-connections "O")
          (check-connections "X")
          (if (seq @player-connections)
            (first @player-connections)
            nil))])