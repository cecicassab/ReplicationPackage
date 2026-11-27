(ns poker)

(defn best-hands [hands]
  (let [rank-order [\2 \3 \4 \5 \6 \7 \8 \9 \T \J \Q \K \A]
        suit-order [\C \D \H \S]
        hand-ranks {:high-card 1
                     :one-pair 2
                     :two-pair 3
                     :three-of-a-kind 4
                     :straight 5
                     :flush 6
                     :full-house 7
                     :four-of-a-kind 8
                     :straight-flush 9
                     :royal-flush 10}
        card-rank (fn [card] (first card))
        card-suit (fn [card] (second card))
        rank-counts (fn [hand] (frequencies (map card-rank hand)))
        suit-counts (fn [hand] (frequencies (map card-suit hand)))
        sorted-ranks (fn [hand] (sort-by (comp #(.indexOf rank-order %) card-rank) hand))
        is-straight? (fn [hand] (let [ranks (map card-rank (sorted-ranks hand))]
                                   (or (every? true? (map #(= 1 (- %1 %2)) (rest ranks) ranks))
                                       (= ranks [\2 \3 \4 \5 \A]))))
        is-flush? (fn [hand] (= 1 (count (suit-counts hand))))
        is-royal-flush? (fn [hand] (and (is-flush? hand) (= [\T \J \Q \K \A] (map card-rank (sorted-ranks hand)))))
        is-straight-flush? (fn [hand] (and (is-straight? hand) (is-flush? hand)))
        is-four-of-a-kind? (fn [hand] (some #(= 4 %) (vals (rank-counts hand))))
        is-full-house? (fn [hand] (and (some #(= 3 %) (vals (rank-counts hand))) (some #(= 2 %) (vals (rank-counts hand)))))
        is-three-of-a-kind? (fn [hand] (some #(= 3 %) (vals (rank-counts hand))))
        is-two-pair? (fn [hand] (= 2 (count (filter #(= 2 %) (vals (rank-counts hand))))))
        is-one-pair? (fn [hand] (some #(= 2 %) (vals (rank-counts hand))))
        hand-value (fn [hand]
                     (cond
                       (is-royal-flush? hand) [(:royal-flush hand-ranks) []]
                       (is-straight-flush? hand) [(:straight-flush hand-ranks) (map card-rank (sorted-ranks hand))]
                       (is-four-of-a-kind? hand) [(:four-of-a-kind hand-ranks) (map card-rank (filter #(= 4 (second %)) (frequencies hand)))]
                       (is-full-house? hand) [(:full-house hand-ranks) (map card-rank (filter #(= 3 (second %)) (frequencies hand)))]
                       (is-flush? hand) [(:flush hand-ranks) (map card-rank (sorted-ranks hand))]
                       (is-straight? hand) [(:straight hand-ranks) (map card-rank (sorted-ranks hand))]
                       (is-three-of-a-kind? hand) [(:three-of-a-kind hand-ranks) (map card-rank (filter #(= 3 (second %)) (frequencies hand)))]
                       (is-two-pair? hand) [(:two-pair hand-ranks) (map card-rank (filter #(= 2 (second %)) (frequencies hand)))]
                       (is-one-pair? hand) [(:one-pair hand-ranks) (map card-rank (filter #(= 2 (second %)) (frequencies hand)))]
                       :else [(:high-card hand-ranks) (map card-rank (reverse (sorted-ranks hand)))]))
        compare-hands (fn [h1 h2] (let [[rank1 kicker1] (hand-value h1)
                                         [rank2 kicker2] (hand-value h2)]
                                     (if (= rank1 rank2)
                                       (compare kicker1 kicker2)
                                       (compare rank1 rank2)))]
    (map #(apply str %) (first (sort-by #(mapv (comp #(.indexOf rank-order %) str) %) (partition 2 (sort-by compare-hands hands)))))))