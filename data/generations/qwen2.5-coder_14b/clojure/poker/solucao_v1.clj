(ns poker)

(defn rank-value [rank]
  (let [rank-map {\2 2, \3 3, \4 4, \5 5, \6 6, \7 7, \8 8, \9 9, \T 10, \J 11, \Q 12, \K 13, \A 14}]
    (rank-map rank)))

(defn sort-hand [hand]
  (sort-by (fn [card] [(rank-value (first card)) (second card)]) hand))

(defn hand-ranks [hand]
  (let [sorted-hand (sort-hand hand)
        ranks (map (comp rank-value first) sorted-hand)
        counts (vals (frequencies ranks))]
    {:ranks ranks :counts counts}))

(defn straight-flush? [{:keys [ranks]}]
  (and (apply = (map second ranks))
       (or (= (range 10 15) (set ranks))
           (= (range 2 7) (set ranks)))))

(defn four-of-a-kind? [{:keys [counts]}]
  (= [4 1] (sort counts >)))

(defn full-house? [{:keys [counts]}]
  (= [3 2] (sort counts >)))

(defn flush? [{:keys [ranks]}]
  (apply = (map second ranks)))

(defn straight? [{:keys [ranks]}]
  (or (= (range 10 15) (set ranks))
      (= (range 2 7) (set ranks))))

(defn three-of-a-kind? [{:keys [counts]}]
  (= [3 1 1] (sort counts >)))

(defn two-pair? [{:keys [counts]}]
  (= [2 2 1] (sort counts >)))

(defn one-pair? [{:keys [counts]}]
  (= [2 1 1 1] (sort counts >)))

(defn high-card? [_]
  true)

(defn hand-type [hand]
  (let [ranks (map (comp rank-value first) hand)]
    (cond
      (straight-flush? hand) :straight-flush
      (four-of-a-kind? hand) :four-of-a-kind
      (full-house? hand) :full-house
      (flush? hand) :flush
      (straight? hand) :straight
      (three-of-a-kind? hand) :three-of-a-kind
      (two-pair? hand) :two-pair
      (one-pair? hand) :one-pair
      :else :high-card)))

(defn compare-hands [hand1 hand2]
  (let [type1 (hand-type hand1)
        type2 (hand-type hand2)]
    (if (not= type1 type2)
      (compare (get {:straight-flush 9, :four-of-a-kind 8, :full-house 7, :flush 6, :straight 5, :three-of-a-kind 4, :two-pair 3, :one-pair 2, :high-card 1} type1)
               (get {:straight-flush 9, :four-of-a-kind 8, :full-house 7, :flush 6, :straight 5, :three-of-a-kind 4, :two-pair 3, :one-pair 2, :high-card 1} type2))
      (let [ranks1 (map (comp rank-value first) hand1)
            ranks2 (map (comp rank-value first) hand2)]
        (compare ranks1 ranks2)))))

(defn best-hands [hands]
  (let [sorted-hands (sort-by (partial hand-ranks) hands)
        best-hand (last sorted-hands)]
    (filter #(= (compare-hands % best-hand) 0) sorted-hands)))