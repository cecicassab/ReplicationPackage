(ns poker)

(defn best-hands [hands]
  (let [hand-values (map hand-value hands)
        best-value (apply max hand-values)
        best- hands (filter #(= (hand-value %) best-value) hands)]
    best-hands))

(defn hand-value [hand]
  (let [card-values (map card-value hand)
        sorted-values (sort card-values)
       Flush? (flush? hand)
       straight? (straight? sorted-values)
        four-of-a-kind? (four-of-a-kind? sorted-values)
        full-house? (full-house? sorted-values)
        three-of-a-kind? (three-of-a-kind? sorted-values)
        two-pair? (two-pair? sorted-values)
        one-pair? (one-pair? sorted-values)]
    (cond
      (and Flush? straight? four-of-a-kind?) 8
      (and Flush? straight?) 7
      (and Flush? four-of-a-kind?) 6
      (and Flush? full-house?) 5
      (and Flush? three-of-a-kind?) 4
      (and Flush? two-pair?) 3
      (and Flush? one-pair?) 2
      straight? 1
      :else 0)))

(defn flush? [hand]
  (let [suits (map suit hand)]
    (= (apply max suits) (apply min suits))))

(defn straight? [sorted-values]
  (let [aces? (some #(= % 1) sorted-values)
        non-aces (remove #(= % 1) sorted-values)]
    (or (= (apply max non-aces) (apply min non-aces) 4)
        (and aces? (= (apply max non-aces) (apply min non-aces) 5)))))

(defn four-of-a-kind? [sorted-values]
  (some #(= (count (filter #(= % %1) sorted-values)) 4) sorted-values))

(defn full-house? [sorted-values]
  (and (= (count (filter #(= (count (filter #(= % %1) sorted-values)) 3)) 1)
         (= (count (filter #(= (count (filter #(= % %1) sorted-values)) 2)) 1)))

(defn three-of-a-kind? [sorted-values]
  (some #(= (count (filter #(= % %1) sorted-values)) 3) sorted-values))

(defn two-pair? [sorted-values]
  (= (count (filter #(= (count (filter #(= % %1) sorted-values)) 2) sorted-values)) 2))

(defn one-pair? [sorted-values]
  (some #(= (count (filter #(= % %1) sorted-values)) 2) sorted-values))

(defn card-value [card]
  (let [value (first card)
        suit (last card)]
    (cond
      (= value "A") 14
      (= value "J") 11
      (= value "Q") 12
      (= value "K") 13
      :else (Integer/parseInt value))))