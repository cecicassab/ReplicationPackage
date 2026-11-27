(ns proverb)

(defn recite [items]
  (let [all-but-last (butlast items)
        last-item (last items)]
    (concat
     (map (fn [[a b]] (format "For want of a %s the %s was lost." a b))
          (partition 2 1 items))
     [(format "And all for the want of a %s." (first items))])))