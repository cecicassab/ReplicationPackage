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
                                 (if top
                                   (do (pop stack) true)
                                   false)
                                 (if top
                                   (if (= (brackets top) c)
                                     (pop stack)
                                     (do (push stack c) true))
                                   (push stack c))))
                :else true))
            s)))