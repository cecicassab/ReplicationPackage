(ns connect)

(defn connect-winner
  "Returns the winner of the given connect board."
  [board]
  (let [rows (count board)
        cols (count (first board))
        directions [[0 1] [1 0] [1 1] [0 -1] [-1 0] [-1 -1]]
        in-bounds? (fn [[r c]] (and (>= r 0) (< r rows) (>= c 0) (< c cols)))
        get-cell (fn [[r c]] (get-in board [r c]))
        mark-cell (fn [board [r c] player] (assoc-in board [r c] player))
        flood-fill (fn flood-fill [board player start]
                     (let [stack [start]
                           visited (atom #{start})]
                       (while (seq stack)
                         (let [[r c] (peek stack)]
                           (when (and (in-bounds? [r c])
                                      (not (contains? @visited [r c]))
                                      (= (get-cell [r c]) player))
                             (swap! visited conj [r c])
                             (doseq [[dr dc] directions]
                               (let [new-r (+ r dr)
                                     new-c (+ c dc)]
                                 (when (and (in-bounds? [new-r new-c])
                                            (not (contains? @visited [new-r new-c])))
                                   (swap! stack conj [new-r new-c]))))))
                           (pop stack))))
                     board))
        check-winner (fn [board player]
                       (let [dummy-row (vec (repeat cols (str (char (+ (int \A) player)))))
                             dummy-board (into (vec (repeat rows nil)) (map (fn [_] dummy-row) rows))]
                         (some (fn [r] (some (fn [c] (= (get-cell [r c]) player)) (range cols)))
                               (range rows))
                               (some (fn [c] (some (fn [r] (= (get-cell [r c]) player)) (range rows)))
                                     (range cols))
                               (some (fn [r] (some (fn [c] (= (get-cell [r c]) player)) (range cols)))
                                     (range rows))
                               (some (fn [c] (some (fn [r] (= (get-cell [r c]) player)) (range rows)))
                                     (range cols))
                               (some (fn [r] (some (fn [c] (= (get-cell [r c]) player)) (range cols)))
                                     (range rows))
                               (some (fn [c] (some (fn [r] (= (get-cell [r c]) player)) (range rows)))
                                     (range cols)))))
        winner (some (fn [player] (if (check-winner board player) player nil))
                      (range 2))]
    winner))