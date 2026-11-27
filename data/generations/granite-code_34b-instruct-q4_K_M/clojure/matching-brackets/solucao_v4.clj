(ns matching-brackets)

(defn valid?
  "Returns true if the given string has properly matched brackets;
  otherwise, it returns false."
  [s]
  (let [brackets {\( \), \[ \], \{ \} }
        stack []]
    (every? (fn [c]
              (cond
                (brackets c) (let [top (peek stack)]
                               (if (= (brackets c) c)
                                 (do (if top (pop stack)) true)
                                 (if top (pop stack) (push stack c))))
                :else true))
            s)))