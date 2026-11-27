(ns matching-brackets)

(defn valid?
  "Returns true if the given string has properly matched brackets;
  otherwise, it returns false."
  [s]
  (let [brackets {\( \), \[ \], \{ \} }
        stack []]
    (every?
      (fn [c]
        (cond
          (brackets c) (let [top (peek stack)]
                         (if (= (brackets c) c)
                           (if (nil? top) (swap! stack conj c) (swap! stack pop))
                           false))
          :else true))
      s)))