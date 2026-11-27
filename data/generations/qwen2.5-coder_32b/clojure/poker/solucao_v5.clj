(ns poker)

(defn best-hands [hands]
  (let [rank-order {\2 2 \3 3 \4 4 \5 5 \6 6 \7 7 \8 8 \9 9 \T 10 \J 11 \Q 12 \K 13 \A 14}
        suit-order {\h 1 \d 2 \c 3 \s 4}
        hand-ranks [[1 "High Card"] [2 "One Pair"] [3 "Two Pairs"] [4 "Three of a Kind"] [5 "Straight"] [6 "Flush"] [7 "Full House"] [8 "Four of a Kind"] [9 "Straight Flush"] [10 "Royal Flush"]]
        rank-counts (fn [hand] (frequencies (map first hand)))
        suit-counts (fn [hand] (frequencies (map second hand)))
        straight? (fn [hand] (let [ranks (sort (map rank-order (map first hand)))]
                                (or (apply = (map - (rest ranks) ranks)) ;; normal straight
                                    (= (take 4 ranks) [2 3 4 5] (last ranks) 14)))) ;; ace-low straight
        flush? (fn [hand] (= 1 (count (suit-counts hand))))
        royal-flush? (fn [hand] (and (flush? hand) (= (sort (map rank-order (map first hand))) [10 11 12 13 14])))
        straight-flush? (fn [hand] (and (straight? hand) (flush? hand)))
        four-of-a-kind? (fn [hand] (some #(= 4 %) (vals (rank-counts hand))))
        full-house? (fn [hand] (and (some #(= 3 %) (vals (rank-counts hand))) (some #(= 2 %) (vals (rank-counts hand)))))
        three-of-a-kind? (fn [hand] (some #(= 3 %) (vals (rank-counts hand))))
        two-pairs? (fn [hand] (let [pairs (filter #(= 2 %) (vals (rank-counts hand)))] (= 2 (count pairs))))
        one-pair? (fn [hand] (some #(= 2 %) (vals (rank-counts hand))))
        high-card (fn [hand] (apply max (map rank-order (map first hand))))
        hand-value (fn [hand]
                     (cond
                       (royal-flush? hand) [10 (high-card hand)]
                       (straight-flush? hand) [9 (high-card hand)]
                       (four-of-a-kind? hand) [8 (high-card hand)]
                       (full-house? hand) [7 (high-card hand)]
                       (flush? hand) [6 (high-card hand)]
                       (straight? hand) [5 (high-card hand)]
                       (three-of-a-kind? hand) [4 (high-card hand)]
                       (two-pairs? hand) [3 (high-card hand)]
                       (one-pair? hand) [2 (high-card hand)]
                       :else [1 (high-card hand)]))
        sorted-hands (sort-by hand-value > (map #(clojure.string/split % #" ") hands))]
    (let [best-value (hand-value (first sorted-hands))]
      (filter #(= best-value (hand-value %)) sorted-hands))))