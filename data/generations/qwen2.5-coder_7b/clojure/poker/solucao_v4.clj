(ns poker)

(defn best-hands [hands]
  (letfn [(rank [hand]
             (let [cards (map first hand)
                   suits (map second hand)]
               (list (sort-by (fn [[rank suit]] rank) cards)
                     (sort-by (fn [[rank suit]] suit) suits))))
           (hand-rank [hand]
             (let [ranks (map first (rank hand))]
               (cond
                 (= (count (distinct ranks)) 5) (if (= (count (set ranks)) 2) 9 8) ; Full House or Flush
                 (= (count (distinct ranks)) 4) 7 ; Four of a Kind
                 (= (count (distinct ranks)) 3) (if (= (count (filter #(= 2 %) (map frequencies ranks))) 1) 6 3) ; Three of a Kind or Two Pair
                 (= (count (distinct ranks)) 2) (if (= (count (filter #(= 3 %) (map frequencies ranks))) 1) 2 4) ; One Pair or High Card
                 :else 1))) ; High Card
           (compare-hands [hand1 hand2]
             (let [rank1 (hand-rank hand1)
                   rank2 (hand-rank hand2)]
               (if (= rank1 rank2)
                 (compare (rank hand1) (rank hand2))
                 (- rank2 rank1))))
         (sorted-hands (sort compare-hands hands))]
    (take 1 sorted-hands)))