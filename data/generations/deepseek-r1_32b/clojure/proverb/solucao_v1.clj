(ns proverb)

(defn recite [items]
  (if (empty? items)
    ""
    (let [lines (map (fn [x y] (str "For want of a " x " the " y " was lost.")) (butlast items) (rest items))
          final-line (str "And all for the want of a " (first items) ".")]
      (->> lines
           (concat [final-line])
           (interpose "\n")
           (apply str)))))