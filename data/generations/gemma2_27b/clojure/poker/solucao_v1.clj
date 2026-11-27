(ns poker)

(defn best-hands [hands]
  (->> hands
       (map (fn [hand]
              (let [ranks (sort (map #(Character/getNumericValue %) (filter #(Character/isDigit %) hand)))
                    suits (into #{} (map #(Character/toLowerCase %) (filter #(Character/isLetter %) hand)))]
                {:ranks ranks
                 :suits suits})))
       (sort-by #(count (:ranks %)))
       (filter #(= 1 (count (:suits %))))
       (sort-by #(apply max (:ranks %)))))