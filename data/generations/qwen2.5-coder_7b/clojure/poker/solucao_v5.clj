(ns poker)

(defn best-hands [hands]
  (letfn [(hand-value [hand]
            (let [cards (map #(Integer/parseInt %) (re-seq #"\d+" hand))]
              (cond
                (= (count (distinct cards)) 5) (if (sorted? cards) 10 7)
                (= (count (distinct cards)) 4) 8
                (= (count (distinct cards)) 3) (if (some #(= 3 %) (vals (frequencies cards))) 6 3)
                (= (count (distinct cards)) 2) (if (some #(= 2 %) (vals (frequencies cards))) 2 4)
                :else 1)))
            (sort-by hand-value hands))]
    (last (sort-by hand-value hands))))