(ns poker)

(defn best-hands [hands]
  (let [rank-order {\2 2 \3 3 \4 4 \5 5 \6 6 \7 7 \8 8 \9 9 \T 10 \J 11 \Q 12 \K 13 \A 14}
        suit-order {\h 1 \c 2 \d 3 \s 4}
        hand-ranks (fn [hand]
                     (let [cards (map #(vector (rank-order (first %)) (suit-order (second %))) hand)
                           ranks (sort (map first cards))
                           suits (map second cards)
                           rank-counts (frequencies ranks)
                           sorted-rank-counts (sort-by second > rank-counts)
                           is-straight? (or (apply = (range (first ranks) (+ 5 (first ranks))))
                                            (apply = (range 2 7)))
                           is-flush? (apply = suits)
                           is-straight-flush? (and is-straight? is-flush?)
                           is-four-of-a-kind? (some #(= 4 (second %)) sorted-rank-counts)
                           is-full-house? (and (some #(= 3 (second %)) sorted-rank-counts)
                                               (some #(= 2 (second %)) sorted-rank-counts))
                           is-three-of-a-kind? (some #(= 3 (second %)) sorted-rank-counts)
                           is-two-pair? (>= (count (filter #(= 2 (second %)) sorted-rank-counts)) 2)
                           is-one-pair? (some #(= 2 (second %)) sorted-rank-counts)
                           rank (cond
                                  is-straight-flush? 8
                                  is-four-of-a-kind? 7
                                  is-full-house? 6
                                  is-flush? 5
                                  is-straight? 4
                                  is-three-of-a-kind? 3
                                  is-two-pair? 2
                                  is-one-pair? 1
                                  :else 0)]
                       [rank sorted-rank-counts]))
        ranked-hands (map #(vector (hand-ranks %) %) hands)
        best-rank (apply max (map first ranked-hands))]
      (map second (filter #(= (first %) best-rank) ranked-hands))))