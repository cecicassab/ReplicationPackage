(ns poker)

(defn rank-value [rank]
  (let [rank-map {\2 2 \3 3 \4 4 \5 5 \6 6 \7 7 \8 8 \9 9 \T 10 \J 11 \Q 12 \K 13 \A 14}]
    (rank-map rank)))

(defn sort-hand [hand]
  (sort-by (comp rank-value first) > hand))

(defn hand-ranks [hand]
  (map (comp rank-value first) hand))

(defn hand-suits [hand]
  (map second hand))

(defn is-straight? [ranks]
  (let [sorted-ranks (sort ranks)]
    (or (= (range (first sorted-ranks) (+ 5 (first sorted-ranks))) sorted-ranks)
        (= [14 13 12 11 10] sorted-ranks))))

(defn is-flush? [suits]
  (apply = suits))

(defn is-four-of-a-kind? [ranks]
  (let [freqs (frequencies ranks)]
    (some #{4} (vals freqs))))

(defn is-full-house? [ranks]
  (let [freqs (frequencies ranks)]
    (and (some #{2} (vals freqs)) (some #{3} (vals freqs)))))

(defn is-three-of-a-kind? [ranks]
  (let [freqs (frequencies ranks)]
    (some #{3} (vals freqs))))

(defn is-two-pair? [ranks]
  (let [freqs (frequencies ranks)]
    (= (sort (vals freqs)) [2 2 1])))

(defn is-one-pair? [ranks]
  (let [freqs (frequencies ranks)]
    (some #{2} (vals freqs))))

(defn hand-value [hand]
  (let [ranks (hand-ranks hand)
        suits (hand-suits hand)]
    (cond
      (and (is-straight? ranks) (is-flush? suits)) 9
      (is-four-of-a-kind? ranks) 8
      (is-full-house? ranks) 7
      (is-flush? suits) 6
      (is-straight? ranks) 5
      (is-three-of-a-kind? ranks) 4
      (is-two-pair? ranks) 3
      (is-one-pair? ranks) 2
      :else 1)))

(defn compare-hands [hand1 hand2]
  (let [value1 (hand-value hand1)
        value2 (hand-value hand2)]
    (if (= value1 value2)
      (let [sorted-ranks1 (sort-hand hand1)
            sorted-ranks2 (sort-hand hand2)]
        (compare (map rank-value (map first sorted-ranks1))
                 (map rank-value (map first sorted-ranks2))))
      (compare value2 value1))))

(defn best-hands [hands]
  (let [sorted-hands (sort hands compare-hands)]
    (loop [best [sorted-hands]
           rest (rest sorted-hands)]
      (if (empty? rest)
        (map first best)
        (let [current (first rest)
              last-best (first best)]
          (if (= (hand-value current) (hand-value last-best))
            (recur (conj best current) (rest rest))
            (recur [current] (rest rest))))))))