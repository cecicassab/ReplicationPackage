(ns poker)

(defn rank-value [rank]
  (case rank
    "2" 2
    "3" 3
    "4" 4
    "5" 5
    "6" 6
    "7" 7
    "8" 8
    "9" 9
    "T" 10
    "J" 11
    "Q" 12
    "K" 13
    "A" 14))

(defn hand-value [hand]
  (let [ranks (map rank-value (map first hand))
        suits (map second hand)
        rank-counts (vals (frequencies ranks))
        suit-counts (vals (frequencies suits))]
    (cond
      (and (= (count rank-counts) 1) (= (first rank-counts) 5)) [8 ranks] ; Royal Flush or Straight Flush
      (and (= (count rank-counts) 2) (= (apply max rank-counts) 4)) [7 ranks] ; Four of a Kind
      (and (= (count rank-counts) 2) (= (apply max rank-counts) 3)) [6 ranks] ; Full House
      (and (= (count suit-counts) 1)) [5 ranks] ; Flush
      (and (= (count rank-counts) 5) (= (apply max (map - (sort ranks) (range 5))) 4)) [4 ranks] ; Straight
      (and (= (count rank-counts) 3) (= (apply max rank-counts) 3)) [3 ranks] ; Three of a Kind
      (and (= (count rank-counts) 3) (= (apply max rank-counts) 2)) [2 ranks] ; Two Pair
      (and (= (count rank-counts) 4) (= (apply max rank-counts) 2)) [1 ranks] ; One Pair
      :else [0 ranks])))

(defn best-hands [hands]
  (let [values (map hand-value hands)
        max-value (apply max (map first values))]
    (map second (filter #(= (first %) max-value) values))))