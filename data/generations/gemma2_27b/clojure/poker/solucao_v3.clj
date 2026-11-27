(ns poker)

(defn best-hands [hands]
  (->> hands
       (map (fn [hand] (sort (map #(Integer/parseInt %) hand))))
       (map (fn [hand]
              (let [ranks (map #(mod % 13) hand)
                    suits (map #(quot % 13) hand)]
                (cond
                  (= (count (set ranks)) 1) [:straight-flush ranks suits]
                  (and (= (count (set ranks)) 2) (= (count (filter #(= % 2) (frequencies ranks))) 1)) [:four-of-a-kind ranks suits]
                  (= (count (set ranks)) 2) [:full-house ranks suits]
                  (and (= (count (set ranks)) 5) (apply = (map #(mod % 13) (take 4 hand)))) [:straight ranks suits]
                  (= (count (set suits)) 1) [:flush ranks suits]
                  :else [:high-card ranks suits]))))
       (sort-by #(case (first %)
                    :straight-flush 9
                    :four-of-a-kind 8
                    :full-house 7
                    :straight 6
                    :flush 5
                    :high-card 0))
       (map #(apply str (second %)))))