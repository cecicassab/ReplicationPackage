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
                      (when-let [pos (seq queue)]
                        (let [[r c] (first pos)
                              new-visited (conj visited [r c])]
                          (if (or (and (= player \O) (= r (dec rows)))
                                  (and (= player \X) (= c (dec cols))))
                            player
                            (recur (reduce (fn [q [dr dc]]
                                             (let [nr (+ r dr)
                                                   nc (+ c dc)]
                                               (if (and (in-bounds? nr nc)
                                                        (= (get-in board [nr nc]) player)
                                                        (not (contains? new-visited [nr nc])))
                                                 (conj q [nr nc])
                                                 q)))
                                           (rest queue)
                                           directions))))))]
    (or (find-path \O (for [c (range cols)
                             :when (= (get-in board [0 c]) \O)]
                         [0 c])
            #{})
        (find-path \X (for [r (range rows)
                             :when (= (get-in board [r 0]) \X)]
                         [r 0])
            #{})
        nil)))