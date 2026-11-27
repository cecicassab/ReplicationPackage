(ns proverb)

(defn recite [items]
  (let [size (count items)
        pairs (partition 2 1 (range size))]
    (if (empty? items)
      []
      (map (fn [[a b]]
             (format "For want of a %s the %s was lost." (nth items a) (nth items b)))
           pairs)
      (conj (map (fn [[a b]]
                   (format "For want of a %s the %s was lost." (nth items a) (nth items b)))
                 pairs)
            (format "And all for the want of a %s." (nth items (dec size)))))))