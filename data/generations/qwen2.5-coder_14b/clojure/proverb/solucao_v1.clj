(ns proverb)

(defn recite [items]
  (let [pairs (partition 2 1 items)]
    (concat 
     (for [[a b] pairs]
       (str "For want of a " a " the " b " was lost."))
     [(str "And all for the want of a " (first items) ".")])))