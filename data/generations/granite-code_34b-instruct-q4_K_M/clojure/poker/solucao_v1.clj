(ns poker)

(defn best-hands [hands]
  (let [parse-hand (fn [hand] (map first (re-seq #"\d+|\D+" hand)))
        value-map {"T" 10 "J" 11 "Q" 12 "K" 13 "A" 14}
        value (fn [card] (if-let [n (value-map (first card))] n (Integer/parseInt (first card))))
        high-card (fn [hand] (apply max (map value hand)))
        pair? (fn [hand] (= 2 (apply max (map #(count (filter #(= %1 %2) hand)) hand))))
        two-pair? (fn [hand] (= 2 (count (filter pair? (partition 2 1 hand)))))
        three-of-a-kind? (fn [hand] (= 3 (apply max (map #(count (filter #(= %1 %2) hand)) hand))))
        flush? (fn [hand] (let [suits (map last hand)] (= 1 (count (distinct suits)))))
        full-house? (fn [hand] (and (three-of-a-kind? hand) (pair? hand)))
        four-of-a-kind? (fn [hand] (= 4 (apply max (map #(count (filter #(= %1 %2) hand)) hand))))
        straight? (fn [hand] (let [values (sort (map value hand))] (or (= values (range (first values) (+ 5 (first values)))) (= values (range 10 15)))))
        royal-flush? (fn [hand] (and (flush? hand) (straight? hand)))
        straight-flush? (fn [hand] (and (flush? hand) (straight? hand)))
        best-flush (fn [hand] (apply max (map high-card (filter flush? (map parse-hand hands)))))
        best-straight (fn [hand] (apply max (map high-card (filter straight? (map parse-hand hands)))))
        best-pair (fn [hand] (apply max (map high-card (filter pair? (map parse-hand hands)))))
        best-hand (fn [hand] (cond (royal-flush? hand) (high-card hand) (straight-flush? hand) (best-straight hand) (full-house? hand) (high-card hand) (four-of-a-kind? hand) (high-card hand) (flush? hand) (best-flush hand) (straight? hand) (best-straight hand) (three-of-a-kind? hand) (high-card hand) (two-pair? hand) (apply max (map high-card (filter pair? (map parse-hand hands)))) (pair? hand) (best-pair hand) :default (high-card hand)))]
    (sort-by best-hand hands)))