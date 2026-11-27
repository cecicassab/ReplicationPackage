(ns matching-brackets)

(defn valid?
  "Returns true if the given string has properly matched brackets;
  otherwise, it returns false."
  [s]
  (let [brackets {\] \[ \} \{ \) \(}
        stack []]
    (every? (fn [c]
              (cond
                (brackets c) (let [last-open (peek stack)]
                               (if (= (brackets c) last-open)
                                 (def stack (pop stack))
                                 (def stack (conj stack c))))
                :else true))
            s)
    (empty? stack)))