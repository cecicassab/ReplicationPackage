(ns poker)

(defn best-hands [hands]
  (letfn [(hand-value [hand]
             (let [cards (map (fn [[rank suit]] [rank (case suit
                                                       \C :clubs
                                                       \D :diamonds
                                                       \H :hearts
                                                       \S :spades)])
                              hand)]
               (case (count (distinct (map first cards)))
                 5 (if (every? #{:hearts :diamonds} (map second cards))
                     [:flush (sort-by first cards)]
                     [:straight (sort-by first cards)])
                 4 [:four-of-a-kind (sort-by first cards)]
                 3 (if (every? #{:hearts :diamonds} (map second cards))
                     [:flush (sort-by first cards)]
                     [:straight (sort-by first cards)])
                 2 [:pair (sort-by first cards)]
                 [:high-card (sort-by first cards)])))
           (compare-hands [hand1 hand2]
             (let [value1 (hand-value hand1)
                   value2 (hand-value hand2)]
               (if (= value1 value2)
                 (compare (second value1) (second value2))
                 (compare (first value1) (first value2))))))
    (->> hands
         (map (fn [hand] [hand (hand-value hand)]))
         (sort-by second compare-hands)
         (map first)
         (take 1))))