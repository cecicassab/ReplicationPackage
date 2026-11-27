(ns proverb)

(defn recite [items]
  (let [pairs (partition 2 1 items)]
    (concat 
     (map (fn [[a b]] (str "For want of a " a " the " b " was lost.")) pairs)
     [(str "And all for the want of a " (first items) ".")])))