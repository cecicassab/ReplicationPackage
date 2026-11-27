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
                       (= (apply + ranks) 39)) [:straight-flush (first ranks)]
                  (and (= (count (set suits)) 1)
                       (= (apply + ranks) 33)) [:straight-flush (first ranks)]
                  (and (= (count (set suits)) 1)
                       (= (apply + ranks) 27)) [:straight-flush (first ranks)]
                  (and (= (count (set suits)) 1)
                       (= (apply + ranks) 21)) [:straight-flush (first ranks)]
                  (and (= (count (set suits)) 1)
                       (= (apply + ranks) 15)) [:straight-flush (first ranks)]
                  (and (= (count (set ranks)) 1)
                       (= (apply + ranks) 45)) [:straight-flush (first ranks)]
                  (and (= (count (set ranks)) 1)
                       (= (apply + ranks) 39)) [:straight-flush (first ranks)]
                  (and (= (count (set ranks)) 1)
                       (= (apply + ranks) 33)) [:straight-flush (first ranks)]
                  (and (= (count (set ranks)) 1)
                       (= (apply + ranks) 27)) [:straight-flush (first ranks)]
                  (and (= (count (set ranks)) 1)
                       (= (apply + ranks) 21)) [:straight-flush (first ranks)]
                  (and (= (count (set ranks)) 1)
                       (= (apply + ranks) 15)) [:straight-flush (first ranks)]
                  :else [:high-card (first ranks)]))))
       (sort-by second)
       (map first)))