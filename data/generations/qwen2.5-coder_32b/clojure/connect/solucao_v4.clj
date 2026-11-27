(ns connect)

(defn connect-winner
  "Returns the winner of the given connect board."
  [board]
  (let [rows (count board)
        cols (count (first board))
        directions [[0 1] [1 0] [1 -1] [0 -1] [-1 0] [-1 1]]
        in-bounds? (fn [r c] (and (>= r 0) (< r rows) (>= c 0) (< c cols)))
        find-path (fn [player start-positions visited]
                    (loop [queue start-positions]
                      (when-let [current (seq queue)]
                        (let [[r c] (first current)]
                          (if (and (= player \O) (= c (dec cols)))
                            player
                            (if (and (= player \X) (= r (dec rows)))
                              player
                              (recur (concat (rest current)
                                             (for [[dr dc] directions
                                                   :let [nr (+ r dr)
                                                         nc (+ c dc)]
                                                   :when (and (in-bounds? nr nc)
                                                              (= (get-in board [nr nc]) player)
                                                              (not ((set visited) [nr nc])))]
                                               [nr nc]))
                              (conj visited [r c]))))))]
    (or (find-path \O (for [r (range rows) :when (= (get-in board [r 0]) \O)] [r 0]) #{})
        (find-path \X (for [c (range cols) :when (= (get-in board [0 c]) \X)] [0 c]) #{})
        nil)))