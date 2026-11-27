(ns proverb)

(defn recite [items]
  (let [lines (map #(str "For want of a " % " the " (if (next items) (second items) "kingdom") " was lost.") items)]
    (concat lines ["And all for the want of a nail."])))