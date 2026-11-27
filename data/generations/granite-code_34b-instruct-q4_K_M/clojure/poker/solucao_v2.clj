(ns poker)

(defn best-hands [hands]
  (let [parse-hand (fn [hand]
                     (let [parse-card (fn [card]
                                        (let [[rank suit] (clojure.string/split card #"")]
                                          {:rank (Integer/parseInt rank) :suit suit}))]
                       (map parse-card (clojure.string/split hand #" "))))
        group-by-rank (fn [hand]
                        (group-by :rank hand))
        group-by-suit (fn [hand]
                        (group-by :suit hand))
        flush? (fn [hand]
                 (let [grouped-by-suit (group-by-suit hand)]
                   (if (apply = (map count (vals grouped-by-suit)))
                     true
                     false)))
        straight? (fn [hand]
                    (let [grouped-by-rank (group-by-rank hand)]
                      (if (apply = (map count (vals grouped-by-rank)))
                        (let [ranks (map :rank hand)]
                          (or (= (sort ranks) (range (first ranks) (+ 5 (first ranks))))
                              (= ranks [14 5 4 3 2])))
                        false)))
        four-of-a-kind? (fn [hand]
                          (let [grouped-by-rank (group-by-rank hand)]
                            (if (apply = (map count (vals grouped-by-rank)))
                              (let [counts (map count (vals grouped-by-rank))]
                                (if (some #(= 4 %) counts)
                                  true
                                  false))
                              false)))
        full-house? (fn [hand]
                      (let [grouped-by-rank (group-by-rank hand)]
                        (if (apply = (map count (vals grouped-by-rank)))
                          (let [counts (map count (vals grouped-by-rank))]
                            (if (and (some #(= 3 %) counts) (some #(= 2 %) counts))
                              true
                              false))
                          false)))
        three-of-a-kind? (fn [hand]
                           (let [grouped-by-rank (group-by-rank hand)]
                             (if (apply = (map count (vals grouped-by-rank)))
                               (let [counts (map count (vals grouped-by-rank))]
                                 (if (some #(= 3 %) counts)
                                   true
                                   false))
                               false)))
        two-pair? (fn [hand]
                    (let [grouped-by-rank (group-by-rank hand)]
                      (if (apply = (map count (vals grouped-by-rank)))
                        (let [counts (map count (vals grouped-by-rank))]
                          (if (and (some #(= 2 %) counts) (some #(= 2 (second %)) (partition 2 1 counts)))
                            true
                            false))
                        false)))
        one-pair? (fn [hand]
                    (let [grouped-by-rank (group-by-rank hand)]
                      (if (apply = (map count (vals grouped-by-rank)))
                        (let [counts (map count (vals grouped-by-rank))]
                          (if (some #(= 2 %) counts)
                            true
                            false))
                        false)))
        high-card? (fn [hand]
                     (let [grouped-by-rank (group-by-rank hand)]
                       (if (apply = (map count (vals grouped-by-rank)))
                         false
                         true)))]
    (let [parsed-hands (map parse-hand hands)
          winning- hands (filter (fn [hand]
                                   (or (flush? hand)
                                       (straight? hand)
                                       (four-of-a-kind? hand)
                                       (full-house? hand)
                                       (three-of-a-kind? hand)
                                       (two-pair? hand)
                                       (one-pair? hand)
                                       (high-card? hand)))
                                 parsed-hands)]
      (if (empty? winning-hands)
        []
        (map #(clojure.string/join " " (map #(str (:rank %) (:suit %)) %)) winning-hands)))))