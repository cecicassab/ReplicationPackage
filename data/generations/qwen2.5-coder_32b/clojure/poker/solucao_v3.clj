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
                                   (or (every? (fn [[a b]] (= 1 (- (second a) (first a))))
                                           (map vector ranks (rest ranks)))
                                       (and (= (first ranks) \2) (= (last ranks) \A)))))
        is-flush? (fn [hand] (= 1 (count (suit-counts hand))))
        rank-seq (fn [hand] (vals (rank-counts hand)))
        hand-rank (fn [hand]
                    (let [ranks (rank-seq hand)
                          sorted-ranks (sort > ranks)]
                      (cond
                        (and (is-straight? hand) (is-flush? hand) (= (card-rank (last (sorted-ranks hand))) \A)) :royal-flush
                        (and (is-straight? hand) (is-flush? hand)) :straight-flush
                        (= [4 1] sorted-ranks) :four-of-a-kind
                        (= [3 2] sorted-ranks) :full-house
                        (is-flush? hand) :flush
                        (is-straight? hand) :straight
                        (= [3 1 1] sorted-ranks) :three-of-a-kind
                        (= [2 2 1] sorted-ranks) :two-pair
                        (= [2 1 1 1] sorted-ranks) :one-pair
                        :else :high-card)))
        rank-value (fn [hand] (let [rank (hand-rank hand)]
                                [(get hand-ranks rank) (map #(get rank-order %) (map card-rank (reverse (sorted-ranks hand))))]))
        best-rank (fn [hands] (apply max-key rank-value hands))]
    (filter #(= (rank-value %) (rank-value (best-rank hands))) hands)))