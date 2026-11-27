(ns proverb)

(defn recite [items]
  (let [verses (map #(str "For want of a " % " the " (next %) " was lost.") items)]
    (vec (concat verses ["And all for the want of a nail."]))))