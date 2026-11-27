(ns poker)

(defn best-hands [hands]
  (->> hands
       (map (fn [hand] (sort (map #(Integer/parseInt %) hand))))
       (map (fn [hand]
              (let [ranks (map #(mod % 13) hand)
                    suits (map #(quot % 13) hand)]
                (cond
                  (= (count (set ranks)) 1) [:straight-flush (first ranks)]
                  (and (= (count (set suits)) 1)
                       (= (apply + ranks) 45)) [:straight-flush (first ranks)]
                  (and (= (count (set suits)) 1)
                       (= (count (set ranks)) 5)) [:flush (apply max ranks)]
                  (= (count (set ranks)) 2) [:four-of-a-kind (apply max ranks)]
                  (and (= (count (set ranks)) 3)
                       (let [counts (frequencies ranks)]
                         (= (count (filter #(= % 2) (vals counts))) 1))) [:full-house (apply max ranks)]
                  (= (count (set ranks)) 3) [:three-of-a-kind (apply max ranks)]
                  (= (count (set ranks)) 4) [:two-pair (apply max ranks)]
                  :else [:high-card (apply max ranks)]))))
       (sort-by second)
       (map first)))