(ns poker)

(defn best-hands [hands]
  (->> hands
       (map (fn [hand]
              (let [ranks (sort (map #(Character/getNumericValue %) (filter #(Character/isDigit %) hand)))
                    suits (set (filter #(Character/isLetter %) hand))]
                (cond
                  (= (count ranks) 5) (case (apply + ranks)
                                        15 (if (= suits (set (repeat (first suits) 5))) :straight-flush :straight)
                                        (if (= suits (set (repeat (first suits) 5))) :flush :high-card))
                  (= (count ranks) 4) :four-of-a-kind
                  (= (count ranks) 3) (if (= (count (filter #(= % (first ranks)) ranks)) 3) :three-of-a-kind :pair)
                  (= (count ranks) 2) :two-pair
                ))))
       (sort-by #(case %
                    :straight-flush 9
                    :four-of-a-kind 8
                    :full-house 7
                    :flush 6
                    :straight 5
                    :three-of-a-kind 4
                    :two-pair 3
                    :pair 2
                    :high-card 1))))