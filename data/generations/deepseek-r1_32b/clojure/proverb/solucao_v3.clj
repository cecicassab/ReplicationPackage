(ns proverb)

(defn recite [items]
  (if (empty? items)
    ""
    (let [pairs (map vector items (rest items))
          lines (map (fn [[current next]]
                       (str "For want of a " current " the " next " was lost."))
                     pairs)
          summary (str "And all for the want of a " (first items) ".")]
      (if (empty? lines)
        summary
        (str (clojure.string/join "\n" lines) "\n" summary)))))