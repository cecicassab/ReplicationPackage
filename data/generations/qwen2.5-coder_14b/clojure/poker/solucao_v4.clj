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
  (let [ranks (map first hand)
        suits (map second hand)
        rank-counts (frequencies ranks)
        suit-counts (frequencies suits)
        unique-ranks (count (distinct ranks))
        sorted-ranks (sort > (map rank-value ranks))]
    {:sorted-ranks sorted-ranks
     :rank-counts rank-counts
     :suit-counts suit-counts
     :unique-ranks unique-ranks}))

(defn straight-flush? [hand]
  (and (straight? hand) (flush? hand)))

(defn four-of-a-kind? [hand]
  (= 4 (apply max (vals (:rank-counts (hand-value hand))))))

(defn full-house? [hand]
  (let [rank-counts (vals (:rank-counts (hand-value hand)))]
    (and (contains? rank-counts 4) (contains? rank-counts 1))))

(defn flush? [hand]
  (= 1 (count (:suit-counts (hand-value hand)))))

(defn straight? [hand]
  (let [sorted-ranks (:sorted-ranks (hand-value hand))]
    (or (= (range (first sorted-ranks) (+ 5 (first sorted-ranks))) sorted-ranks)
        (= [14 13 12 11 10] sorted-ranks))))

(defn three-of-a-kind? [hand]
  (= 3 (apply max (vals (:rank-counts (hand-value hand))))))

(defn two-pair? [hand]
  (= 2 (count (filter #(= 2 %) (vals (:rank-counts (hand-value hand)))))))

(defn one-pair? [hand]
  (= 2 (apply max (vals (:rank-counts (hand-value hand))))))

(defn high-card? [hand]
  true)

(defn hand-rank [hand]
  (cond
    (straight-flush? hand) [8 (:sorted-ranks (hand-value hand))]
    (four-of-a-kind? hand) [7 (first (filter #(= 4 (second %)) (:rank-counts (hand-value hand))))]
    (full-house? hand) [6 (first (filter #(= 3 (second %)) (:rank-counts (hand-value hand))))]
    (flush? hand) [5 (:sorted-ranks (hand-value hand))]
    (straight? hand) [4 (:sorted-ranks (hand-value hand))]
    (three-of-a-kind? hand) [3 (first (filter #(= 3 (second %)) (:rank-counts (hand-value hand))))]
    (two-pair? hand) [2 (sort > (filter #(= 2 (second %)) (:rank-counts (hand-value hand)))) (:sorted-ranks (hand-value hand))]
    (one-pair? hand) [1 (first (filter #(= 2 (second %)) (:rank-counts (hand-value hand))))]
    :else [0 (:sorted-ranks (hand-value hand))]))

(defn best-hands [hands]
  (let [ranked-hands (map #(vector % (hand-rank %)) hands)]
    (map first (filter #(= (second %) (apply max (map second ranked-hands))) ranked-hands))))