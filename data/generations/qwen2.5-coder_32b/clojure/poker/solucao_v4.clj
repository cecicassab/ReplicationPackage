(ns poker)

(defn best-hands [hands]
  (let [rank-order {\2 2 \3 3 \4 4 \5 5 \6 6 \7 7 \8 8 \9 9 \T 10 \J 11 \Q 12 \K 13 \A 14}
        suit-order {\h 1 \d 2 \c 3 \s 4}
        hand-ranks (fn [hand]
                     (let [cards (map #(vector (rank-order (first %)) (suit-order (second %))) hand)
                           ranks (sort (map first cards))
                           suits (map second cards)
                           rank-counts (frequencies ranks)
                           sorted-rank-counts (sort-by val > (seq rank-counts))
                           is-straight? (or (every? #(= 1 %) (map - ranks (range (first ranks) (+ 5 (first ranks)))))
                                            (every? #(= 1 %) (map - ranks (range 10 15)))))
                       (cond
                         (and (= 5 (count (distinct suits))) is-straight?) :straight-flush
                         (= 4 (val (first sorted-rank-counts))) :four-of-a-kind
                         (= 3 (val (first sorted-rank-counts))) (if (= 2 (val (second sorted-rank-counts))) :full-house :three-of-a-kind)
                         (and (= 5 (count (distinct suits)))) :flush
                         is-straight? :straight
                         (= 3 (val (first sorted-rank-counts))) :three-of-a-kind
                         (= 2 (val (first sorted-rank-counts))) (if (= 2 (val (second sorted-rank-counts))) :two-pair :one-pair)
                         :else :high-card)))
        ranked-hands (map (fn [hand] [hand (hand-ranks hand)]) hands)
        best-rank (apply max-key second ranked-hands)]
    (map first (filter #(= (second %) (second best-rank)) ranked-hands))))