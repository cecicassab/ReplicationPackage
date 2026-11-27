(ns proverb)

(defn recite [items]
  (let [lines (map #(str "For want of a " % " the " (next %) " was lost.") items)]
    (concat lines ["And all for the want of a " (first items)])))