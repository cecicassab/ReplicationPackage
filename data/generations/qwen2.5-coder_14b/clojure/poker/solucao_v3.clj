(ns poker)

(defn rank-value [rank]
  (let [rank-map {\2 2, \3 3, \4 4, \5 5, \6 6, \7 7, \8 8, \9 9, \T 10, \J 11, \Q 12, \K 13, \A 14}]
    (rank-map rank)))

(defn sort-hand [hand]
  (sort-by (comp rank-value first) > hand))

(defn hand-ranks [hand]
  (let [ranks (map first hand)
        rank-counts (frequencies ranks)
        sorted-ranks (sort (vals rank-counts) >)
        straight? (and (= (count (distinct ranks)) 5)
                       (= (- (apply max ranks) (apply min ranks)) 4))]
    (cond
      (and straight? (= (rank-value (first (sort-by rank-value hand))) 14)) :royal-flush
      (and straight? (= (count (distinct (map second hand))) 1)) :straight-flush
      (= sorted-ranks [4 1]) :four-of-a-kind
      (= sorted-ranks [3 2]) :full-house
      (= (count (distinct (map second hand))) 1) :flush
      straight? :straight
      (= sorted-ranks [3 1 1]) :three-of-a-kind
      (= sorted-ranks [2 2 1]) :two-pair
      (= sorted-ranks [2 1 1 1]) :one-pair
      :else :high-card)))

(defn compare-hands [hand1 hand2]
  (let [rank1 (hand-ranks hand1)
        rank2 (hand-ranks hand2)]
    (if (= rank1 rank2)
      (let [sorted-ranks1 (map rank-value (map first (sort-hand hand1)))
            sorted-ranks2 (map rank-value (map first (sort-hand hand2)))]
        (compare (apply max sorted-ranks1) (apply max sorted-ranks2)))
      (compare (get {:royal-flush 10 :straight-flush 9 :four-of-a-kind 8 :full-house 7 :flush 6 :straight 5 :three-of-a-kind 4 :two-pair 3 :one-pair 2 :high-card 1} rank1)
               (get {:royal-flush 10 :straight-flush 9 :four-of-a-kind 8 :full-house 7 :flush 6 :straight 5 :three-of-a-kind 4 :two-pair 3 :one-pair 2 :high-card 1} rank2)))))

(defn best-hands [hands]
  (let [sorted-hands (sort hands compare-hands)]
    (take-while #(= (compare-hands % (first sorted-hands)) 0) sorted-hands)))