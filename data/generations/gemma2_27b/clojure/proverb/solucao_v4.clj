(ns proverb)

(defn recite [items]
  (let [sentences (for [i (range (dec (count items)))]
                    (format "For want of a %s the %s was lost."
                            (nth items i)
                            (nth items (inc i))))]
    (str (clojure.string/join "\n" sentences)
         "\nAnd all for the want of a " (first items) ".")))