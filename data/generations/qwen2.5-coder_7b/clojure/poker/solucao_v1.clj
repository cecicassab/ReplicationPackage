(ns poker)

(defn best-hands [hands]
  (letfn [(hand-rank [hand]
             (let [ranks (map first hand)
                   suits (map second hand)]
               (cond
                 (= (count (set suits)) 1) (if (= (max ranks) 14) [8 ranks] [7 ranks]) ; Royal Flush or Straight Flush
                 (= (count (set ranks)) 2) (if (some #{5} (vals (frequencies ranks))) [6 ranks] [4 ranks]) ; Four of a Kind or Full House
                 (= (count (set suits)) 1) [5 ranks] ; Flush
                 (= (max ranks) 5) [4 ranks] ; Straight
                 (= (count (set ranks)) 2) [3 ranks] ; Three of a Kind
                 (= (count (set ranks)) 3) [2 ranks] ; Two Pair
                 :else [1 ranks]))) ; High Card
           compare-hands [h1 h2]
             (let [rank1 (hand-rank h1)
                   rank2 (hand-rank h2)]
               (cond
                 (< (first rank1) (first rank2)) h2
                 (> (first rank1) (first rank2)) h1
                 :else (if (< (second rank1) (second rank2)) h2 h1))))]
    (reduce compare-hands hands)))